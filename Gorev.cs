using System;

namespace GorevYoneticisi
{
    public class Gorev
    {
        private string baslik;
        private string oncelik;
        private DateTime sonTarih;
        private bool tamamlandiMi;

        public string Baslik
        {
            get { return baslik; }
            set { baslik = value; }
        }

        public string Oncelik
        {
            get { return oncelik; }
            set { oncelik = value; }
        }

        public DateTime SonTarih
        {
            get { return sonTarih; }
            set { sonTarih = value; }
        }

        public bool TamamlandiMi
        {
            get { return tamamlandiMi; }
            set { tamamlandiMi = value; }
        }

        public Gorev()
        {
            baslik = "";
            oncelik = "Orta";
            sonTarih = DateTime.Today;
            tamamlandiMi = false;
        }

        public override string ToString()
        {
            string durum = TamamlandiMi ? "[Tamamlandı]" : "[Bekliyor]";
            return $"{durum} {Baslik} ({Oncelik} - {SonTarih:dd.MM.yyyy})";
        }

    }
}
