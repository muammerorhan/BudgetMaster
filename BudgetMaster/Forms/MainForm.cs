using System.Text;
using BudgetMaster.Controls;
using BudgetMaster.Interfaces;
using BudgetMaster.Models;
using BudgetMaster.Services;

namespace BudgetMaster.Forms
{
    public class MainForm : Form
    {
        private readonly Kullanici _aktifKullanici;
        private readonly FinansServisi _finansServisi;
        private readonly RaporServisi _raporServisi;

        public bool CikisYapildi { get; private set; }

        // Ana düzen
        private Panel _pnlIcerik = null!;
        private Label _lblSayfaBaslik = null!;
        private readonly List<Button> _menuButonlari = new();

        // Sayfa panelleri
        private Panel _sayfaDashboard = null!;
        private Panel _sayfaIslemler = null!;
        private Panel _sayfaGrafikler = null!;
        private Panel _sayfaButce = null!;
        private Panel _sayfaHesaplar = null!;
        private Panel _sayfaRapor = null!;

        // Dashboard kontrolleri
        private Label _lblKpiNetVarlik = null!;
        private Label _lblKpiAylikGelir = null!;
        private Label _lblKpiAylikGider = null!;
        private Label _lblKpiNetAkis = null!;
        private DataGridView _dgvSonIslemler = null!;
        private FlowLayoutPanel _flpDashboardUyarilar = null!;

        // İşlemler sayfası kontrolleri
        private ComboBox _cmbFiltreTur = null!;
        private ComboBox _cmbFiltreKategori = null!;
        private TextBox _txtAra = null!;
        private DataGridView _dgvIslemler = null!;

        // Grafik sayfası kontrolleri
        private ComboBox _cmbGrafikDonem = null!;
        private PastaGrafikKontrol _pastaGrafik = null!;
        private TrendGrafikKontrol _trendGrafik = null!;

        // Bütçe sayfası kontrolleri
        private ComboBox _cmbButceKategori = null!;
        private NumericUpDown _numButceLimit = null!;
        private FlowLayoutPanel _flpButceKartlari = null!;

        // Hesaplar sayfası kontrolleri
        private DataGridView _dgvHesaplar = null!;

        // Rapor sayfası kontrolleri
        private DateTimePicker _dtpRaporBaslangic = null!;
        private DateTimePicker _dtpRaporBitis = null!;
        private TextBox _txtRaporOnizleme = null!;

        public MainForm(Kullanici aktifKullanici, FinansServisi finansServisi, RaporServisi raporServisi)
        {
            _aktifKullanici = aktifKullanici;
            _finansServisi = finansServisi;
            _raporServisi = raporServisi;

            ArayuzuOlustur();
            TumVerileriYenile();
            SayfaGoster(_sayfaDashboard, "Ana Panel (Dashboard)", _menuButonlari[0]);
        }

