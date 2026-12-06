using Microsoft.ML;
using Microsoft.ML.Data;

namespace ImageClassifier
{
    // ML.NET ile modeli eğitir, kaydeder, yükler ve tahmin yapar
    public class SiniflandiriciModel
    {
        private readonly MLContext ml = new MLContext(seed: 1);
        private PredictionEngine<GoruntuVerisi, TahminCiktisi>? motor;
        private string[] etiketler = Array.Empty<string>();

        public bool Yuklu => motor != null;
        public IReadOnlyList<string> Kategoriler => etiketler;

        // Her alt klasör bir kategoridir: VeriSeti\orman\*.jpg, VeriSeti\deniz\*.jpg ...
        public EgitimSonucu Egit(string veriKlasoru, string kayitYolu, IProgress<string>? ilerleme = null)
        {
            if (!Directory.Exists(veriKlasoru))
                throw new DirectoryNotFoundException("Veri klasörü bulunamadı: " + veriKlasoru);

            var veriler = new List<GoruntuVerisi>();
            foreach (var klasor in Directory.GetDirectories(veriKlasoru))
            {
                string etiket = Path.GetFileName(klasor);
                foreach (var dosya in Directory.GetFiles(klasor).Where(GoruntuIsleyici.DesteklenenDosya))
                {
                    try
                    {
                        using var bmp = GoruntuIsleyici.Yukle(dosya);
                        veriler.Add(new GoruntuVerisi
                        {
                            Ozellikler = GoruntuIsleyici.OzellikCikar(bmp),
                            Etiket = etiket
                        });
                    }
                    catch (Exception ex) when (ex is InvalidDataException || ex is IOException)
                    {
                        ilerleme?.Report("Atlandı (okunamadı): " + Path.GetFileName(dosya));
                    }
                }
                ilerleme?.Report($"'{etiket}' kategorisi okundu.");
            }

            var kategoriler = veriler.Select(v => v.Etiket).Distinct().OrderBy(k => k).ToArray();
            if (kategoriler.Length < 2)
                throw new InvalidOperationException("En az iki kategori (iki alt klasör) gerekli.");
            foreach (var k in kategoriler)
                if (veriler.Count(v => v.Etiket == k) < 5)
                    throw new InvalidOperationException($"'{k}' kategorisinde en az 5 görüntü olmalı.");

            ilerleme?.Report($"{veriler.Count} görüntü, {kategoriler.Length} kategori. Model eğitiliyor...");

            IDataView tumVeri = ml.Data.ShuffleRows(ml.Data.LoadFromEnumerable(veriler), seed: 1);
            var bolme = ml.Data.TrainTestSplit(tumVeri, testFraction: 0.2, seed: 1);

            // Ön işleme: etiketi anahtara çevir, özellikleri 0-1 aralığına normalize et
            var onIsleme = ml.Transforms.Conversion.MapValueToKey("Label", nameof(GoruntuVerisi.Etiket))
                .Append(ml.Transforms.NormalizeMinMax("Features", nameof(GoruntuVerisi.Ozellikler)));
            var egitici = ml.MulticlassClassification.Trainers.SdcaMaximumEntropy("Label", "Features");

            // 1) %80 ile eğit, %20 test verisiyle doğruluğu ölç
            var testModeli = onIsleme.Append(egitici).Fit(bolme.TrainSet);
            var metrik = ml.MulticlassClassification.Evaluate(testModeli.Transform(bolme.TestSet));
            ilerleme?.Report($"Test doğruluğu: %{metrik.MicroAccuracy * 100:0.0}");

            // 2) Son modeli tüm veriyle eğit, kaydet ve tahmin için hazırla
            var sonModel = onIsleme.Append(egitici)
                .Append(ml.Transforms.Conversion.MapKeyToValue("PredictedLabel"))
                .Fit(tumVeri);

            Directory.CreateDirectory(Path.GetDirectoryName(kayitYolu)!);
            ml.Model.Save(sonModel, tumVeri.Schema, kayitYolu);
            MotoruHazirla(sonModel);

            return new EgitimSonucu
            {
                OrnekSayisi = veriler.Count,
                Kategoriler = kategoriler,
                Dogruluk = metrik.MicroAccuracy,
                MakroDogruluk = metrik.MacroAccuracy,
                ModelYolu = kayitYolu
            };
        }

        // Kayıtlı modeli diskten yükler
        public void Yukle(string modelYolu)
        {
            if (!File.Exists(modelYolu))
                throw new FileNotFoundException("Model dosyası bulunamadı: " + modelYolu);

            var model = ml.Model.Load(modelYolu, out _);
            MotoruHazirla(model);
        }

        private void MotoruHazirla(ITransformer model)
        {
            motor?.Dispose();
            motor = ml.Model.CreatePredictionEngine<GoruntuVerisi, TahminCiktisi>(model);

            // Score sütunundaki sıranın hangi kategoriye karşılık geldiğini oku
            VBuffer<ReadOnlyMemory<char>> adlar = default;
            motor.OutputSchema["Score"].GetSlotNames(ref adlar);
            etiketler = adlar.DenseValues().Select(a => a.ToString()).ToArray();
        }

        public TahminSonucu Tahmin(Bitmap goruntu)
        {
            if (motor == null)
                throw new InvalidOperationException("Önce bir model eğitin veya yükleyin.");

            var cikti = motor.Predict(new GoruntuVerisi { Ozellikler = GoruntuIsleyici.OzellikCikar(goruntu) });

            var liste = cikti.Score
                .Select((olasilik, i) => (Etiket: i < etiketler.Length ? etiketler[i] : $"Sınıf {i}", Olasilik: olasilik))
                .OrderByDescending(x => x.Olasilik)
                .ToList();

            return new TahminSonucu
            {
                Etiket = cikti.TahminEtiketi,
                Guven = liste.FirstOrDefault(x => x.Etiket == cikti.TahminEtiketi).Olasilik,
                TumOlasiliklar = liste
            };
        }
    }
}