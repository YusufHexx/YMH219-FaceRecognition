using OpenCvSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace YuzTanima
{
    internal class KameraYoneticisi : IDisposable
    {

        private VideoCapture kamera;

        public bool KameraAcikMi
        {
            get
            {
                return kamera != null && kamera.IsOpened();
            }
        }

        //Kamerayi aç
        public bool Baslat(int kameraNo = 0)
        {
            Durdur();

            kamera = new VideoCapture(kameraNo);

            if (!kamera.IsOpened())
            {
                Durdur();
                return false;
            }

            kamera.Set(VideoCaptureProperties.FrameWidth, 640);
            kamera.Set(VideoCaptureProperties.FrameHeight, 480);

            return true;
        }


       //Kameradan bir görüntü karesi aldık
       public bool KareAl(Mat kare)
        {
            if (!KameraAcikMi) return false;

            bool okundu = kamera.Read(kare);

            return okundu && !kare.Empty();
        }


        public void Durdur()
        {
           if(kamera != null)
            {
                kamera.Release();
                kamera.Dispose();
                kamera = null;
            }
        }
        public void Dispose()
        {
            Durdur();
        }
    }
}