        private void ArayuzuOlustur()
        {
            Text = $"BudgetMaster - {_aktifKullanici.AdSoyad}";
            Size = new Size(1240, 760);
            MinimumSize = new Size(1020, 640);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(248, 250, 252);
            Font = new Font("Segoe UI", 9.5f);

            // Sol Menü (Sidebar)
            var pnlSolMenu = new Panel
            {
                Dock = DockStyle.Left,
                Width = 235,
                BackColor = Color.FromArgb(15, 23, 42)
            };

            var lblMarka = new Label
            {
                Text = "BudgetMaster",
                Font = new Font("Segoe UI", 16f, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(20, 22),
                AutoSize = true
            };

            var lblKullanici = new Label
            {
                Text = $"{_aktifKullanici.AdSoyad}\n{_aktifKullanici.Eposta}",
                Font = new Font("Segoe UI", 8.5f),
                ForeColor = Color.FromArgb(148, 163, 184),
                Location = new Point(20, 56),
                Size = new Size(195, 38)
            };

            pnlSolMenu.Controls.Add(lblMarka);
            pnlSolMenu.Controls.Add(lblKullanici);

            // Sayfaları oluştur
            _sayfaDashboard = DashboardSayfasiOlustur();
            _sayfaIslemler = IslemlerSayfasiOlustur();
            _sayfaGrafikler = GrafiklerSayfasiOlustur();
            _sayfaButce = ButceSayfasiOlustur();
            _sayfaHesaplar = HesaplarSayfasiOlustur();
            _sayfaRapor = RaporSayfasiOlustur();

            // Menü butonları
            int menuY = 118;
            MenuButonuEkle(pnlSolMenu, "Ana Panel", ref menuY, () => SayfaGoster(_sayfaDashboard, "Ana Panel (Dashboard)", _menuButonlari[0]));
            MenuButonuEkle(pnlSolMenu, "Gelir / Gider İşlemleri", ref menuY, () => SayfaGoster(_sayfaIslemler, "Gelir / Gider İşlemleri", _menuButonlari[1]));
            MenuButonuEkle(pnlSolMenu, "Grafikler & İstatistik", ref menuY, () => SayfaGoster(_sayfaGrafikler, "Grafikler & İstatistik", _menuButonlari[2]));
            MenuButonuEkle(pnlSolMenu, "Bütçe Hedefleri", ref menuY, () => SayfaGoster(_sayfaButce, "Bütçe Hedefleri & Uyarılar", _menuButonlari[3]));
            MenuButonuEkle(pnlSolMenu, "Hesaplarım", ref menuY, () => SayfaGoster(_sayfaHesaplar, "Hesaplarım", _menuButonlari[4]));
            MenuButonuEkle(pnlSolMenu, "Rapor Dışa Aktar", ref menuY, () =>
            {
                SayfaGoster(_sayfaRapor, "Rapor Dışa Aktarma", _menuButonlari[5]);
                RaporOnizlemeGuncelle();
            });

            var btnCikis = new Button
            {
                Text = "Çıkış Yap",
                Dock = DockStyle.Bottom,
                Height = 46,
                BackColor = Color.FromArgb(30, 41, 59),
                ForeColor = Color.FromArgb(248, 113, 113),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnCikis.FlatAppearance.BorderSize = 0;
            btnCikis.Click += (_, _) =>
            {
                CikisYapildi = true;
                Close();
            };
            pnlSolMenu.Controls.Add(btnCikis);

            // Üst Başlık Çubuğu
            var pnlUst = new Panel
            {
                Dock = DockStyle.Top,
                Height = 62,
                BackColor = Color.White,
                Padding = new Padding(24, 0, 24, 0)
            };
            pnlUst.Paint += (s, e) =>
            {
                using var p = new Pen(Color.FromArgb(226, 232, 240));
                e.Graphics.DrawLine(p, 0, pnlUst.Height - 1, pnlUst.Width, pnlUst.Height - 1);
            };

            _lblSayfaBaslik = new Label
            {
                Text = "Ana Panel",
                Font = new Font("Segoe UI", 15f, FontStyle.Bold),
                ForeColor = Color.FromArgb(15, 23, 42),
                Dock = DockStyle.Left,
                AutoSize = true,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(0, 14, 0, 0)
            };

            var btnHizliIslem = new Button
            {
                Text = "+ Yeni İşlem Ekle",
                Dock = DockStyle.Right,
                Width = 155,
                Height = 36,
                Margin = new Padding(0, 13, 0, 13),
                BackColor = Color.FromArgb(37, 99, 235),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnHizliIslem.FlatAppearance.BorderSize = 0;
            btnHizliIslem.Click += (_, _) => YeniIslemEkleAc();

            var pnlBtnSarici = new Panel { Dock = DockStyle.Right, Width = 165, Padding = new Padding(0, 12, 0, 12) };
            btnHizliIslem.Dock = DockStyle.Fill;
            pnlBtnSarici.Controls.Add(btnHizliIslem);

            pnlUst.Controls.Add(_lblSayfaBaslik);
            pnlUst.Controls.Add(pnlBtnSarici);

            // Ana İçerik Alanı
            _pnlIcerik = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(20),
                BackColor = Color.FromArgb(248, 250, 252)
            };

            foreach (var sayfa in new[] { _sayfaDashboard, _sayfaIslemler, _sayfaGrafikler, _sayfaButce, _sayfaHesaplar, _sayfaRapor })
            {
                sayfa.Dock = DockStyle.Fill;
                sayfa.Visible = false;
                _pnlIcerik.Controls.Add(sayfa);
            }

            var pnlSagAna = new Panel { Dock = DockStyle.Fill };
            pnlSagAna.Controls.Add(_pnlIcerik);
            pnlSagAna.Controls.Add(pnlUst);

            Controls.Add(pnlSagAna);
            Controls.Add(pnlSolMenu);
        }

        private void MenuButonuEkle(Panel ebeveyn, string metin, ref int y, Action tiklama)
        {
            var btn = new Button
            {
                Text = "   " + metin,
                Location = new Point(12, y),
                Size = new Size(211, 42),
                FlatStyle = FlatStyle.Flat,
                TextAlign = ContentAlignment.MiddleLeft,
                ForeColor = Color.FromArgb(203, 213, 225),
                BackColor = Color.FromArgb(15, 23, 42),
                Font = new Font("Segoe UI", 10f),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(30, 41, 59);
            btn.Click += (_, _) => tiklama();

            _menuButonlari.Add(btn);
            ebeveyn.Controls.Add(btn);
            y += 48;
        }

        private void SayfaGoster(Panel hedefSayfa, string baslik, Button aktifButon)
        {
            foreach (Control c in _pnlIcerik.Controls)
                c.Visible = false;

            hedefSayfa.Visible = true;
            _lblSayfaBaslik.Text = baslik;

            foreach (var btn in _menuButonlari)
            {
                bool secili = btn == aktifButon;
                btn.BackColor = secili ? Color.FromArgb(37, 99, 235) : Color.FromArgb(15, 23, 42);
                btn.ForeColor = secili ? Color.White : Color.FromArgb(203, 213, 225);
                btn.Font = new Font("Segoe UI", 10f, secili ? FontStyle.Bold : FontStyle.Regular);
            }
        }

        // ==================== 1. DASHBOARD SAYFASI ====================

        private Panel DashboardSayfasiOlustur()
        {
            var ana = new Panel { BackColor = Color.Transparent };

            var kpiTablo = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 115,
                ColumnCount = 4,
                RowCount = 1,
                Padding = new Padding(0, 0, 0, 14)
            };
            for (int i = 0; i < 4; i++)
                kpiTablo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25f));

            kpiTablo.Controls.Add(KpiKartiOlustur("Toplam Net Varlık", Color.FromArgb(37, 99, 235), out _lblKpiNetVarlik), 0, 0);
            kpiTablo.Controls.Add(KpiKartiOlustur("Bu Ay Gelir", Color.FromArgb(16, 185, 129), out _lblKpiAylikGelir), 1, 0);
            kpiTablo.Controls.Add(KpiKartiOlustur("Bu Ay Gider", Color.FromArgb(239, 68, 68), out _lblKpiAylikGider), 2, 0);
            kpiTablo.Controls.Add(KpiKartiOlustur("Aylık Net Akış", Color.FromArgb(139, 92, 246), out _lblKpiNetAkis), 3, 0);

            var altBolum = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1
            };
            altBolum.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 66f));
            altBolum.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34f));

            // Sol: Son İşlemler
            var pnlSonIslemler = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(14), Margin = new Padding(0, 0, 10, 0), BorderStyle = BorderStyle.FixedSingle };
            var lblSonBaslik = new Label { Text = "Son Finansal İşlemler", Font = new Font("Segoe UI", 11f, FontStyle.Bold), ForeColor = Color.FromArgb(15, 23, 42), Dock = DockStyle.Top, Height = 32 };
            _dgvSonIslemler = TabloStille(new DataGridView { Dock = DockStyle.Fill });
            pnlSonIslemler.Controls.Add(_dgvSonIslemler);
            pnlSonIslemler.Controls.Add(lblSonBaslik);

            // Sağ: Bütçe Uyarıları & Durum
            var pnlUyarilar = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(14), Margin = new Padding(4, 0, 0, 0), BorderStyle = BorderStyle.FixedSingle };
            var lblUyariBaslik = new Label { Text = "Bu Ayın Bütçe Durumu", Font = new Font("Segoe UI", 11f, FontStyle.Bold), ForeColor = Color.FromArgb(15, 23, 42), Dock = DockStyle.Top, Height = 32 };
            _flpDashboardUyarilar = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoScroll = true
            };
            pnlUyarilar.Controls.Add(_flpDashboardUyarilar);
            pnlUyarilar.Controls.Add(lblUyariBaslik);

            altBolum.Controls.Add(pnlSonIslemler, 0, 0);
            altBolum.Controls.Add(pnlUyarilar, 1, 0);

            ana.Controls.Add(altBolum);
            ana.Controls.Add(kpiTablo);
            return ana;
        }

        private static Panel KpiKartiOlustur(string baslik, Color vurguRenk, out Label degerLabel)
        {
            var kart = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Margin = new Padding(0, 0, 10, 0),
                BorderStyle = BorderStyle.FixedSingle
            };

            var serit = new Panel { Dock = DockStyle.Left, Width = 5, BackColor = vurguRenk };
            var lblBaslik = new Label
            {
                Text = baslik,
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                ForeColor = Color.FromArgb(100, 116, 139),
                Location = new Point(16, 16),
                AutoSize = true
            };
            degerLabel = new Label
            {
                Text = "0,00 ₺",
                Font = new Font("Segoe UI", 16f, FontStyle.Bold),
                ForeColor = Color.FromArgb(15, 23, 42),
                Location = new Point(16, 44),
                AutoSize = true
            };

            kart.Controls.Add(degerLabel);
            kart.Controls.Add(lblBaslik);
            kart.Controls.Add(serit);
            return kart;
        }

        // ==================== 2. İŞLEMLER (CRUD) SAYFASI ====================

        private Panel IslemlerSayfasiOlustur()
        {
            var ana = new Panel { BackColor = Color.Transparent };

            var ustCubuk = new Panel { Dock = DockStyle.Top, Height = 56, BackColor = Color.White, BorderStyle = BorderStyle.FixedSingle, Padding = new Padding(12, 10, 12, 10) };

            var lblTur = new Label { Text = "Tür:", Location = new Point(12, 16), AutoSize = true };
            _cmbFiltreTur = new ComboBox { Location = new Point(46, 12), Width = 100, DropDownStyle = ComboBoxStyle.DropDownList };
            _cmbFiltreTur.Items.AddRange(["Tümü", "Gelir", "Gider"]);
            _cmbFiltreTur.SelectedIndex = 0;
            _cmbFiltreTur.SelectedIndexChanged += (_, _) => IslemTablosunuYenile();

            var lblKat = new Label { Text = "Kategori:", Location = new Point(158, 16), AutoSize = true };
            _cmbFiltreKategori = new ComboBox { Location = new Point(222, 12), Width = 135, DropDownStyle = ComboBoxStyle.DropDownList };
            _cmbFiltreKategori.Items.Add("Tümü");
            _cmbFiltreKategori.Items.AddRange(FinansServisi.GelirKategorileri.Concat(FinansServisi.GiderKategorileri).Distinct().ToArray());
            _cmbFiltreKategori.SelectedIndex = 0;
            _cmbFiltreKategori.SelectedIndexChanged += (_, _) => IslemTablosunuYenile();

            _txtAra = new TextBox { Location = new Point(370, 12), Width = 190, PlaceholderText = "Açıklama veya kategori ara..." };
            _txtAra.TextChanged += (_, _) => IslemTablosunuYenile();

            var btnEkle = AksiyonButonu("Yeni İşlem", Color.FromArgb(16, 185, 129), 580, 10, 105);
            btnEkle.Click += (_, _) => YeniIslemEkleAc();

            var btnDuzenle = AksiyonButonu("Düzenle", Color.FromArgb(37, 99, 235), 693, 10, 95);
            btnDuzenle.Click += (_, _) => SeciliIslemiDuzenle();

            var btnSil = AksiyonButonu("Sil", Color.FromArgb(239, 68, 68), 796, 10, 80);
            btnSil.Click += (_, _) => SeciliIslemiSil();

            ustCubuk.Controls.AddRange([lblTur, _cmbFiltreTur, lblKat, _cmbFiltreKategori, _txtAra, btnEkle, btnDuzenle, btnSil]);

            var tabloPanel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 12, 0, 0) };
            _dgvIslemler = TabloStille(new DataGridView { Dock = DockStyle.Fill });
            _dgvIslemler.CellDoubleClick += (_, _) => SeciliIslemiDuzenle();
            tabloPanel.Controls.Add(_dgvIslemler);

            ana.Controls.Add(tabloPanel);
            ana.Controls.Add(ustCubuk);
            return ana;
        }

        // ==================== 3. GRAFİKLER & İSTATİSTİK SAYFASI ====================

        private Panel GrafiklerSayfasiOlustur()
        {
            var ana = new Panel { BackColor = Color.Transparent };

            var ustCubuk = new Panel { Dock = DockStyle.Top, Height = 50, BackColor = Color.White, BorderStyle = BorderStyle.FixedSingle };
            var lblDonem = new Label { Text = "Pasta Grafik Dönemi:", Location = new Point(14, 14), AutoSize = true, Font = new Font("Segoe UI", 9.5f, FontStyle.Bold) };
            _cmbGrafikDonem = new ComboBox { Location = new Point(170, 10), Width = 165, DropDownStyle = ComboBoxStyle.DropDownList };
            _cmbGrafikDonem.Items.AddRange(["Bu Ay", "Tüm Zamanlar"]);
            _cmbGrafikDonem.SelectedIndex = 0;
            _cmbGrafikDonem.SelectedIndexChanged += (_, _) => GrafikleriYenile();

            ustCubuk.Controls.AddRange([lblDonem, _cmbGrafikDonem]);

            var grid = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2,
                Padding = new Padding(0, 12, 0, 0)
            };
            grid.RowStyles.Add(new RowStyle(SizeType.Percent, 50f));
            grid.RowStyles.Add(new RowStyle(SizeType.Percent, 50f));

            _pastaGrafik = new PastaGrafikKontrol { Dock = DockStyle.Fill, Margin = new Padding(0, 0, 0, 10) };
            _trendGrafik = new TrendGrafikKontrol { Dock = DockStyle.Fill };

            grid.Controls.Add(_pastaGrafik, 0, 0);
            grid.Controls.Add(_trendGrafik, 0, 1);

            ana.Controls.Add(grid);
            ana.Controls.Add(ustCubuk);
            return ana;
        }

        // ==================== 4. BÜTÇE HEDEFLERİ SAYFASI ====================

        private Panel ButceSayfasiOlustur()
        {
            var ana = new Panel { BackColor = Color.Transparent };

            var ustCubuk = new Panel { Dock = DockStyle.Top, Height = 60, BackColor = Color.White, BorderStyle = BorderStyle.FixedSingle };
            var lblKat = new Label { Text = "Kategori:", Location = new Point(14, 18), AutoSize = true, Font = new Font("Segoe UI", 9.5f, FontStyle.Bold) };
            _cmbButceKategori = new ComboBox { Location = new Point(86, 14), Width = 160, DropDownStyle = ComboBoxStyle.DropDownList };
            _cmbButceKategori.Items.AddRange(FinansServisi.GiderKategorileri);
            _cmbButceKategori.SelectedIndex = 0;

            var lblLimit = new Label { Text = "Aylık Limit (₺):", Location = new Point(265, 18), AutoSize = true, Font = new Font("Segoe UI", 9.5f, FontStyle.Bold) };
            _numButceLimit = new NumericUpDown
            {
                Location = new Point(372, 14),
                Width = 145,
                DecimalPlaces = 2,
                Minimum = 50m,
                Maximum = 1_000_000m,
                Value = 5000m,
                ThousandsSeparator = true
            };

            var btnHedefKaydet = AksiyonButonu("Hedef Ekle / Güncelle", Color.FromArgb(37, 99, 235), 535, 11, 175);
            btnHedefKaydet.Click += (_, _) =>
            {
                try
                {
                    var hedef = new ButceHedefi
                    {
                        KullaniciId = _aktifKullanici.Id,
                        Kategori = _cmbButceKategori.SelectedItem?.ToString() ?? "Diğer",
                        AylikLimit = _numButceLimit.Value,
                        Ay = DateTime.Today.Month,
                        Yil = DateTime.Today.Year
                    };
                    _finansServisi.ButceHedefiKaydet(hedef);
                    TumVerileriYenile();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            };

            ustCubuk.Controls.AddRange([lblKat, _cmbButceKategori, lblLimit, _numButceLimit, btnHedefKaydet]);

            _flpButceKartlari = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                Padding = new Padding(0, 14, 0, 0),
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = true
            };

            ana.Controls.Add(_flpButceKartlari);
            ana.Controls.Add(ustCubuk);
            return ana;
        }

        // ==================== 5. HESAPLARIM SAYFASI ====================

        private Panel HesaplarSayfasiOlustur()
        {
            var ana = new Panel { BackColor = Color.Transparent };

            var ustCubuk = new Panel { Dock = DockStyle.Top, Height = 56, BackColor = Color.White, BorderStyle = BorderStyle.FixedSingle };
            var btnHesapEkle = AksiyonButonu("+ Yeni Hesap Ekle", Color.FromArgb(16, 185, 129), 14, 10, 160);
            btnHesapEkle.Click += (_, _) =>
            {
                using var frm = new HesapEkleForm(_aktifKullanici.Id);
                if (frm.ShowDialog(this) == DialogResult.OK && frm.OlusturulanHesap != null)
                {
                    _finansServisi.HesapEkle(frm.OlusturulanHesap);
                    TumVerileriYenile();
                }
            };

            var btnHesapSil = AksiyonButonu("Seçili Hesabı Sil", Color.FromArgb(239, 68, 68), 184, 10, 145);
            btnHesapSil.Click += (_, _) =>
            {
                if (_dgvHesaplar.CurrentRow?.Tag is not Hesap secili) return;
                if (MessageBox.Show($"'{secili.HesapAdi}' hesabını silmek istediğinize emin misiniz?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                    return;

                try
                {
                    _finansServisi.HesapSil(secili.Id);
                    TumVerileriYenile();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Silinemedi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            };

            ustCubuk.Controls.AddRange([btnHesapEkle, btnHesapSil]);

            var tabloPanel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 12, 0, 0) };
            _dgvHesaplar = TabloStille(new DataGridView { Dock = DockStyle.Fill });
            tabloPanel.Controls.Add(_dgvHesaplar);

            ana.Controls.Add(tabloPanel);
            ana.Controls.Add(ustCubuk);
            return ana;
        }

        // ==================== 6. RAPOR DIŞA AKTAR SAYFASI ====================

        private Panel RaporSayfasiOlustur()
        {
            var ana = new Panel { BackColor = Color.Transparent };

            var ustCubuk = new Panel { Dock = DockStyle.Top, Height = 58, BackColor = Color.White, BorderStyle = BorderStyle.FixedSingle };
            var lblBas = new Label { Text = "Başlangıç:", Location = new Point(14, 18), AutoSize = true };
            _dtpRaporBaslangic = new DateTimePicker { Location = new Point(84, 14), Width = 120, Format = DateTimePickerFormat.Short, Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1).AddMonths(-2) };
            var lblBit = new Label { Text = "Bitiş:", Location = new Point(216, 18), AutoSize = true };
            _dtpRaporBitis = new DateTimePicker { Location = new Point(256, 14), Width = 120, Format = DateTimePickerFormat.Short, Value = DateTime.Today };

            var btnOnizle = AksiyonButonu("Önizle", Color.FromArgb(100, 116, 139), 392, 11, 90);
            btnOnizle.Click += (_, _) => RaporOnizlemeGuncelle();

            var btnTxt = AksiyonButonu("Text (.txt) Kaydet", Color.FromArgb(37, 99, 235), 492, 11, 145);
            btnTxt.Click += (_, _) => RaporKaydet(csvMi: false);

            var btnCsv = AksiyonButonu("CSV (.csv) Kaydet", Color.FromArgb(16, 185, 129), 646, 11, 145);
            btnCsv.Click += (_, _) => RaporKaydet(csvMi: true);

            ustCubuk.Controls.AddRange([lblBas, _dtpRaporBaslangic, lblBit, _dtpRaporBitis, btnOnizle, btnTxt, btnCsv]);

            var onizlemePanel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 12, 0, 0) };
            _txtRaporOnizleme = new TextBox
            {
                Dock = DockStyle.Fill,
                Multiline = true,
                ReadOnly = true,
                ScrollBars = ScrollBars.Both,
                WordWrap = false,
                Font = new Font("Consolas", 9.5f),
                BackColor = Color.White
            };
            onizlemePanel.Controls.Add(_txtRaporOnizleme);

            ana.Controls.Add(onizlemePanel);
            ana.Controls.Add(ustCubuk);
            return ana;
        }

        // ==================== VERİ YENİLEME METOTLARI ====================

        private void TumVerileriYenile()
        {
            DashboardYenile();
            IslemTablosunuYenile();
            GrafikleriYenile();
            ButceKartlariniYenile();
            HesapTablosunuYenile();
        }

        private void DashboardYenile()
        {
            int ay = DateTime.Today.Month;
            int yil = DateTime.Today.Year;

            decimal netVarlik = _finansServisi.ToplamNetVarlik(_aktifKullanici.Id);
            decimal gelir = _finansServisi.AylikToplamGelir(_aktifKullanici.Id, ay, yil);
            decimal gider = _finansServisi.AylikToplamGider(_aktifKullanici.Id, ay, yil);
            decimal netAkis = gelir - gider;

            _lblKpiNetVarlik.Text = $"{netVarlik:N2} ₺";
            _lblKpiAylikGelir.Text = $"{gelir:N2} ₺";
            _lblKpiAylikGider.Text = $"{gider:N2} ₺";
            _lblKpiNetAkis.Text = $"{(netAkis >= 0 ? "+" : "")}{netAkis:N2} ₺";
            _lblKpiNetAkis.ForeColor = netAkis >= 0 ? Color.FromArgb(16, 185, 129) : Color.FromArgb(239, 68, 68);

            // Son 10 işlem
            var sonIslemler = _finansServisi.IslemleriGetir(_aktifKullanici.Id).Take(10).ToList();
            IslemGridDoldur(_dgvSonIslemler, sonIslemler);

            // Dashboard bütçe özetleri
            _flpDashboardUyarilar.Controls.Clear();
            var hedefler = _finansServisi.ButceHedefleriGetir(_aktifKullanici.Id, ay, yil);
            if (hedefler.Count == 0)
            {
                _flpDashboardUyarilar.Controls.Add(new Label
                {
                    Text = "Bu ay için henüz bütçe hedefi tanımlanmadı.",
                    ForeColor = Color.FromArgb(100, 116, 139),
                    AutoSize = true,
                    Padding = new Padding(0, 8, 0, 0)
                });
                return;
            }

            foreach (var hedef in hedefler)
            {
                decimal harcanan = _finansServisi.KategoriAylikHarcamaGetir(_aktifKullanici.Id, hedef.Kategori, ay, yil);
                double yuzde = hedef.KullanimYuzdesiHesapla(harcanan);
                ButceDurumu durum = hedef.DurumBelirle(harcanan);

                Color renk = durum switch
                {
                    ButceDurumu.Asildi => Color.FromArgb(239, 68, 68),
                    ButceDurumu.Uyari => Color.FromArgb(245, 158, 11),
                    _ => Color.FromArgb(16, 185, 129)
                };

                var satir = new Panel { Width = 280, Height = 58, Margin = new Padding(0, 0, 0, 8), BackColor = Color.FromArgb(248, 250, 252), Padding = new Padding(8) };
                var lblAd = new Label { Text = $"{hedef.Kategori}  (%{yuzde:F0})", Font = new Font("Segoe UI", 9f, FontStyle.Bold), ForeColor = Color.FromArgb(15, 23, 42), Location = new Point(8, 6), AutoSize = true };
                var lblDetay = new Label { Text = $"{harcanan:N0} / {hedef.AylikLimit:N0} ₺", Font = new Font("Segoe UI", 8.5f), ForeColor = renk, Location = new Point(165, 6), AutoSize = true };
                var barArka = new Panel { Location = new Point(8, 32), Size = new Size(260, 12), BackColor = Color.FromArgb(226, 232, 240) };
                var barDolu = new Panel { Location = new Point(0, 0), Height = 12, Width = (int)(260 * Math.Min(100.0, yuzde) / 100.0), BackColor = renk };
                barArka.Controls.Add(barDolu);

                satir.Controls.AddRange([lblAd, lblDetay, barArka]);
                _flpDashboardUyarilar.Controls.Add(satir);
            }
        }

        private void IslemTablosunuYenile()
        {
            var islemler = _finansServisi.IslemleriGetir(_aktifKullanici.Id).AsEnumerable();

            string tur = _cmbFiltreTur.SelectedItem?.ToString() ?? "Tümü";
            if (tur != "Tümü")
                islemler = islemler.Where(i => i.IslemTuru == tur);

            string kategori = _cmbFiltreKategori.SelectedItem?.ToString() ?? "Tümü";
            if (kategori != "Tümü")
                islemler = islemler.Where(i => i.Kategori == kategori);

            string arama = _txtAra.Text.Trim();
            if (!string.IsNullOrEmpty(arama))
                islemler = islemler.Where(i =>
                    i.Aciklama.Contains(arama, StringComparison.OrdinalIgnoreCase) ||
                    i.Kategori.Contains(arama, StringComparison.OrdinalIgnoreCase));

            IslemGridDoldur(_dgvIslemler, islemler.ToList());
        }

        private void IslemGridDoldur(DataGridView dgv, List<FinansalIslem> liste)
        {
            dgv.Columns.Clear();
            dgv.Rows.Clear();

            dgv.Columns.Add("Tarih", "Tarih");
            dgv.Columns.Add("Tur", "Tür");
            dgv.Columns.Add("Kategori", "Kategori");
            dgv.Columns.Add("Hesap", "Hesap");
            dgv.Columns.Add("Tutar", "Tutar");
            dgv.Columns.Add("Aciklama", "Açıklama");

            dgv.Columns["Tarih"]!.Width = 95;
            dgv.Columns["Tur"]!.Width = 75;
            dgv.Columns["Kategori"]!.Width = 115;
            dgv.Columns["Hesap"]!.Width = 145;
            dgv.Columns["Tutar"]!.Width = 115;
            dgv.Columns["Aciklama"]!.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

            foreach (var islem in liste)
            {
                string hesapAdi = _finansServisi.HesapBul(islem.HesapId)?.HesapAdi ?? "-";
                decimal etki = islem.BakiyeEtkisiHesapla();
                string tutarYazi = $"{(etki >= 0 ? "+" : "")}{etki:N2} ₺";

                int idx = dgv.Rows.Add(islem.Tarih.ToString("dd.MM.yyyy"), islem.IslemTuru, islem.Kategori, hesapAdi, tutarYazi, islem.Aciklama);
                var satir = dgv.Rows[idx];
                satir.Tag = islem;
                satir.Cells["Tutar"].Style.ForeColor = etki >= 0 ? Color.FromArgb(16, 185, 129) : Color.FromArgb(220, 38, 38);
                satir.Cells["Tutar"].Style.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            }
        }

        private void GrafikleriYenile()
        {
            bool buAyMi = _cmbGrafikDonem.SelectedIndex == 0;
            var dagilim = buAyMi
                ? _finansServisi.KategoriGiderDagilimi(_aktifKullanici.Id, DateTime.Today.Month, DateTime.Today.Year)
                : _finansServisi.KategoriGiderDagilimi(_aktifKullanici.Id);

            _pastaGrafik.Baslik = buAyMi
                ? $"Kategori Bazlı Harcama Dağılımı ({DateTime.Today:MMMM yyyy})"
                : "Kategori Bazlı Harcama Dağılımı (Tüm Zamanlar)";
            _pastaGrafik.VeriAyarla(dagilim);

            var trend = _finansServisi.AylikTrendGetir(_aktifKullanici.Id, 6);
            _trendGrafik.VeriAyarla(trend);
        }

        private void ButceKartlariniYenile()
        {
            _flpButceKartlari.Controls.Clear();
            int ay = DateTime.Today.Month;
            int yil = DateTime.Today.Year;
            var hedefler = _finansServisi.ButceHedefleriGetir(_aktifKullanici.Id, ay, yil);

            foreach (var hedef in hedefler)
            {
                decimal harcanan = _finansServisi.KategoriAylikHarcamaGetir(_aktifKullanici.Id, hedef.Kategori, ay, yil);
                double yuzde = hedef.KullanimYuzdesiHesapla(harcanan);
                ButceDurumu durum = hedef.DurumBelirle(harcanan);

                (Color renk, string durumYazi) = durum switch
                {
                    ButceDurumu.Asildi => (Color.FromArgb(239, 68, 68), "LİMİT AŞILDI!"),
                    ButceDurumu.Uyari => (Color.FromArgb(245, 158, 11), "UYARI (%80+)"),
                    _ => (Color.FromArgb(16, 185, 129), "NORMAL")
                };

                var kart = new Panel
                {
                    Size = new Size(305, 138),
                    BackColor = Color.White,
                    BorderStyle = BorderStyle.FixedSingle,
                    Margin = new Padding(0, 0, 14, 14)
                };

                var ustSerit = new Panel { Dock = DockStyle.Top, Height = 5, BackColor = renk };
                var lblKat = new Label { Text = hedef.Kategori, Font = new Font("Segoe UI", 12f, FontStyle.Bold), ForeColor = Color.FromArgb(15, 23, 42), Location = new Point(14, 16), AutoSize = true };
                var lblRozet = new Label { Text = durumYazi, Font = new Font("Segoe UI", 8f, FontStyle.Bold), ForeColor = Color.White, BackColor = renk, Padding = new Padding(6, 2, 6, 2), Location = new Point(195, 18), AutoSize = true };
                var lblTutar = new Label { Text = $"Harcanan: {harcanan:N2} ₺ / Limit: {hedef.AylikLimit:N2} ₺", Font = new Font("Segoe UI", 9f), ForeColor = Color.FromArgb(71, 85, 105), Location = new Point(14, 48), AutoSize = true };

                var barArka = new Panel { Location = new Point(14, 74), Size = new Size(274, 16), BackColor = Color.FromArgb(226, 232, 240) };
                var barDolu = new Panel { Location = new Point(0, 0), Height = 16, Width = (int)(274 * Math.Min(100.0, yuzde) / 100.0), BackColor = renk };
                barArka.Controls.Add(barDolu);

                var lblYuzde = new Label { Text = $"Kullanım: %{yuzde:F1}", Font = new Font("Segoe UI", 9f, FontStyle.Bold), ForeColor = renk, Location = new Point(14, 100), AutoSize = true };

                var btnSil = new Button
                {
                    Text = "Sil",
                    Location = new Point(228, 96),
                    Size = new Size(60, 26),
                    BackColor = Color.FromArgb(254, 226, 226),
                    ForeColor = Color.FromArgb(185, 28, 28),
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                    Cursor = Cursors.Hand
                };
                btnSil.FlatAppearance.BorderSize = 0;
                btnSil.Click += (_, _) =>
                {
                    _finansServisi.ButceHedefiSil(hedef.Id);
                    TumVerileriYenile();
                };

                kart.Controls.AddRange([ustSerit, lblKat, lblRozet, lblTutar, barArka, lblYuzde, btnSil]);
                _flpButceKartlari.Controls.Add(kart);
            }
        }

        private void HesapTablosunuYenile()
        {
            _dgvHesaplar.Columns.Clear();
            _dgvHesaplar.Rows.Clear();

            _dgvHesaplar.Columns.Add("Ad", "Hesap Adı");
            _dgvHesaplar.Columns.Add("Tur", "Hesap Türü");
            _dgvHesaplar.Columns.Add("Bakiye", "Güncel Bakiye");
            _dgvHesaplar.Columns.Add("Detay", "Polimorfik Hesap Özeti");

            _dgvHesaplar.Columns["Ad"]!.Width = 180;
            _dgvHesaplar.Columns["Tur"]!.Width = 135;
            _dgvHesaplar.Columns["Bakiye"]!.Width = 135;
            _dgvHesaplar.Columns["Detay"]!.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

            foreach (var hesap in _finansServisi.HesaplariGetir(_aktifKullanici.Id))
            {
                int idx = _dgvHesaplar.Rows.Add(hesap.HesapAdi, hesap.HesapTuru, $"{hesap.Bakiye:N2} ₺", hesap.RaporOlustur());
                var row = _dgvHesaplar.Rows[idx];
                row.Tag = hesap;
                row.Cells["Bakiye"].Style.ForeColor = hesap.Bakiye >= 0 ? Color.FromArgb(16, 185, 129) : Color.FromArgb(220, 38, 38);
                row.Cells["Bakiye"].Style.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            }
        }

        // ==================== CRUD & RAPOR AKSIYONLARI ====================

        private void YeniIslemEkleAc()
        {
            var hesaplar = _finansServisi.HesaplariGetir(_aktifKullanici.Id);
            if (hesaplar.Count == 0)
            {
                MessageBox.Show("İşlem ekleyebilmek için önce en az bir hesap oluşturmalısınız.", "Hesap Gerekli", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using var frm = new IslemDuzenleForm(_aktifKullanici.Id, hesaplar);
            if (frm.ShowDialog(this) == DialogResult.OK && frm.SonucIslem != null)
            {
                try
                {
                    _finansServisi.IslemEkle(frm.SonucIslem);
                    TumVerileriYenile();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "İşlem Eklenemedi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void SeciliIslemiDuzenle()
        {
            if (_dgvIslemler.CurrentRow?.Tag is not FinansalIslem secili)
            {
                MessageBox.Show("Lütfen düzenlemek istediğiniz işlemi seçiniz.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var hesaplar = _finansServisi.HesaplariGetir(_aktifKullanici.Id);
            using var frm = new IslemDuzenleForm(_aktifKullanici.Id, hesaplar, secili);
            if (frm.ShowDialog(this) == DialogResult.OK && frm.SonucIslem != null)
            {
                try
                {
                    _finansServisi.IslemGuncelle(secili.Id, frm.SonucIslem);
                    TumVerileriYenile();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Güncelleme Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void SeciliIslemiSil()
        {
            if (_dgvIslemler.CurrentRow?.Tag is not FinansalIslem secili)
            {
                MessageBox.Show("Lütfen silmek istediğiniz işlemi seçiniz.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (MessageBox.Show($"'{secili.Kategori} - {secili.Tutar:N2} ₺' işlemini silmek istiyor musunuz?", "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                _finansServisi.IslemSil(secili.Id);
                TumVerileriYenile();
            }
        }

        private List<FinansalIslem> SeciliAralikIslemleriGetir()
        {
            DateTime bas = _dtpRaporBaslangic.Value.Date;
            DateTime bit = _dtpRaporBitis.Value.Date;
            return _finansServisi.IslemleriGetir(_aktifKullanici.Id)
                .Where(i => i.Tarih.Date >= bas && i.Tarih.Date <= bit)
                .ToList();
        }

        private void RaporOnizlemeGuncelle()
        {
            string gecici = Path.GetTempFileName();
            try
            {
                var islemler = SeciliAralikIslemleriGetir();
                var hesaplar = _finansServisi.HesaplariGetir(_aktifKullanici.Id);
                var hedefler = _finansServisi.ButceHedefleriGetir(_aktifKullanici.Id, DateTime.Today.Month, DateTime.Today.Year);
                _raporServisi.TextRaporuKaydet(gecici, _aktifKullanici, _dtpRaporBaslangic.Value.Date, _dtpRaporBitis.Value.Date, hesaplar, islemler, hedefler);
                _txtRaporOnizleme.Text = File.ReadAllText(gecici, Encoding.UTF8);
            }
            finally
            {
                if (File.Exists(gecici)) File.Delete(gecici);
            }
        }

        private void RaporKaydet(bool csvMi)
        {
            using var sfd = new SaveFileDialog
            {
                Filter = csvMi ? "CSV Dosyası (*.csv)|*.csv" : "Metin Dosyası (*.txt)|*.txt",
                FileName = $"BudgetMaster_Rapor_{DateTime.Now:yyyyMMdd}.{(csvMi ? "csv" : "txt")}"
            };

            if (sfd.ShowDialog(this) != DialogResult.OK) return;

            var islemler = SeciliAralikIslemleriGetir();
            if (csvMi)
            {
                _raporServisi.CsvRaporuKaydet(sfd.FileName, islemler);
            }
            else
            {
                var hesaplar = _finansServisi.HesaplariGetir(_aktifKullanici.Id);
                var hedefler = _finansServisi.ButceHedefleriGetir(_aktifKullanici.Id, DateTime.Today.Month, DateTime.Today.Year);
                _raporServisi.TextRaporuKaydet(sfd.FileName, _aktifKullanici, _dtpRaporBaslangic.Value.Date, _dtpRaporBitis.Value.Date, hesaplar, islemler, hedefler);
            }

            MessageBox.Show($"Rapor başarıyla kaydedildi:\n{sfd.FileName}", "Dışa Aktarma Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // ==================== YARDIMCI UI METOTLARI ====================

        private static Button AksiyonButonu(string metin, Color renk, int x, int y, int genislik)
        {
            var btn = new Button
            {
                Text = metin,
                Location = new Point(x, y),
                Size = new Size(genislik, 34),
                BackColor = renk,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        private static DataGridView TabloStille(DataGridView dgv)
        {
            dgv.BackgroundColor = Color.White;
            dgv.BorderStyle = BorderStyle.None;
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.ReadOnly = true;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.MultiSelect = false;
            dgv.RowHeadersVisible = false;
            dgv.EnableHeadersVisualStyles = false;
            dgv.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
            dgv.RowTemplate.Height = 32;
            dgv.GridColor = Color.FromArgb(241, 245, 249);
            dgv.ColumnHeadersHeight = 36;
            dgv.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.FromArgb(241, 245, 249),
                ForeColor = Color.FromArgb(51, 65, 85),
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                Alignment = DataGridViewContentAlignment.MiddleLeft
            };
            dgv.DefaultCellStyle = new DataGridViewCellStyle
            {
                SelectionBackColor = Color.FromArgb(219, 234, 254),
                SelectionForeColor = Color.FromArgb(15, 23, 42),
                Font = new Font("Segoe UI", 9.5f)
            };
            return dgv;
        }
    }
}
