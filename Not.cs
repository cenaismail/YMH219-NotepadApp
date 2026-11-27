using System;

namespace NotepadApp
{
    public class Not
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Baslik { get; set; } = "";
        public string Icerik { get; set; } = "";
        public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;
        public DateTime DuzenlemeTarihi { get; set; } = DateTime.Now;

        // JSON'dan geri yüklerken parametresiz kurucu gerekir
        public Not() { }

        public Not(string baslik, string icerik)
        {
            Baslik = baslik;
            Icerik = icerik;
        }

        public void Guncelle(string baslik, string icerik)
        {
            Baslik = baslik;
            Icerik = icerik;
            DuzenlemeTarihi = DateTime.Now;
        }

        // ListBox notu bu metinle gösterir
        public override string ToString()
        {
            return $"{Baslik}  ({DuzenlemeTarihi:dd.MM.yyyy HH:mm})";
        }
    }
}