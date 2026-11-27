namespace NotepadApp
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            menuStrip1 = new MenuStrip();
            mnuDosya = new ToolStripMenuItem();
            mnuYeni = new ToolStripMenuItem();
            mnuKaydet = new ToolStripMenuItem();
            mnuSil = new ToolStripMenuItem();
            mnuDisaAktar = new ToolStripMenuItem();
            mnuAyrac1 = new ToolStripSeparator();
            mnuCikis = new ToolStripMenuItem();
            mnuYardim = new ToolStripMenuItem();
            mnuHakkinda = new ToolStripMenuItem();
            toolStrip1 = new ToolStrip();
            btnYeni = new ToolStripButton();
            btnKaydet = new ToolStripButton();
            btnSil = new ToolStripButton();
            btnDisaAktar = new ToolStripButton();
            tsAyrac1 = new ToolStripSeparator();
            btnKalin = new ToolStripButton();
            btnItalik = new ToolStripButton();
            btnAltiCizili = new ToolStripButton();
            tsAyrac2 = new ToolStripSeparator();
            btnRenk = new ToolStripButton();
            btnYaziTipi = new ToolStripButton();
            statusStrip1 = new StatusStrip();
            lblDurum = new ToolStripStatusLabel();
            lblNotSayisi = new ToolStripStatusLabel();
            splitContainer1 = new SplitContainer();
            lstNotlar = new ListBox();
            cmbFiltreKategori = new ComboBox();
            txtArama = new TextBox();
            rtbIcerik = new RichTextBox();
            lblTarih = new Label();
            pnlBaslik = new Panel();
            txtBaslik = new TextBox();
            lblKategori = new Label();
            cmbKategori = new ComboBox();
            menuStrip1.SuspendLayout();
            toolStrip1.SuspendLayout();
            statusStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            pnlBaslik.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { mnuDosya, mnuYardim });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(1000, 28);
            menuStrip1.TabIndex = 0;
            // 
            // mnuDosya
            // 
            mnuDosya.DropDownItems.AddRange(new ToolStripItem[] { mnuYeni, mnuKaydet, mnuSil, mnuDisaAktar, mnuAyrac1, mnuCikis });
            mnuDosya.Name = "mnuDosya";
            mnuDosya.Size = new Size(64, 24);
            mnuDosya.Text = "&Dosya";
            // 
            // mnuYeni
            // 
            mnuYeni.Name = "mnuYeni";
            mnuYeni.ShortcutKeys = Keys.Control | Keys.N;
            mnuYeni.Size = new Size(290, 26);
            mnuYeni.Text = "Yeni Not";
            // 
            // mnuKaydet
            // 
            mnuKaydet.Name = "mnuKaydet";
            mnuKaydet.ShortcutKeys = Keys.Control | Keys.S;
            mnuKaydet.Size = new Size(290, 26);
            mnuKaydet.Text = "Kaydet";
            // 
            // mnuSil
            // 
            mnuSil.Name = "mnuSil";
            mnuSil.ShortcutKeys = Keys.Control | Keys.D;
            mnuSil.Size = new Size(290, 26);
            mnuSil.Text = "Notu Sil";
            // 
            // mnuDisaAktar
            // 
            mnuDisaAktar.Name = "mnuDisaAktar";
            mnuDisaAktar.ShortcutKeys = Keys.Control | Keys.E;
            mnuDisaAktar.Size = new Size(290, 26);
            mnuDisaAktar.Text = ".txt Olarak Dışa Aktar...";
            // 
            // mnuAyrac1
            // 
            mnuAyrac1.Name = "mnuAyrac1";
            mnuAyrac1.Size = new Size(287, 6);
            // 
            // mnuCikis
            // 
            mnuCikis.Name = "mnuCikis";
            mnuCikis.Size = new Size(290, 26);
            mnuCikis.Text = "Çıkış";
            // 
            // mnuYardim
            // 
            mnuYardim.DropDownItems.AddRange(new ToolStripItem[] { mnuHakkinda });
            mnuYardim.Name = "mnuYardim";
            mnuYardim.Size = new Size(69, 24);
            mnuYardim.Text = "&Yardım";
            // 
            // mnuHakkinda
            // 
            mnuHakkinda.Name = "mnuHakkinda";
            mnuHakkinda.Size = new Size(154, 26);
            mnuHakkinda.Text = "Hakkında";
            // 
            // toolStrip1
            // 
            toolStrip1.GripStyle = ToolStripGripStyle.Hidden;
            toolStrip1.ImageScalingSize = new Size(20, 20);
            toolStrip1.Items.AddRange(new ToolStripItem[] { btnYeni, btnKaydet, btnSil, btnDisaAktar, tsAyrac1, btnKalin, btnItalik, btnAltiCizili, tsAyrac2, btnRenk, btnYaziTipi });
            toolStrip1.Location = new Point(0, 28);
            toolStrip1.Name = "toolStrip1";
            toolStrip1.Padding = new Padding(6, 2, 6, 2);
            toolStrip1.Size = new Size(1000, 34);
            toolStrip1.TabIndex = 1;
            // 
            // btnYeni
            // 
            btnYeni.DisplayStyle = ToolStripItemDisplayStyle.Text;
            btnYeni.Name = "btnYeni";
            btnYeni.Size = new Size(40, 27);
            btnYeni.Text = "Yeni";
            btnYeni.ToolTipText = "Yeni not (Ctrl+N)";
            // 
            // btnKaydet
            // 
            btnKaydet.DisplayStyle = ToolStripItemDisplayStyle.Text;
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(59, 27);
            btnKaydet.Text = "Kaydet";
            btnKaydet.ToolTipText = "Notu kaydet (Ctrl+S)";
            // 
            // btnSil
            // 
            btnSil.DisplayStyle = ToolStripItemDisplayStyle.Text;
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(29, 27);
            btnSil.Text = "Sil";
            btnSil.ToolTipText = "Seçili notu sil (Ctrl+D)";
            // 
            // btnDisaAktar
            // 
            btnDisaAktar.DisplayStyle = ToolStripItemDisplayStyle.Text;
            btnDisaAktar.Name = "btnDisaAktar";
            btnDisaAktar.Size = new Size(72, 27);
            btnDisaAktar.Text = ".txt Aktar";
            btnDisaAktar.ToolTipText = "Notu .txt dosyası olarak dışa aktar (Ctrl+E)";
            // 
            // tsAyrac1
            // 
            tsAyrac1.Name = "tsAyrac1";
            tsAyrac1.Size = new Size(6, 30);
            // 
            // btnKalin
            // 
            btnKalin.DisplayStyle = ToolStripItemDisplayStyle.Text;
            btnKalin.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnKalin.Name = "btnKalin";
            btnKalin.Size = new Size(29, 27);
            btnKalin.Text = "K";
            btnKalin.ToolTipText = "Kalın";
            // 
            // btnItalik
            // 
            btnItalik.DisplayStyle = ToolStripItemDisplayStyle.Text;
            btnItalik.Font = new Font("Segoe UI", 10F, FontStyle.Italic);
            btnItalik.Name = "btnItalik";
            btnItalik.Size = new Size(29, 27);
            btnItalik.Text = "İ";
            btnItalik.ToolTipText = "İtalik";
            // 
            // btnAltiCizili
            // 
            btnAltiCizili.DisplayStyle = ToolStripItemDisplayStyle.Text;
            btnAltiCizili.Font = new Font("Segoe UI", 10F, FontStyle.Underline);
            btnAltiCizili.Name = "btnAltiCizili";
            btnAltiCizili.Size = new Size(29, 27);
            btnAltiCizili.Text = "A";
            btnAltiCizili.ToolTipText = "Altı çizili";
            // 
            // tsAyrac2
            // 
            tsAyrac2.Name = "tsAyrac2";
            tsAyrac2.Size = new Size(6, 30);
            // 
            // btnRenk
            // 
            btnRenk.DisplayStyle = ToolStripItemDisplayStyle.Text;
            btnRenk.Name = "btnRenk";
            btnRenk.Size = new Size(81, 27);
            btnRenk.Text = "Yazı Rengi";
            btnRenk.ToolTipText = "Seçili metnin rengini değiştir";
            // 
            // btnYaziTipi
            // 
            btnYaziTipi.DisplayStyle = ToolStripItemDisplayStyle.Text;
            btnYaziTipi.Name = "btnYaziTipi";
            btnYaziTipi.Size = new Size(68, 27);
            btnYaziTipi.Text = "Yazı Tipi";
            btnYaziTipi.ToolTipText = "Seçili metnin yazı tipini ve boyutunu değiştir";
            // 
            // statusStrip1
            // 
            statusStrip1.ImageScalingSize = new Size(20, 20);
            statusStrip1.Items.AddRange(new ToolStripItem[] { lblDurum, lblNotSayisi });
            statusStrip1.Location = new Point(0, 594);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(1000, 26);
            statusStrip1.TabIndex = 3;
            // 
            // lblDurum
            // 
            lblDurum.Name = "lblDurum";
            lblDurum.Size = new Size(942, 20);
            lblDurum.Spring = true;
            lblDurum.Text = "Hazır";
            lblDurum.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblNotSayisi
            // 
            lblNotSayisi.Name = "lblNotSayisi";
            lblNotSayisi.Size = new Size(43, 20);
            lblNotSayisi.Text = "0 not";
            // 
            // splitContainer1
            // 
            splitContainer1.Dock = DockStyle.Fill;
            splitContainer1.FixedPanel = FixedPanel.Panel1;
            splitContainer1.Location = new Point(0, 62);
            splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            splitContainer1.Panel1.Controls.Add(lstNotlar);
            splitContainer1.Panel1.Controls.Add(cmbFiltreKategori);
            splitContainer1.Panel1.Controls.Add(txtArama);
            splitContainer1.Panel1.Padding = new Padding(8);
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.Controls.Add(rtbIcerik);
            splitContainer1.Panel2.Controls.Add(lblTarih);
            splitContainer1.Panel2.Controls.Add(pnlBaslik);
            splitContainer1.Panel2.Padding = new Padding(8);
            splitContainer1.Size = new Size(1000, 532);
            splitContainer1.SplitterDistance = 280;
            splitContainer1.TabIndex = 2;
            // 
            // lstNotlar
            // 
            lstNotlar.Dock = DockStyle.Fill;
            lstNotlar.IntegralHeight = false;
            lstNotlar.Location = new Point(8, 66);
            lstNotlar.Name = "lstNotlar";
            lstNotlar.Size = new Size(264, 458);
            lstNotlar.TabIndex = 2;
            // 
            // cmbFiltreKategori
            // 
            cmbFiltreKategori.Dock = DockStyle.Top;
            cmbFiltreKategori.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFiltreKategori.Location = new Point(8, 37);
            cmbFiltreKategori.Name = "cmbFiltreKategori";
            cmbFiltreKategori.Size = new Size(264, 29);
            cmbFiltreKategori.TabIndex = 1;
            // 
            // txtArama
            // 
            txtArama.Dock = DockStyle.Top;
            txtArama.Location = new Point(8, 8);
            txtArama.Name = "txtArama";
            txtArama.PlaceholderText = "Başlık veya içerikte ara...";
            txtArama.Size = new Size(264, 29);
            txtArama.TabIndex = 0;
            // 
            // rtbIcerik
            // 
            rtbIcerik.AcceptsTab = true;
            rtbIcerik.BackColor = Color.White;
            rtbIcerik.BorderStyle = BorderStyle.FixedSingle;
            rtbIcerik.Dock = DockStyle.Fill;
            rtbIcerik.Font = new Font("Segoe UI", 11F);
            rtbIcerik.ForeColor = Color.Black;
            rtbIcerik.Location = new Point(8, 62);
            rtbIcerik.Name = "rtbIcerik";
            rtbIcerik.Size = new Size(700, 462);
            rtbIcerik.TabIndex = 2;
            rtbIcerik.Text = "";
            // 
            // lblTarih
            // 
            lblTarih.Dock = DockStyle.Top;
            lblTarih.ForeColor = Color.Gray;
            lblTarih.Location = new Point(8, 38);
            lblTarih.Name = "lblTarih";
            lblTarih.Size = new Size(700, 24);
            lblTarih.TabIndex = 1;
            lblTarih.Text = "Yeni not";
            lblTarih.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlBaslik
            // 
            pnlBaslik.Controls.Add(txtBaslik);
            pnlBaslik.Controls.Add(lblKategori);
            pnlBaslik.Controls.Add(cmbKategori);
            pnlBaslik.Dock = DockStyle.Top;
            pnlBaslik.Location = new Point(8, 8);
            pnlBaslik.Name = "pnlBaslik";
            pnlBaslik.Size = new Size(700, 30);
            pnlBaslik.TabIndex = 0;
            // 
            // txtBaslik
            // 
            txtBaslik.Dock = DockStyle.Fill;
            txtBaslik.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            txtBaslik.Location = new Point(0, 0);
            txtBaslik.Name = "txtBaslik";
            txtBaslik.PlaceholderText = "Not başlığı";
            txtBaslik.Size = new Size(470, 32);
            txtBaslik.TabIndex = 0;
            // 
            // lblKategori
            // 
            lblKategori.Dock = DockStyle.Right;
            lblKategori.Location = new Point(470, 0);
            lblKategori.Name = "lblKategori";
            lblKategori.Size = new Size(80, 30);
            lblKategori.TabIndex = 1;
            lblKategori.Text = "Kategori:";
            lblKategori.TextAlign = ContentAlignment.MiddleRight;
            // 
            // cmbKategori
            // 
            cmbKategori.Dock = DockStyle.Right;
            cmbKategori.Location = new Point(550, 0);
            cmbKategori.Name = "cmbKategori";
            cmbKategori.Size = new Size(150, 29);
            cmbKategori.TabIndex = 2;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1000, 620);
            Controls.Add(splitContainer1);
            Controls.Add(statusStrip1);
            Controls.Add(toolStrip1);
            Controls.Add(menuStrip1);
            Font = new Font("Segoe UI", 9.75F);
            MainMenuStrip = menuStrip1;
            MinimumSize = new Size(700, 450);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Not Defteri";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            toolStrip1.ResumeLayout(false);
            toolStrip1.PerformLayout();
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel1.PerformLayout();
            splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            pnlBaslik.ResumeLayout(false);
            pnlBaslik.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem mnuDosya;
        private ToolStripMenuItem mnuYeni;
        private ToolStripMenuItem mnuKaydet;
        private ToolStripMenuItem mnuSil;
        private ToolStripMenuItem mnuDisaAktar;
        private ToolStripSeparator mnuAyrac1;
        private ToolStripMenuItem mnuCikis;
        private ToolStripMenuItem mnuYardim;
        private ToolStripMenuItem mnuHakkinda;
        private ToolStrip toolStrip1;
        private ToolStripButton btnYeni;
        private ToolStripButton btnKaydet;
        private ToolStripButton btnSil;
        private ToolStripButton btnDisaAktar;
        private ToolStripSeparator tsAyrac1;
        private ToolStripButton btnKalin;
        private ToolStripButton btnItalik;
        private ToolStripButton btnAltiCizili;
        private ToolStripSeparator tsAyrac2;
        private ToolStripButton btnRenk;
        private ToolStripButton btnYaziTipi;
        private StatusStrip statusStrip1;
        private ToolStripStatusLabel lblDurum;
        private ToolStripStatusLabel lblNotSayisi;
        private SplitContainer splitContainer1;
        private ListBox lstNotlar;
        private ComboBox cmbFiltreKategori;
        private TextBox txtArama;
        private RichTextBox rtbIcerik;
        private Label lblTarih;
        private Panel pnlBaslik;
        private TextBox txtBaslik;
        private Label lblKategori;
        private ComboBox cmbKategori;
    }
}