using OpenCvSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace YuzTanima
{
    internal class YuzTaniyici
    {
        private List<(string Etiket, Mat Yuz)> kayitliYuzler;

        private string klasorYolu;

        public YuzTaniyici(string klasorYolu, YuzAlgilayici yuzAlgilayici)
        {

            this.klasorYolu = klasorYolu;

            kayitliYuzler = new List<(string, Mat)>();

            Directory.CreateDirectory(klasorYolu);

            // kayıtlı kişilerin fotoğrafını yüklüyoruz
            string[] kisiKlasorleri = Directory.GetDirectories(klasorYolu);

            foreach (string kisiKlasoru in kisiKlasorleri)
            {
                string kisiAdi = Path.GetFileName(kisiKlasoru);

                string[] resimler = Directory.GetFiles(kisiKlasoru);

                foreach (string resimYolu in resimler)
                {
                    string uzanti = Path.GetExtension(resimYolu).ToLowerInvariant();

                    if (uzanti != ".jpg" &&
                        uzanti != ".jpeg" &&
                        uzanti != ".png" &&
                        uzanti != ".bmp")
                    {
                        continue;
                    }

                    using Mat goruntu = Cv2.ImRead(resimYolu);

                    if (goruntu.Empty())
                        continue;

                    Rect[] yuzler = yuzAlgilayici.YuzleriBul(goruntu);

                    if (yuzler.Length == 0)
                        continue;

                    // İlk bulunan yüzü al
                    using Mat yuzBolgesi = new Mat(goruntu, yuzler[0]);

                    Mat hazirYuz = YuzuHazirla(yuzBolgesi);

                    kayitliYuzler.Add((kisiAdi, hazirYuz));
                }
            }
        }

        // Yüzü standart boyuta ve gri tonlamaya dönüştürdük
        private Mat YuzuHazirla(Mat yuz)
        {
            Mat griYuz = new Mat();

            if (yuz.Channels() == 3)
            {
                Cv2.CvtColor(yuz, griYuz, ColorConversionCodes.BGR2GRAY);
            }
            
            else if(yuz.Channels() == 1) yuz.CopyTo(griYuz);
            
            else
            {
                griYuz.Dispose();
                throw new Exception("Desteklenmeyen görüntü biçimi!");
            }

            Mat boyutlandirilmis = new Mat();

            Cv2.Resize(griYuz, boyutlandirilmis, new OpenCvSharp.Size(100, 100));

            griYuz.Dispose();

            Cv2.EqualizeHist(boyutlandirilmis, boyutlandirilmis);

            return boyutlandirilmis;
        }

        // Yeni kişiye ait yüz örneğini klasöre kaydediyoruz
        public bool OrnekEkle(string kisiAdi, Mat yuz)
        {
            if (string.IsNullOrWhiteSpace(kisiAdi))
                throw new Exception("Kişi adı boş olamaz!");

            
            foreach (char karakter in Path.GetInvalidFileNameChars())
            {
                kisiAdi = kisiAdi.Replace(karakter, '_');
            }

            kisiAdi = kisiAdi.Trim();

            if (string.IsNullOrWhiteSpace(kisiAdi))
                throw new Exception("Geçerli bir kişi adı girin!");

            // Yeni kisiye ait klasör
            string kisiKlasoru = Path.Combine(klasorYolu, kisiAdi);

            Directory.CreateDirectory(kisiKlasoru);

            // Benzersiz fotoğraf adı oluşturduk
            string dosyaAdi ="yuz_" + DateTime.Now.ToString("yyyyMMdd_HHmmssfff") + ".jpg";

            string kayitYolu = Path.Combine(kisiKlasoru, dosyaAdi);

            
            bool kaydedildi = Cv2.ImWrite(kayitYolu, yuz);

            if (!kaydedildi) return false;

            // Yeni yüzü tanıma listesine ekledik
            Mat hazirYuz = YuzuHazirla(yuz);

            kayitliYuzler.Add((kisiAdi, hazirYuz));

            return true;
        }


        // Yeni yüzü kayıtlı yüzlerle karşılaştır
        public string TahminEt(Mat yeniYuz, out double benzerlik)
        {
            benzerlik = 0;

            if (kayitliYuzler.Count == 0) return "Kayitli kisi yok";

            using Mat hazirYuz = YuzuHazirla(yeniYuz);

            double enYuksekSkor = 0;
            string tahmin = "Bilinmiyor";

            foreach (var kayit in kayitliYuzler)
            {
                using Mat fark = new Mat();

                Cv2.Absdiff(hazirYuz, kayit.Yuz, fark);

                Scalar ortalama = Cv2.Mean(fark);

                // Piksel farkını benzerlik skoruna çeviriyoruz
                double skor = 100 - (ortalama.Val0 * 100 / 255);

                if (skor > enYuksekSkor)
                {
                    enYuksekSkor = skor;
                    tahmin = kayit.Etiket;
                }
            }

            benzerlik = enYuksekSkor;

            // Benzerlik için skor ölçütü
            if (enYuksekSkor < 80)
            {
                tahmin = "Bilinmiyor";
            }

            return tahmin;
        }

        public void Temizle()
        {
            foreach (var kayit in kayitliYuzler)
            {
                kayit.Yuz.Dispose();
            }

            kayitliYuzler.Clear();
        }
    }
}
