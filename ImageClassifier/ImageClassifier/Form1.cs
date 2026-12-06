namespace ImageClassifier
{
    public partial class Form1 : Form
    {
        private readonly SiniflandiriciModel model = new SiniflandiriciModel();
        private readonly string varsayilanModelYolu = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
            "YMH219-ImageClassifier", "model.zip");
        private string aktifModelYolu = "";

        public Form1()
        {
            InitializeComponent();

            btnGorselSec.Click += BtnGorselSec_Click;
            btnEgit.Click += BtnEgit_Click;
            btnModelYukle.Click += BtnModelYukle_Click;
            btnToplu.Click += BtnToplu_Click;
            btnKaydet.Click += BtnKaydet_Click;
            FormClosing += (s, e) => picGoruntu.Image?.Dispose();

            ModeliOtomatikYukle();
            ArayuzuGuncelle();
        }

        // Açılışta önce Belgeler'deki, yoksa uygulama klasöründeki modeli yükler
        private void ModeliOtomatikYukle()
        {
            string[] adaylar =
            {
                varsayilanModelYolu,
                Path.Combine(AppContext.BaseDirectory, "Model", "model.zip")
            };
            string? yol = adaylar.FirstOrDefault(File.Exists);
            if (yol == null)
            {
                DurumYaz("Kayıtlı model yok. 'Modeli Eğit' ile veri seti klasörünü seçin.");
                return;
            }
            ModeliYukle(yol);
        }

        private void ModeliYukle(string yol)
        {
            try
            {
                model.Yukle(yol);
                aktifModelYolu = yol;
                DurumYaz("Model yüklendi: " + yol);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Model yüklenemedi.\n\n" + ex.Message, "Model hatası",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnModelYukle_Click(object? sender, EventArgs e)
        {
            using var dialog = new OpenFileDialog
            {
                Filter = "ML.NET modeli (*.zip)|*.zip",
                Title = "Model dosyası seçin"
            };
            if (dialog.ShowDialog() != DialogResult.OK) return;
            ModeliYukle(dialog.FileName);
            ArayuzuGuncelle();
        }

        // Seçilen klasördeki alt klasörlerle (kategoriler) modeli eğitir
        private async void BtnEgit_Click(object? sender, EventArgs e)
        {
            using var dialog = new FolderBrowserDialog
            {
                Description = "Veri seti klasörünü seçin (her alt klasör bir kategori)",
                UseDescriptionForTitle = true,
                InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments)
            };
            if (dialog.ShowDialog() != DialogResult.OK) return;

            lstGecmis.Items.Clear();
            ArayuzuGuncelle(mesgul: true);
            IProgress<string> ilerleme = new Progress<string>(m => { DurumYaz(m); GecmiseEkle(m); });

            try
            {
                var sure = System.Diagnostics.Stopwatch.StartNew();
                // Eğitim arka planda çalışır, arayüz donmaz
                var sonuc = await Task.Run(() => model.Egit(dialog.SelectedPath, varsayilanModelYolu, ilerleme));
                sure.Stop();
                aktifModelYolu = sonuc.ModelYolu;

                MessageBox.Show(
                    $"Eğitim tamamlandı ({sure.Elapsed.TotalSeconds:0.0} sn)\n\n" +
                    $"Görüntü sayısı: {sonuc.OrnekSayisi}\n" +
                    $"Kategoriler: {string.Join(", ", sonuc.Kategoriler)}\n" +
                    $"Test doğruluğu: %{sonuc.Dogruluk * 100:0.0}\n" +
                    $"Kategori ortalaması: %{sonuc.MakroDogruluk * 100:0.0}\n\n" +
                    $"Model kaydedildi:\n{sonuc.ModelYolu}",
                    "Model eğitildi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                DurumYaz($"Model hazır. Test doğruluğu: %{sonuc.Dogruluk * 100:0.0}");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Model eğitilemedi.\n\n" + ex.Message, "Eğitim hatası",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                DurumYaz("Eğitim başarısız.");
            }
            ArayuzuGuncelle();
        }

        private void BtnGorselSec_Click(object? sender, EventArgs e)
        {
            using var dialog = new OpenFileDialog
            {
                Filter = "Resim dosyaları|*.jpg;*.jpeg;*.png;*.bmp",
                Title = "Sınıflandırılacak görüntüyü seçin"
            };
            if (dialog.ShowDialog() != DialogResult.OK) return;

            Bitmap goruntu;
            try
            {
                goruntu = GoruntuIsleyici.Yukle(dialog.FileName);
            }
            catch (Exception ex) when (ex is IOException || ex is InvalidDataException || ex is UnauthorizedAccessException)
            {
                MessageBox.Show(ex.Message, "Görüntü açılamadı", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var eski = picGoruntu.Image;
            picGoruntu.Image = goruntu;
            eski?.Dispose();

            if (!model.Yuklu)
            {
                TahminiTemizle();
                MessageBox.Show("Tahmin için önce bir model eğitin veya yükleyin.", "Model yok",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var sonuc = model.Tahmin(goruntu);
                TahminiGoster(sonuc);
                GecmiseEkle($"{Path.GetFileName(dialog.FileName)} → {sonuc.Etiket} (%{sonuc.Guven * 100:0.0})");
                DurumYaz("Tahmin yapıldı: " + Path.GetFileName(dialog.FileName));
            }
            catch (Exception ex)
            {
                MessageBox.Show("Tahmin yapılamadı: " + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void TahminiGoster(TahminSonucu sonuc)
        {
            lblTahmin.Text = "Tahmin: " + sonuc.Etiket;
            lblGuven.Text = $"Güven: %{sonuc.Guven * 100:0.0}";
            lblGuven.ForeColor = sonuc.Guven >= 0.7f ? Color.Green
                               : sonuc.Guven >= 0.5f ? Color.DarkOrange
                               : Color.Firebrick;
            prgGuven.Value = Math.Clamp((int)Math.Round(sonuc.Guven * 100), 0, 100);

            lstOlasiliklar.Items.Clear();
            foreach (var (etiket, olasilik) in sonuc.TumOlasiliklar)
                lstOlasiliklar.Items.Add($"{etiket,-10} %{olasilik * 100,5:0.0}");
        }

        private void TahminiTemizle()
        {
            lblTahmin.Text = "Tahmin: -";
            lblGuven.Text = "Güven: -";
            lblGuven.ForeColor = Color.DimGray;
            prgGuven.Value = 0;
            lstOlasiliklar.Items.Clear();
        }

        // Bir klasördeki tüm görüntüleri sırayla tahmin eder
        private async void BtnToplu_Click(object? sender, EventArgs e)
        {
            if (!model.Yuklu)
            {
                MessageBox.Show("Önce bir model eğitin veya yükleyin.", "Model yok",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using var dialog = new FolderBrowserDialog
            {
                Description = "Tahmin edilecek görüntülerin bulunduğu klasörü seçin",
                UseDescriptionForTitle = true,
                InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments)
            };
            if (dialog.ShowDialog() != DialogResult.OK) return;

            var dosyalar = Directory.GetFiles(dialog.SelectedPath)
                .Where(GoruntuIsleyici.DesteklenenDosya).ToArray();
            if (dosyalar.Length == 0)
            {
                MessageBox.Show("Seçilen klasörde .jpg/.png/.bmp görüntü bulunamadı.", "Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            lstGecmis.Items.Clear();
            GecmiseEkle($"Toplu tahmin: {dosyalar.Length} görüntü");
            ArayuzuGuncelle(mesgul: true);
            IProgress<string> ilerleme = new Progress<string>(GecmiseEkle);

            await Task.Run(() =>
            {
                var sayac = new Dictionary<string, int>();
                int hatali = 0;
                foreach (var dosya in dosyalar)
                {
                    try
                    {
                        using var bmp = GoruntuIsleyici.Yukle(dosya);
                        var s = model.Tahmin(bmp);
                        sayac[s.Etiket] = sayac.GetValueOrDefault(s.Etiket) + 1;
                        ilerleme.Report($"{Path.GetFileName(dosya)} → {s.Etiket} (%{s.Guven * 100:0.0})");
                    }
                    catch (Exception ex)
                    {
                        hatali++;
                        ilerleme.Report($"{Path.GetFileName(dosya)} → HATA: {ex.Message}");
                    }
                }
                string ozet = string.Join(", ", sayac.Select(k => $"{k.Key}: {k.Value}"));
                ilerleme.Report($"Özet → {ozet}" + (hatali > 0 ? $", hatalı: {hatali}" : ""));
            });

            DurumYaz($"Toplu tahmin tamamlandı ({dosyalar.Length} görüntü).");
            ArayuzuGuncelle();
        }

        // Geçmiş/toplu sonuç listesini .txt dosyasına kaydeder
        private void BtnKaydet_Click(object? sender, EventArgs e)
        {
            if (lstGecmis.Items.Count == 0)
            {
                MessageBox.Show("Kaydedilecek sonuç yok.", "Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var dialog = new SaveFileDialog
            {
                Filter = "Metin dosyası (*.txt)|*.txt",
                FileName = $"tahmin_sonuclari_{DateTime.Now:yyyyMMdd_HHmmss}.txt"
            };
            if (dialog.ShowDialog() != DialogResult.OK) return;

            try
            {
                var satirlar = new List<string>
                {
                    "YMH219 Image Classifier - Tahmin Sonuçları",
                    $"Tarih: {DateTime.Now:dd.MM.yyyy HH:mm}",
                    $"Model: {aktifModelYolu}",
                    new string('-', 60)
                };
                satirlar.AddRange(lstGecmis.Items.Cast<object>().Select(o => o.ToString() ?? ""));
                File.WriteAllLines(dialog.FileName, satirlar);
                MessageBox.Show("Sonuçlar kaydedildi.", "Başarılı",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                MessageBox.Show("Dosya yazılamadı: " + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void GecmiseEkle(string satir)
        {
            lstGecmis.Items.Add($"[{DateTime.Now:HH:mm:ss}] {satir}");
            lstGecmis.TopIndex = lstGecmis.Items.Count - 1;
        }

        private void ArayuzuGuncelle(bool mesgul = false)
        {
            btnGorselSec.Enabled = !mesgul;
            btnEgit.Enabled = !mesgul;
            btnModelYukle.Enabled = !mesgul;
            btnToplu.Enabled = !mesgul && model.Yuklu;
            btnKaydet.Enabled = !mesgul;
            UseWaitCursor = mesgul;

            if (model.Yuklu)
            {
                lblModel.Text = $"Model: hazır ({string.Join(", ", model.Kategoriler)})";
                lblModel.ForeColor = Color.Green;
            }
            else
            {
                lblModel.Text = "Model: yüklenmedi";
                lblModel.ForeColor = Color.Firebrick;
            }
        }

        private void DurumYaz(string mesaj) => lblDurum.Text = mesaj;
    }
}