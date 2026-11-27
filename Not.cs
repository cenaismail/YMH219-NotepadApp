using System;

namespace NotepadApp
{
    public class Not
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Baslik { get; set; } = "";
        public string Kategori { get; set; } = "Genel";

        // Düz metin: arama ve .txt dışa aktarma için
        public string Icerik { get; set; } = "";

        // Biçimli metin (kalın, renk, yazı tipi...) RTF olarak saklanır
        public string IcerikRtf { get; set; } = "";

        public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;
        public DateTime DuzenlemeTarihi { get; set; } = DateTime.Now;

        // JSON'dan geri yüklerken parametresiz kurucu gerekir
        public Not() { }

        public Not(string baslik, string icerik, string icerikRtf, string kategori)
        {
            Baslik = baslik;
            Icerik = icerik;
            IcerikRtf = icerikRtf;
            Kategori = kategori;
        }

        public void Guncelle(string baslik, string icerik, string icerikRtf, string kategori)
        {
            Baslik = baslik;
            Icerik = icerik;
            IcerikRtf = icerikRtf;
            Kategori = kategori;
            DuzenlemeTarihi = DateTime.Now;
        }

        // ListBox notu bu metinle gösterir
        public override string ToString()
        {
            return $"[{Kategori}] {Baslik}";
        }
    }
}