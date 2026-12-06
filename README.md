# ML.NET ile Görüntü Sınıflandırma (YMH219-ImageClassifier)

ML.NET kullanılarak geliştirilmiş, bir görüntünün hangi kategoriye ait olduğunu
tahmin eden Windows Forms uygulaması. Model uygulama içinden kodla eğitilir,
diske kaydedilir ve tahmin için tekrar yüklenir.

Nesne Tabanlı Programlama (YMH 219) dersi ek uygulama ödevi olarak geliştirilmiştir.

## Kullanılan Teknolojiler / NuGet Paketleri
- C# / .NET 9, Windows Forms
- `Microsoft.ML` — veri hazırlama, eğitim, değerlendirme ve tahmin (PredictionEngine)
- Eğitim algoritması: **SdcaMaximumEntropy** (çok sınıflı sınıflandırma)
- Görüntü işleme: System.Drawing (yeniden boyutlandırma, piksel okuma)

## Veri Seti ve Eğitim Ortamı
| Bilgi | Değer |
|---|---|
| Kategori sayısı | 3 (orman, deniz, çöl) |
| Görüntü sayısı | orman: [15], deniz: [..], çöl: [..] — toplam [..] |
| Kaynak | Pexels (ücretsiz lisanslı fotoğraflar) |
| Eğitim / test ayrımı | %80 eğitim, %20 test |
| Test doğruluğu | %[..] |
| Eğitim süresi | yaklaşık [..] saniye |
| Ortam | CPU (GPU yok) — Windows 11 ARM64, UTM sanal makinesi (Apple Silicon Mac) |

Veri seti boyutu nedeniyle depoya eklenmemiştir; eğitilmiş model `ImageClassifier/Model/model.zip` olarak depodadır.

## Nasıl Çalışır?
1. Her görüntü 32×32 piksele küçültülür.
2. Özellik vektörü: 32×32×3 RGB piksel değerleri (0–1) + her renk kanalı için 16 bölmeli renk histogramı (toplam 3120 özellik).
3. ML.NET işlem hattı: etiket → anahtar dönüşümü, Min-Max normalizasyon, SdcaMaximumEntropy eğiticisi.
4. Model `%80` veriyle eğitilip `%20` test verisiyle değerlendirilir, ardından tüm veriyle yeniden eğitilip `.zip` olarak kaydedilir.
5. Tahminde her kategori için olasılık (Score) hesaplanır; en yüksek olan tahmin edilen etikettir.

> **Geliştirme notu:** ML.NET Model Builder ve TensorFlow/TorchSharp tabanlı görüntü sınıflandırma
> araçları x64 işlemci gerektirdiğinden, geliştirme ortamı olan Windows ARM64 üzerinde çalışmadı.
> Bu nedenle özellik çıkarımı kodla yapıldı ve tamamen yönetilen kodla çalışan SDCA eğiticisi kullanıldı.

## Kurulum ve Çalıştırma
1. Visual Studio 2022 veya üzerini ".NET masaüstü geliştirme" iş yüküyle kurun.
2. Depoyu klonlayın:
   `git clone https://github.com/Mehmetsait21/YMH219-ImageClassifier.git`
3. `ImageClassifier` klasöründeki çözümü açın ve F5 ile çalıştırın. Hazır model otomatik yüklenir.
4. Kendi modelinizi eğitmek için: her kategori ayrı alt klasör olacak şekilde bir veri seti klasörü
   hazırlayın (ör. `VeriSeti\orman`, `VeriSeti\deniz` ...) ve **Modeli Eğit...** ile seçin.

## Özellikler
- Uygulama içinden model eğitme (arka planda, arayüz donmadan; ilerleme mesajları)
- Test doğruluğu ve kategori ortalaması doğruluğunun gösterilmesi
- Modeli kaydetme / açılışta otomatik yükleme / farklı model dosyası yükleme
- Görüntü seçme ve PictureBox'ta gösterme
- Tahmin edilen etiket, güven skoru ve renkli güven çubuğu
- Tüm sınıfların olasılıklarını listeleme
- Bir klasördeki tüm görüntüleri toplu tahmin etme ve kategori özetini gösterme
- Tahmin sonuçlarını .txt dosyasına kaydetme
- Hata yönetimi: bulunamayan/geçersiz görüntü, bulunamayan/bozuk model, eksik kategori veya
  yetersiz örnek durumlarında anlaşılır mesajlar

## Ekran Görüntüleri

### Model Eğitimi
![Eğitim](screenshots/1.png)

### Tek Görüntü Tahmini
![Tahmin](screenshots/2.png)

### Toplu Tahmin
![Toplu tahmin](screenshots/3.png)

## Proje Yapısı
- `GoruntuIsleyici.cs` — Görüntü yükleme ve özellik çıkarımı
- `ModelVerisi.cs` — Model girdi/çıktı ve sonuç sınıfları
- `SiniflandiriciModel.cs` — Eğitim, değerlendirme, kaydetme, yükleme ve tahmin
- `Form1.cs` — Arayüz olayları
- `Model/model.zip` — Eğitilmiş model

## Bilinen Sınırlamalar / Geliştirme Notları
- Basit piksel ve renk özellikleri kullanıldığından model, renk ve doku farkı belirgin kategorilerde iyi çalışır;
  benzer renkli sahnelerde (ör. mavi gökyüzü olan çöl fotoğrafı) yanılabilir.
- Veri seti küçük olduğu için test doğruluğu az sayıda görüntüyle ölçülmüştür.
- Derin öğrenme (CNN / transfer learning) ile doğruluk artırılabilir; ancak bu x64 ortam gerektirir.

## Geliştiren
- Ad Soyad: Mehmet Sait TAYŞİ
- Öğrenci No: 250541074 
