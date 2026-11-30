using System;
using System.IO;
using System.Windows.Forms;
using OpenCvSharp;
using OpenCvSharp.Extensions;

namespace YuzTanima
{
    public partial class Form1 : Form
    {

        private YuzAlgilayici yuzAlgilayici;
        private YuzTaniyici yuzTaniyici;
        private KameraYoneticisi kameraYoneticisi;

        private System.Windows.Forms.Timer zamanlayici;
        private Mat sonGoruntu;
        public Form1()
        {
            InitializeComponent();

            kameraYoneticisi = new KameraYoneticisi();

            zamanlayici = new System.Windows.Forms.Timer();
            zamanlayici.Interval = 33;
            zamanlayici.Tick += Zamanlayici_Tick;

            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;

            btnKameraDurdur.Enabled = false;


            //Model dosyasının yolu
            string modelYolu = Path.Combine(AppContext.BaseDirectory, "Models", "haarcascade_frontalface_default.xml");

            //Yüz örnekleri
            string ornekKlasor = Path.Combine(AppContext.BaseDirectory, "Models", "Faces");

            try
            {
                yuzAlgilayici = new YuzAlgilayici(modelYolu);

                yuzTaniyici = new YuzTaniyici(ornekKlasor, yuzAlgilayici);

                lblDurum.Text = "Durum: Sistem hazır";
            }
            catch (Exception hata)
            {
                MessageBox.Show(hata.Message, "Başlatma Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);

                btnKameraBaslat.Enabled = false;
                btnYuzAlgila.Enabled = false;
            }

            

            this.FormClosing += Form1_FormClosing;
        }

        private void btnKameraBaslat_Click(object sender, EventArgs e)
        {
            try
            {
                if (kameraYoneticisi.Baslat())
                {
                    zamanlayici.Start();

                    btnKameraBaslat.Enabled = false;
                    btnKameraDurdur.Enabled = true;

                    lblDurum.Text = "Durum: Kamera çalışıyor";
                }
                else
                {
                    MessageBox.Show("Kamera açılamadı! Kameranın bağlı olduğunu kontrol edin.", "Kamera Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception hata)
            {
                MessageBox.Show(hata.Message);
            }
        }

        private void btnKameraDurdur_Click(object sender, EventArgs e)
        {
            zamanlayici.Stop();

            kameraYoneticisi.Durdur();

            btnKameraBaslat.Enabled = true;
            btnKameraDurdur.Enabled = false;

            lblDurum.Text = "Durum: Kamera durduruldu";
        }

        //Burada kameradan sürekli görüntü alıyoruz
        private void Zamanlayici_Tick(object sender, EventArgs e)
        {
            using Mat kare = new Mat();

            if (kameraYoneticisi.KareAl(kare))
            {
                sonGoruntu?.Dispose();

                sonGoruntu = kare.Clone();

                using Mat islenmisGoruntu = sonGoruntu.Clone();

                YuzleriIsle(islenmisGoruntu);

                GoruntuyuGoster(islenmisGoruntu);
            }
        }

        private void btnGoruntuSec_Click(object sender, EventArgs e)
        {
            zamanlayici.Stop();
            kameraYoneticisi.Durdur();

            btnKameraBaslat.Enabled = true;
            btnKameraDurdur.Enabled = false;

            OpenFileDialog dosyaSec = new OpenFileDialog();

            dosyaSec.Title = "Yüz algılanacak resmi seçin";

            dosyaSec.Filter = "Resim Dosyaları|*.jpg;*.jpeg;*.png;*.bmp";

            if (dosyaSec.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    sonGoruntu?.Dispose();

                    sonGoruntu = Cv2.ImRead(dosyaSec.FileName);

                    if (sonGoruntu.Empty())
                    {
                        MessageBox.Show("Resim okunamadı!");
                        return;
                    }

                    using Mat islenmisGoruntu = sonGoruntu.Clone();

                    YuzleriIsle(islenmisGoruntu);

                    GoruntuyuGoster(islenmisGoruntu);
                }
                catch (Exception hata)
                {
                    MessageBox.Show("Görüntü yüklenirken hata oluştu: " + hata.Message);
                }
            }
            dosyaSec.Dispose();

        }

        //Burada yüzü algılıyoruz
        private void btnYuzAlgila_Click(object sender, EventArgs e)
        {
            if (sonGoruntu == null || sonGoruntu.Empty())
            {
                MessageBox.Show("Önce bir görüntü seçin veya kamerayı başlatın!");
                return;
            }

            using Mat islenmisGoruntu = sonGoruntu.Clone();

            YuzleriIsle(islenmisGoruntu);

            GoruntuyuGoster(islenmisGoruntu);
        }

        //Yüzleri bulma ve tanım
        private void YuzleriIsle(Mat goruntu)
        {
            if (yuzAlgilayici == null) return;

            Rect[] yuzler = yuzAlgilayici.YuzleriBul(goruntu);

            if (yuzler.Length == 0)
            {
                lblDurum.Text = "Durum: Yüz bulunamadı";
                lblTahmin.Text = "Tanınan kişi: -";
                lblSkor.Text = "Benzerlik: -";

                return;
            }

            string tahminler = "";
            double enYuksekSkor = 0;

            foreach (Rect yuz in yuzler)
            {
                //burada bulunan yuz bolgesini aldık
                using Mat yuzBolgesi = new Mat(goruntu, yuz);


                double benzerlik;

                string kisiAdi = yuzTaniyici.TahminEt(yuzBolgesi, out benzerlik);

                // Yüzün etrafına dikdörtgen çizdik
                Cv2.Rectangle(goruntu, yuz, Scalar.LimeGreen, 3);

                // Yüzün üzerine isim yazdık
                Cv2.PutText(goruntu, kisiAdi, new OpenCvSharp.Point(yuz.X, yuz.Y - 10), HersheyFonts.HersheySimplex, 0.8, Scalar.Red, 2);

                tahminler += kisiAdi + ", ";

                if (benzerlik > enYuksekSkor) enYuksekSkor = benzerlik;

            }

            lblDurum.Text = "Durum: " + yuzler.Length + " yüz algılandı";

            lblTahmin.Text = "Tanınan kişi: " + tahminler.TrimEnd(',', ' ');

            lblSkor.Text = "En yüksek benzerlik: %" + enYuksekSkor.ToString("F2");
        }

        //Görüntüyü picturebox da gösteriyoruz
        private void GoruntuyuGoster(Mat goruntu)
        {
            pictureBox1.Image?.Dispose();

            pictureBox1.Image = BitmapConverter.ToBitmap(goruntu);
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            zamanlayici.Stop();
            kameraYoneticisi.Dispose();
            yuzTaniyici?.Temizle();
            sonGoruntu?.Dispose();
            pictureBox1.Image?.Dispose();
            zamanlayici.Dispose();
        }

        private void btnKisiEkle_Click(object sender, EventArgs e)
        {
            try
            {
                // Kişi adını aldık
                string kisiAdi = txtKisiAdi.Text.Trim();

                if (string.IsNullOrWhiteSpace(kisiAdi))
                {
                    MessageBox.Show("Lütfen kişi adını girin!");
                    return;
                }

                // Görüntü boş mu
                if (sonGoruntu == null || sonGoruntu.Empty())
                {
                    MessageBox.Show(
                        "Önce kamerayı başlatın veya bir görüntü seçin!"
                    );
                    return;
                }

                Rect[] yuzler = yuzAlgilayici.YuzleriBul(sonGoruntu);

                if (yuzler.Length == 0)
                {
                    MessageBox.Show("Görüntüde yüz bulunamadı!");
                    return;
                }

                // Yanlış kişiyi kaydedebilir, kaydetmesin diye görüntüde 1 kişi var mı onu kontrol ediyoruz.
                if (yuzler.Length > 1)
                {
                    MessageBox.Show(
                        "Lütfen görüntüde yalnızca bir kişinin yüzü bulunsun!"
                    );
                    return;
                }

                // Yüz bölgesini kırp
                using Mat yuzBolgesi = new Mat(sonGoruntu, yuzler[0]
                );

                // Yüz örneğini kaydet ve tanıma listesine ekle
                bool kaydedildi = yuzTaniyici.OrnekEkle(kisiAdi, yuzBolgesi);

                if (kaydedildi)
                {
                    lblKayitDurum.Text = "Kayıt başarılı: " + kisiAdi;

                    lblDurum.Text = "Durum: Yeni kişi eklendi";

                    MessageBox.Show( kisiAdi + " başarıyla kaydedildi!", "Kayıt Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // İsim kutusunu temizle
                    txtKisiAdi.Clear();
                }
                else
                {
                    MessageBox.Show("Yüz fotoğrafı kaydedilemedi!");
                }
            }
            catch (Exception hata)
            {
                MessageBox.Show("Kayıt sırasında hata oluştu: " + hata.Message);
            }
        }
    }
}
