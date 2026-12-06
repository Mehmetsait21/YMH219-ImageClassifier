using Microsoft.ML.Data;

namespace ImageClassifier
{
    // Modelin girdisi: özellik vektörü + etiket (kategori adı)
    public class GoruntuVerisi
    {
        [VectorType(GoruntuIsleyici.OzellikSayisi)]
        public float[] Ozellikler { get; set; } = Array.Empty<float>();
        public string Etiket { get; set; } = "";
    }

    // Modelin ham çıktısı
    public class TahminCiktisi
    {
        [ColumnName("PredictedLabel")]
        public string TahminEtiketi { get; set; } = "";
        public float[] Score { get; set; } = Array.Empty<float>();
    }

    // Arayüzde gösterilecek tahmin sonucu
    public class TahminSonucu
    {
        public string Etiket { get; init; } = "";
        public float Guven { get; init; }
        public List<(string Etiket, float Olasilik)> TumOlasiliklar { get; init; } = new();
    }

    // Eğitim sonucunun özeti
    public class EgitimSonucu
    {
        public int OrnekSayisi { get; init; }
        public string[] Kategoriler { get; init; } = Array.Empty<string>();
        public double Dogruluk { get; init; }
        public double MakroDogruluk { get; init; }
        public string ModelYolu { get; init; } = "";
    }
}