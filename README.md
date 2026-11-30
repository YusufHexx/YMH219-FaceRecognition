# OpenCV ile Yüz Algılama ve Tanıma

## Proje Hakkında

Bu proje, C# Windows Forms kullanılarak geliştirilen OpenCV tabanlı yüz algılama ve tanıma uygulamasıdır.

Uygulamanın amacı, kamera veya bilgisayardan seçilen görüntüler üzerinde yüz algılama işlemi gerçekleştirmek ve algılanan yüzleri yerel örnek veri kümesindeki kişilerle karşılaştırarak temel bir tanıma demonstrasyonu yapmak.

Algılanan yüzler dikdörtgen ile işaretlenir ve tahmin edilen kişi adı ile benzerlik skoru ekranda gösterilir.

## Kullanılan Teknolojiler

- **Programlama Dili:** C#
- **Platform:** Windows Forms
- **IDE:** Visual Studio
- **Görüntü İşleme Kütüphanesi:** OpenCvSharp
- **Yüz Algılama:** Haar Cascade
- **Görüntü Gösterimi:** PictureBox
- **Veri Saklama:** Yerel dosya ve klasör sistemi

## Uygulama Özellikleri

### Temel Özellikler

- Kamerayı başlatma ve durdurma.
- Kameradan anlık yüz tanıma.
- Bilgisayardan görüntü seçme.
- Görüntü üzerinde yüz algılama.
- Algılanan yüzleri dikdörtgen ile işaretleme.
- En az iki farklı kişiye ait yerel örneklerle temel yüz tanıma.
- Tahmin edilen kişi adını arayüzde gösterme.
- Benzerlik skorunu görüntüleme.
- Kamera veya model dosyası bulunamadığında kullanıcıya hata mesajı gösterme.
- Kameradan veya seçilen görüntüden yüz fotoğrafı kaydetme.
- Kişi adına özel klasör oluşturma.
- Yeni kişi ekleme.
- Aynı kişiye birden fazla yüz örneği ekleme.
- Yeni kaydedilen yüz örneklerini uygulama açıkken tanıma sistemine dahil etme.

## Bilinen Sınırlamalar

- Tanıma doğruluğu ışık, yüz açısı ve görüntü kalitesinden etkilenebilir.
- Piksel farkına dayalı yöntem, profesyonel yüz tanıma sistemleri kadar güvenilir değildir.
- Her kişi için yeterli sayıda örnek fotoğraf bulunması gerekir.
- Kamera ile kullanım için bilgisayarda çalışan bir kamera bulunmalıdır.

## Geliştirme Notları

- Daha gelişmiş yüz tanıma algoritmaları kullanılabilir.
- Kayıtlı kişileri silme ve güncelleme özellikleri eklenebilir.
- Farklı açılardan ve ışık koşullarında örnek görüntüler kaydedilebilir.
- Arayüz ve görüntü işleme performansı geliştirilebilir.

## Proje Yapısı

```text
YMH219-FaceRecognition/
│
├── Models/
│   ├── haarcascade_frontalface_default.xml
│   │
│   └── Faces/
│       ├── Yusuf/
│       ├── Ahmet/
│       └── ...
│
├── YuzAlgilayici.cs
├── YuzTaniyici.cs
├── KameraYonetici.cs
├── Form1.cs
├── Form1.Designer.cs
├── Program.cs
├── README.md
└── .gitignore
```

## Sınıfların Görevleri

| Sınıf | Açıklama |
|---|---|
| YuzAlgilayici | Haar Cascade modeli ile görüntüdeki yüzleri tespit eder. |
| YuzTaniyici | Algılanan yüzleri kayıtlı yerel örneklerle karşılaştırır ve tahmin yapar. |
| KameraYonetici | Kamerayı başlatır, görüntü alır ve kamerayı durdurur. |
| Form1 | Kullanıcı arayüzünü ve uygulama işlemlerini yönetir. |

## Kullanılan Yüz Tanıma Yöntemi

Yüz algılama işlemi Haar Cascade sınıflandırıcısı kullanılarak gerçekleştirilir.

Yüz tanıma aşamasında ise yerel veri kümesindeki yüz örnekleri gri tonlamaya dönüştürülür ve 100x100 piksel boyutuna getirilir.

Yeni algılanan yüz, kayıtlı yüz örnekleriyle piksel farkı üzerinden karşılaştırılır. En yüksek benzerlik skoruna sahip etiket tahmin sonucu olarak gösterilir.

Benzerlik skoru, görüntüler arasındaki ortalama piksel farkından hesaplanır. Bu değer kalibre edilmiş bir kimlik doğrulama güven skoru değildir.

## Kurulum ve Çalıştırma

1. Projeyi bilgisayarınıza indirin veya GitHub üzerinden klonlayın.

2. Projeyi Visual Studio ile açın.

3. Gerekli NuGet paketlerinin yüklü olduğundan emin olun:
   - OpenCvSharp4
   - OpenCvSharp4.runtime.win

4. `haarcascade_frontalface_default.xml` dosyasının `Models` klasöründe bulunduğunu kontrol edin.

5. Projeyi derleyin ve çalıştırın.

6. Uygulama üzerinden kamerayı başlatın veya bilgisayarınızdan bir görüntü seçin.

7. Yüz algılama ve tanıma işlemlerini gerçekleştirin.

8. Yeni kişi eklemek için kişi adını girin ve görüntüdeki yüzü kaydedin.

**Not:** Model dosyası ve örnek yüz fotoğrafları uygulamanın çalıştırma dizinindeki `Models` klasöründe bulunmalıdır. Gerekli dosyaların çıktı klasörüne kopyalanması sağlanmalıdır.

## Kullanım

1. **Kamera Başlat:** Bilgisayarın kamerasını açar ve canlı görüntüyü gösterir.
2. **Kamera Durdur:** Kamera görüntüsünü durdurur.
3. **Görüntü Seç:** Bilgisayardan bir resim seçilmesini sağlar.
4. **Yüz Algıla:** Seçilen veya alınan görüntüdeki yüzleri tespit eder.
5. **Kişiyi Kaydet:** Girilen kişi adına göre algılanan yüzü yerel veri kümesine ekler.

## Ekran Görüntüleri

### 1. Ana Uygulama Arayüzü

![Ana Uygulama Arayüzü](screenshots/ana-ekran.png)

### 2. Yüz Algılama ve Tanıma

![Yüz Algılama ve Tanıma](screenshots/tanima.png)

### 3. Yeni Kişi Ekleme

![Yeni Kişi Ekleme](screenshots/yeni-kisi-ekleme.png)

### 4. Yüz Algılama

![Yeni Kişi Ekleme](screenshots/yuz-algilama.png)

### 5. Yerel Kayıt Yeri

![Yerel Veri Kümesi](screenshots/kayit-yeri.png)

## Güvenlik ve Gizlilik

Bu proje yalnızca ders kapsamında, yerel ve gönüllü örnek fotoğraflarla kullanılmak üzere geliştirilmiştir.

Kamuya açık alanlarda izinsiz kimlik takibi, gizli görüntü toplama veya gerçek kişileri uzaktan izleme amacıyla kullanılmamalıdır.

## Geliştirici

- **Ad Soyad: Yusuf TİLLİ** ...
- **Öğrenci No: 260541301** ...
- **Ders:** Nesne Tabanlı Programlama (YMH 219)
