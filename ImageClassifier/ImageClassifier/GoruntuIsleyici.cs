using System.Drawing.Drawing2D;

namespace ImageClassifier
{
    // Görüntüyü modelin anlayacağı sayısal özellik vektörüne çevirir
    public static class GoruntuIsleyici
    {
        public const int Boyut = 32;          // Görüntüler 32x32'ye küçültülür
        public const int HistogramKutu = 16;  // Her renk kanalı için 16 bölmeli histogram
        public const int OzellikSayisi = Boyut * Boyut * 3 + HistogramKutu * 3;   // 3072 + 48

        private static readonly string[] Uzantilar = { ".jpg", ".jpeg", ".png", ".bmp" };

        public static bool DesteklenenDosya(string yol) =>
            Uzantilar.Contains(Path.GetExtension(yol).ToLowerInvariant());

        // Dosyayı açar; yoksa veya görüntü değilse anlaşılır hata fırlatır
        public static Bitmap Yukle(string yol)
        {
            if (!File.Exists(yol))
                throw new FileNotFoundException("Görüntü dosyası bulunamadı: " + yol);
            try
            {
                using var akis = new MemoryStream(File.ReadAllBytes(yol));
                using var gecici = new Bitmap(akis);
                return new Bitmap(gecici);   // Akıştan bağımsız kopya
            }
            catch (ArgumentException)
            {
                throw new InvalidDataException("Dosya geçerli bir görüntü değil: " + Path.GetFileName(yol));
            }
        }

        // 32x32 RGB pikselleri (0-1 arası) + renk histogramı
        public static float[] OzellikCikar(Bitmap kaynak)
        {
            using var kucuk = new Bitmap(Boyut, Boyut);
            using (var g = Graphics.FromImage(kucuk))
            {
                g.InterpolationMode = InterpolationMode.HighQualityBilinear;
                g.DrawImage(kaynak, 0, 0, Boyut, Boyut);
            }

            var ozellik = new float[OzellikSayisi];
            int hist = Boyut * Boyut * 3;
            float pay = 1f / (Boyut * Boyut);
            int i = 0;

            for (int y = 0; y < Boyut; y++)
            {
                for (int x = 0; x < Boyut; x++)
                {
                    Color c = kucuk.GetPixel(x, y);
                    ozellik[i++] = c.R / 255f;
                    ozellik[i++] = c.G / 255f;
                    ozellik[i++] = c.B / 255f;

                    ozellik[hist + c.R * HistogramKutu / 256] += pay;
                    ozellik[hist + HistogramKutu + c.G * HistogramKutu / 256] += pay;
                    ozellik[hist + 2 * HistogramKutu + c.B * HistogramKutu / 256] += pay;
                }
            }
            return ozellik;
        }
    }
}