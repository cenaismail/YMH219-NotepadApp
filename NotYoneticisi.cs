using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace NotepadApp
{
    public class NotYoneticisi
    {
        public const string TumKategoriler = "Tüm kategoriler";
        public static readonly string[] VarsayilanKategoriler = { "Genel", "Okul", "İş", "Kişisel" };

        private List<Not> _notlar = new List<Not>();
        private readonly string _klasor;
        private readonly string _dosyaYolu;

        // Dışarıya sadece okunabilir liste veriyoruz; ekleme/silme bu sınıf üzerinden yapılır
        public IReadOnlyList<Not> Notlar => _notlar;
        public string DosyaYolu => _dosyaYolu;
        public string Klasor => _klasor;

        public NotYoneticisi()
        {
            // Notlar: C:\Users\<kullanıcı>\AppData\Roaming\YMH219-NotepadApp\notlar.json
            _klasor = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "YMH219-NotepadApp");
            Directory.CreateDirectory(_klasor); // klasör yoksa oluşturur, varsa bir şey yapmaz
            _dosyaYolu = Path.Combine(_klasor, "notlar.json");
        }

        // ---------- Not işlemleri ----------

        public Not Ekle(string baslik, string icerik, string icerikRtf, string kategori)
        {
            if (string.IsNullOrWhiteSpace(baslik))
                throw new ArgumentException("Başlık boş olamaz.");

            Not yeni = new Not(baslik.Trim(), icerik, icerikRtf, KategoriDuzelt(kategori));
            _notlar.Add(yeni);
            return yeni;
        }

        public void Guncelle(Not not, string baslik, string icerik, string icerikRtf, string kategori)
        {
            if (string.IsNullOrWhiteSpace(baslik))
                throw new ArgumentException("Başlık boş olamaz.");

            not.Guncelle(baslik.Trim(), icerik, icerikRtf, KategoriDuzelt(kategori));
        }

        public bool Sil(Not not)
        {
            return _notlar.Remove(not);
        }

        // Arama metni ve kategoriye göre filtreler; en son düzenlenen en üstte
        public List<Not> Ara(string metin, string kategori)
        {
            IEnumerable<Not> sonuc = _notlar;

            if (!string.IsNullOrWhiteSpace(kategori) && kategori != TumKategoriler)
                sonuc = sonuc.Where(n => string.Equals(n.Kategori, kategori, StringComparison.CurrentCultureIgnoreCase));

            if (!string.IsNullOrWhiteSpace(metin))
                sonuc = sonuc.Where(n =>
                    n.Baslik.Contains(metin, StringComparison.CurrentCultureIgnoreCase) ||
                    n.Icerik.Contains(metin, StringComparison.CurrentCultureIgnoreCase));

            return sonuc.OrderByDescending(n => n.DuzenlemeTarihi).ToList();
        }

        // Varsayılan kategoriler + kullanıcının yazdığı yeni kategoriler
        public List<string> Kategoriler()
        {
            return VarsayilanKategoriler
                .Concat(_notlar.Select(n => n.Kategori))
                .Distinct(StringComparer.CurrentCultureIgnoreCase) // "okul" ile "Okul" aynı sayılır
                .ToList();
        }

        // Boşsa "Genel" yapar; büyük/küçük harf farkıyla zaten varsa mevcut yazımı kullanır
        private string KategoriDuzelt(string kategori)
        {
            if (string.IsNullOrWhiteSpace(kategori))
                return "Genel";

            kategori = kategori.Trim();
            string? mevcut = Kategoriler().FirstOrDefault(k =>
                string.Equals(k, kategori, StringComparison.CurrentCultureIgnoreCase));
            return mevcut ?? kategori;
        }

        // ---------- Dosya işlemleri ----------
        // Her metot başarılıysa null, hata olursa kullanıcıya gösterilecek mesajı döndürür.

        public string? Kaydet()
        {
            try
            {
                var secenekler = new JsonSerializerOptions { WriteIndented = true };
                string json = JsonSerializer.Serialize(_notlar, secenekler);

                using (StreamWriter yazici = new StreamWriter(_dosyaYolu, false))
                {
                    yazici.Write(json);
                }
                return null;
            }
            catch (UnauthorizedAccessException)
            {
                return "Not dosyasına yazma izni yok:\n" + _dosyaYolu;
            }
            catch (IOException ex)
            {
                return "Notlar kaydedilemedi:\n" + ex.Message;
            }
        }

        public string? Yukle()
        {
            // İlk çalıştırmada dosya henüz yoktur; bu bir hata değil, boş listeyle başlarız
            if (!File.Exists(_dosyaYolu))
            {
                _notlar = new List<Not>();
                return null;
            }

            try
            {
                string json;
                using (StreamReader okuyucu = new StreamReader(_dosyaYolu))
                {
                    json = okuyucu.ReadToEnd();
                }

                if (string.IsNullOrWhiteSpace(json))
                {
                    _notlar = new List<Not>();
                    return null;
                }

                _notlar = JsonSerializer.Deserialize<List<Not>>(json) ?? new List<Not>();
                return null;
            }
            catch (JsonException)
            {
                // Bozuk dosyanın üzerine yazmadan önce yedeğini al
                string yedek = _dosyaYolu + ".bozuk_" + DateTime.Now.ToString("yyyyMMdd_HHmmss");
                try { File.Copy(_dosyaYolu, yedek, true); } catch { /* yedek alınamazsa da devam */ }

                _notlar = new List<Not>();
                return "Not dosyası bozuk olduğu için okunamadı.\nEski dosyanın yedeği alındı:\n" + yedek;
            }
            catch (UnauthorizedAccessException)
            {
                _notlar = new List<Not>();
                return "Not dosyasını okuma izni yok:\n" + _dosyaYolu;
            }
            catch (IOException ex)
            {
                _notlar = new List<Not>();
                return "Not dosyası okunamadı:\n" + ex.Message;
            }
        }

        public string? DisaAktar(Not not, string hedefYol)
        {
            try
            {
                using (StreamWriter yazici = new StreamWriter(hedefYol, false))
                {
                    yazici.WriteLine("Başlık      : " + not.Baslik);
                    yazici.WriteLine("Kategori    : " + not.Kategori);
                    yazici.WriteLine("Oluşturulma : " + not.OlusturmaTarihi.ToString("dd.MM.yyyy HH:mm"));
                    yazici.WriteLine("Düzenlenme  : " + not.DuzenlemeTarihi.ToString("dd.MM.yyyy HH:mm"));
                    yazici.WriteLine(new string('-', 40));
                    yazici.WriteLine(not.Icerik);
                }
                return null;
            }
            catch (DirectoryNotFoundException)
            {
                return "Seçilen klasör bulunamadı.";
            }
            catch (UnauthorizedAccessException)
            {
                return "Bu konuma yazma izni yok:\n" + hedefYol;
            }
            catch (IOException ex)
            {
                return "Dışa aktarma başarısız:\n" + ex.Message;
            }
        }
    }
}
