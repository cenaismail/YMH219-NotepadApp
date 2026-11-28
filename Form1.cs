using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace NotepadApp
{
    public partial class Form1 : Form
    {
        private readonly NotYoneticisi _yonetici = new NotYoneticisi();
        private Not? _seciliNot;          // editörde açık olan not (yeni notta null)
        private string _ilkHal = "";      // not açıldığında/kaydedildiğinde alanların hali
        private bool _bicimDegisti;       // kalın/renk/yazı tipi butonlarıyla biçim değişti mi?
        private bool _yukleniyor;         // kod ile alan doldururken olayları yok saymak için

        public Form1()
        {
            InitializeComponent();
            OlaylariBagla();
        }

        private void OlaylariBagla()
        {
            Load += Form1_Load;
            FormClosing += Form1_FormClosing;

            // Menü ve araç çubuğu aynı metotları kullanır
            mnuYeni.Click += (s, e) => YeniNot();
            btnYeni.Click += (s, e) => YeniNot();
            mnuKaydet.Click += (s, e) => NotuKaydet();
            btnKaydet.Click += (s, e) => NotuKaydet();
            mnuSil.Click += (s, e) => NotuSil();
            btnSil.Click += (s, e) => NotuSil();
            mnuDisaAktar.Click += (s, e) => DisaAktar();
            btnDisaAktar.Click += (s, e) => DisaAktar();
            mnuCikis.Click += (s, e) => Close();
            mnuHakkinda.Click += (s, e) => Hakkinda();

            // Biçimlendirme
            btnKalin.Click += (s, e) => StilDegistir(FontStyle.Bold);
            btnItalik.Click += (s, e) => StilDegistir(FontStyle.Italic);
            btnAltiCizili.Click += (s, e) => StilDegistir(FontStyle.Underline);
            btnRenk.Click += (s, e) => RenkSec();
            btnYaziTipi.Click += (s, e) => YaziTipiSec();

            // Liste, arama, filtre
            lstNotlar.SelectedIndexChanged += lstNotlar_SelectedIndexChanged;
            txtArama.TextChanged += (s, e) => ListeyiYenile();
            cmbFiltreKategori.SelectedIndexChanged += (s, e) => { if (!_yukleniyor) ListeyiYenile(); };

            // Değişiklik takibi
            txtBaslik.TextChanged += (s, e) => DegisiklikOldu();
            cmbKategori.TextChanged += (s, e) => DegisiklikOldu();
            rtbIcerik.TextChanged += (s, e) => DegisiklikOldu();
        }

        // ================= Açılış / kapanış =================

        private void Form1_Load(object? sender, EventArgs e)
        {
            string? hata = _yonetici.Yukle();
            if (hata != null)
                MessageBox.Show(hata, "Yükleme hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);

            KategorileriDoldur();
            ListeyiYenile();
            IlkHaliKaydet(); // açılışta boş form "değişmemiş" kabul edilir
            YeniNot();

            Durum($"{_yonetici.Notlar.Count} not yüklendi.");
        }

        private void Form1_FormClosing(object? sender, FormClosingEventArgs e)
        {
            if (!DegisiklikleriSor())
                e.Cancel = true;
        }

        // ================= Not işlemleri =================

        private void YeniNot()
        {
            if (!DegisiklikleriSor()) return;

            _seciliNot = null;
            _yukleniyor = true;
            lstNotlar.ClearSelected();
            txtBaslik.Clear();
            rtbIcerik.Clear();
            rtbIcerik.SelectionFont = rtbIcerik.Font;
            rtbIcerik.SelectionColor = rtbIcerik.ForeColor;
            string filtre = cmbFiltreKategori.Text;
            cmbKategori.Text = (filtre == NotYoneticisi.TumKategoriler || filtre == "") ? "Genel" : filtre;
            _yukleniyor = false;

            IlkHaliKaydet();
            lblTarih.Text = "Yeni not";
            SilDugmeleriniAyarla();
            txtBaslik.Focus();
        }

        private bool NotuKaydet()
        {
            if (string.IsNullOrWhiteSpace(txtBaslik.Text))
            {
                MessageBox.Show("Lütfen nota bir başlık verin.", "Başlık gerekli",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtBaslik.Focus();
                return false;
            }

            bool yeniMi = _seciliNot == null;
            if (_seciliNot == null)
                _seciliNot = _yonetici.Ekle(txtBaslik.Text, rtbIcerik.Text, rtbIcerik.Rtf, cmbKategori.Text);
            else
                _yonetici.Guncelle(_seciliNot, txtBaslik.Text, rtbIcerik.Text, rtbIcerik.Rtf, cmbKategori.Text);

            string? hata = _yonetici.Kaydet();
            if (hata != null)
            {
                MessageBox.Show(hata, "Kaydetme hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            KategorileriDoldur();
            ListeyiYenile();
            NotuGoster(_seciliNot);
            Durum(yeniMi ? "Yeni not eklendi ve kaydedildi." : "Değişiklikler kaydedildi.");
            return true;
        }

        private void NotuSil()
        {
            if (_seciliNot == null)
            {
                Durum("Silmek için önce listeden bir not seçin.");
                return;
            }

            var cevap = MessageBox.Show(
                $"\"{_seciliNot.Baslik}\" notu silinsin mi?\nBu işlem geri alınamaz.",
                "Notu sil", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (cevap != DialogResult.Yes) return;

            string baslik = _seciliNot.Baslik;
            _yonetici.Sil(_seciliNot);
            string? hata = _yonetici.Kaydet();
            if (hata != null)
                MessageBox.Show(hata, "Kaydetme hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);

            _seciliNot = null;
            KategorileriDoldur();
            ListeyiYenile();
            YeniNot();
            Durum($"\"{baslik}\" silindi.");
        }

        private void DisaAktar()
        {
            if (_seciliNot == null)
            {
                MessageBox.Show("Dışa aktarmak için önce bir notu kaydedin veya listeden seçin.",
                    "Not seçilmedi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (DegisiklikVar() && !NotuKaydet()) return; // son hali dışa aktarılsın

            using (SaveFileDialog dialog = new SaveFileDialog())
            {
                dialog.Title = "Notu .txt olarak dışa aktar";
                dialog.Filter = "Metin dosyası (*.txt)|*.txt";
                dialog.FileName = GuvenliDosyaAdi(_seciliNot.Baslik) + ".txt";

                if (dialog.ShowDialog(this) != DialogResult.OK) return;

                string? hata = _yonetici.DisaAktar(_seciliNot, dialog.FileName);
                if (hata != null)
                    MessageBox.Show(hata, "Dışa aktarma hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
                else
                    Durum("Dışa aktarıldı: " + dialog.FileName);
            }
        }

        // Kaydedilmemiş değişiklik varsa kullanıcıya sorar. Devam edilebilirse true döner.
        private bool DegisiklikleriSor()
        {
            if (!DegisiklikVar()) return true;

            var cevap = MessageBox.Show("Kaydedilmemiş değişiklikler var. Kaydedilsin mi?",
                "Not Defteri", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);

            if (cevap == DialogResult.Yes) return NotuKaydet();
            if (cevap == DialogResult.No) { IlkHaliKaydet(); return true; } // değişiklikten vazgeç
            return false; // İptal
        }

        // ================= Liste ve görüntüleme =================

        private void lstNotlar_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (_yukleniyor) return;
            if (lstNotlar.SelectedItem is not Not secilen || secilen == _seciliNot) return;

            if (!DegisiklikleriSor())
            {
                SeciliyiIsaretle(); // iptal edildi: seçimi eski nota geri al
                return;
            }

            _seciliNot = secilen;
            NotuGoster(secilen);
            SeciliyiIsaretle();
        }

        private void NotuGoster(Not not)
        {
            _yukleniyor = true;
            txtBaslik.Text = not.Baslik;
            cmbKategori.Text = not.Kategori;
            try
            {
                if (!string.IsNullOrEmpty(not.IcerikRtf))
                    rtbIcerik.Rtf = not.IcerikRtf;
                else
                    rtbIcerik.Text = not.Icerik;
            }
            catch (ArgumentException)
            {
                rtbIcerik.Text = not.Icerik; // RTF bozuksa düz metni göster
            }
            _yukleniyor = false;

            IlkHaliKaydet();
            lblTarih.Text = $"Oluşturulma: {not.OlusturmaTarihi:dd.MM.yyyy HH:mm}   ·   " +
                            $"Son düzenleme: {not.DuzenlemeTarihi:dd.MM.yyyy HH:mm}";
            SilDugmeleriniAyarla();
        }

        private void ListeyiYenile()
        {
            var liste = _yonetici.Ara(txtArama.Text, cmbFiltreKategori.Text);

            bool onceki = _yukleniyor;
            _yukleniyor = true;
            lstNotlar.BeginUpdate();
            lstNotlar.Items.Clear();
            foreach (Not n in liste)
                lstNotlar.Items.Add(n);
            lstNotlar.EndUpdate();
            _yukleniyor = onceki;

            SeciliyiIsaretle();
            lblNotSayisi.Text = liste.Count == _yonetici.Notlar.Count
                ? $"{liste.Count} not"
                : $"{liste.Count} / {_yonetici.Notlar.Count} not gösteriliyor";
        }

        private void SeciliyiIsaretle()
        {
            bool onceki = _yukleniyor;
            _yukleniyor = true;
            if (_seciliNot != null && lstNotlar.Items.Contains(_seciliNot))
                lstNotlar.SelectedItem = _seciliNot;
            else
                lstNotlar.ClearSelected();
            _yukleniyor = onceki;
        }

        private void KategorileriDoldur()
        {
            var kategoriler = _yonetici.Kategoriler();

            _yukleniyor = true;
            string seciliFiltre = cmbFiltreKategori.Text;
            cmbFiltreKategori.Items.Clear();
            cmbFiltreKategori.Items.Add(NotYoneticisi.TumKategoriler);
            foreach (string k in kategoriler)
                cmbFiltreKategori.Items.Add(k);
            cmbFiltreKategori.SelectedItem = cmbFiltreKategori.Items.Contains(seciliFiltre)
                ? seciliFiltre
                : NotYoneticisi.TumKategoriler;

            string yazilan = cmbKategori.Text;
            cmbKategori.Items.Clear();
            foreach (string k in kategoriler)
                cmbKategori.Items.Add(k);
            cmbKategori.Text = yazilan;
            _yukleniyor = false;
        }

        private void DegisiklikOldu()
        {
            if (_yukleniyor) return;
            Durum(DegisiklikVar() ? "Kaydedilmemiş değişiklik var (Ctrl+S ile kaydedin)." : "Hazır");
        }

        // Alanların şu anki hali, not açıldığındaki (ya da kaydedildiğindeki) halinden farklı mı?
        private bool DegisiklikVar()
        {
            return _bicimDegisti || MevcutHal() != _ilkHal;
        }

        // Düz metinleri karşılaştırıyoruz. (RTF'yi karşılaştırmıyoruz: Windows klavye dili gibi
        // bilgileri RTF'ye kendiliğinden eklediği için metin aynıyken bile RTF değişebiliyor.)
        private string MevcutHal()
        {
            return txtBaslik.Text.Trim() + "\n" + cmbKategori.Text.Trim().ToLower() + "\n" + rtbIcerik.Text;
        }

        private void IlkHaliKaydet()
        {
            _ilkHal = MevcutHal();
            _bicimDegisti = false;
        }

        private void SilDugmeleriniAyarla()
        {
            bool notVar = _seciliNot != null;
            btnSil.Enabled = notVar;
            mnuSil.Enabled = notVar;
        }

        private void Durum(string mesaj)
        {
            lblDurum.Text = mesaj;
        }

        // ================= Biçimlendirme =================

        private void StilDegistir(FontStyle stil)
        {
            // Seçimde birden fazla yazı tipi varsa SelectionFont null olur
            Font mevcut = rtbIcerik.SelectionFont ?? rtbIcerik.Font;
            FontStyle yeniStil = mevcut.Style ^ stil; // varsa kaldır, yoksa ekle
            rtbIcerik.SelectionFont = new Font(mevcut, yeniStil);
            _bicimDegisti = true;
            DegisiklikOldu();
            rtbIcerik.Focus();
        }

        private void RenkSec()
        {
            using (ColorDialog dialog = new ColorDialog())
            {
                dialog.Color = rtbIcerik.SelectionColor;
                if (dialog.ShowDialog(this) == DialogResult.OK)
                {
                    rtbIcerik.SelectionColor = dialog.Color;
                    _bicimDegisti = true;
                    DegisiklikOldu();
                }
            }
            rtbIcerik.Focus();
        }

        private void YaziTipiSec()
        {
            using (FontDialog dialog = new FontDialog())
            {
                dialog.Font = rtbIcerik.SelectionFont ?? rtbIcerik.Font;
                if (dialog.ShowDialog(this) == DialogResult.OK)
                {
                    rtbIcerik.SelectionFont = dialog.Font;
                    _bicimDegisti = true;
                    DegisiklikOldu();
                }
            }
            rtbIcerik.Focus();
        }

        // ================= Yardımcılar =================

        private static string GuvenliDosyaAdi(string ad)
        {
            foreach (char c in Path.GetInvalidFileNameChars())
                ad = ad.Replace(c, '_');
            return string.IsNullOrWhiteSpace(ad) ? "not" : ad.Trim();
        }

        private void Hakkinda()
        {
            MessageBox.Show(
                "Not Defteri – YMH219 Nesne Tabanlı Programlama\n\n" +
                "Notlar şu dosyada saklanır:\n" + _yonetici.DosyaYolu,
                "Hakkında", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
