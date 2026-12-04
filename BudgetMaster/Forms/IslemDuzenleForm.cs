using BudgetMaster.Models;
using BudgetMaster.Services;

namespace BudgetMaster.Forms
{
    public class IslemDuzenleForm : Form
    {
        private readonly string _kullaniciId;
        private readonly List<Hesap> _hesaplar;
        private readonly FinansalIslem? _mevcutIslem;

        private RadioButton _rbGider = null!;
        private RadioButton _rbGelir = null!;
        private ComboBox _cmbHesap = null!;
        private ComboBox _cmbKategori = null!;
        private NumericUpDown _numTutar = null!;
        private DateTimePicker _dtpTarih = null!;
        private TextBox _txtAciklama = null!;
        private CheckBox _chkOzel = null!;
        private TextBox _txtGelirKaynagi = null!;
        private Label _lblGelirKaynagi = null!;

        public FinansalIslem? SonucIslem { get; private set; }

        public IslemDuzenleForm(string kullaniciId, List<Hesap> hesaplar, FinansalIslem? mevcutIslem = null)
        {
            _kullaniciId = kullaniciId;
            _hesaplar = hesaplar;
            _mevcutIslem = mevcutIslem;
            ArayuzuOlustur();
            MevcutVeriyiYukle();
        }

        private void ArayuzuOlustur()
        {
            Text = _mevcutIslem == null ? "Yeni Gelir / Gider İşlemi" : "İşlemi Düzenle";
            Size = new Size(460, 520);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            BackColor = Color.White;
            Font = new Font("Segoe UI", 9.5f);

            var lblTur = new Label { Text = "İşlem Türü", Location = new Point(28, 20), AutoSize = true, Font = new Font("Segoe UI", 9.5f, FontStyle.Bold) };
            _rbGider = new RadioButton { Text = "Gider (Harcama)", Location = new Point(28, 46), AutoSize = true, Checked = true };
            _rbGelir = new RadioButton { Text = "Gelir (Kazanç)", Location = new Point(190, 46), AutoSize = true };
            _rbGider.CheckedChanged += (_, _) => TurDegisti();
            _rbGelir.CheckedChanged += (_, _) => TurDegisti();

            var lblHesap = new Label { Text = "Hesap", Location = new Point(28, 82), AutoSize = true, Font = new Font("Segoe UI", 9.5f, FontStyle.Bold) };
            _cmbHesap = new ComboBox { Location = new Point(28, 106), Size = new Size(385, 28), DropDownStyle = ComboBoxStyle.DropDownList };
            foreach (var h in _hesaplar) _cmbHesap.Items.Add(h);
            if (_cmbHesap.Items.Count > 0) _cmbHesap.SelectedIndex = 0;

            var lblKategori = new Label { Text = "Kategori", Location = new Point(28, 146), AutoSize = true, Font = new Font("Segoe UI", 9.5f, FontStyle.Bold) };
            _cmbKategori = new ComboBox { Location = new Point(28, 170), Size = new Size(185, 28), DropDownStyle = ComboBoxStyle.DropDownList };

            var lblTutar = new Label { Text = "Tutar (₺)", Location = new Point(228, 146), AutoSize = true, Font = new Font("Segoe UI", 9.5f, FontStyle.Bold) };
            _numTutar = new NumericUpDown
            {
                Location = new Point(228, 170),
                Size = new Size(185, 28),
                DecimalPlaces = 2,
                Maximum = 10_000_000m,
                Minimum = 0.01m,
                Value = 100m,
                ThousandsSeparator = true
            };

            var lblTarih = new Label { Text = "İşlem Tarihi", Location = new Point(28, 210), AutoSize = true, Font = new Font("Segoe UI", 9.5f, FontStyle.Bold) };
            _dtpTarih = new DateTimePicker { Location = new Point(28, 234), Size = new Size(385, 28), Format = DateTimePickerFormat.Short };

            var lblAciklama = new Label { Text = "Açıklama", Location = new Point(28, 274), AutoSize = true, Font = new Font("Segoe UI", 9.5f, FontStyle.Bold) };
            _txtAciklama = new TextBox { Location = new Point(28, 298), Size = new Size(385, 28), PlaceholderText = "İşlemle ilgili kısa not..." };

            _lblGelirKaynagi = new Label { Text = "Gelir Kaynağı", Location = new Point(28, 336), AutoSize = true, Font = new Font("Segoe UI", 9.5f, FontStyle.Bold), Visible = false };
            _txtGelirKaynagi = new TextBox { Location = new Point(28, 360), Size = new Size(210, 28), Text = "Maaş / Genel", Visible = false };

            _chkOzel = new CheckBox { Text = "Zorunlu Harcama", Location = new Point(28, 344), AutoSize = true, Checked = true };

            var btnKaydet = new Button
            {
                Text = "Kaydet",
                Location = new Point(210, 418),
                Size = new Size(203, 38),
                BackColor = Color.FromArgb(37, 99, 235),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnKaydet.FlatAppearance.BorderSize = 0;
            btnKaydet.Click += BtnKaydet_Click;

            var btnIptal = new Button
            {
                Text = "İptal",
                Location = new Point(28, 418),
                Size = new Size(165, 38),
                BackColor = Color.FromArgb(241, 245, 249),
                ForeColor = Color.FromArgb(51, 65, 85),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnIptal.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnIptal.Click += (_, _) => { DialogResult = DialogResult.Cancel; Close(); };

            Controls.AddRange([
                lblTur, _rbGider, _rbGelir, lblHesap, _cmbHesap,
                lblKategori, _cmbKategori, lblTutar, _numTutar,
                lblTarih, _dtpTarih, lblAciklama, _txtAciklama,
                _lblGelirKaynagi, _txtGelirKaynagi, _chkOzel, btnKaydet, btnIptal
            ]);

            TurDegisti();
            AcceptButton = btnKaydet;
        }

        private void TurDegisti()
        {
            _cmbKategori.Items.Clear();
            if (_rbGelir.Checked)
            {
                _cmbKategori.Items.AddRange(FinansServisi.GelirKategorileri);
                _lblGelirKaynagi.Visible = true;
                _txtGelirKaynagi.Visible = true;
                _chkOzel.Text = "Düzenli Gelir";
                _chkOzel.Location = new Point(255, 363);
            }
            else
            {
                _cmbKategori.Items.AddRange(FinansServisi.GiderKategorileri);
                _lblGelirKaynagi.Visible = false;
                _txtGelirKaynagi.Visible = false;
                _chkOzel.Text = "Zorunlu Harcama";
                _chkOzel.Location = new Point(28, 344);
            }

            if (_cmbKategori.Items.Count > 0)
                _cmbKategori.SelectedIndex = 0;
        }

        private void MevcutVeriyiYukle()
        {
            if (_mevcutIslem == null) return;

            if (_mevcutIslem is GelirIslemi gelir)
            {
                _rbGelir.Checked = true;
                _txtGelirKaynagi.Text = gelir.GelirKaynagi;
                _chkOzel.Checked = gelir.DuzenliMi;
            }
            else if (_mevcutIslem is GiderIslemi gider)
            {
                _rbGider.Checked = true;
                _chkOzel.Checked = gider.ZorunluMu;
            }

            var hesapIdx = _hesaplar.FindIndex(h => h.Id == _mevcutIslem.HesapId);
            if (hesapIdx >= 0) _cmbHesap.SelectedIndex = hesapIdx;

            int katIdx = _cmbKategori.Items.IndexOf(_mevcutIslem.Kategori);
            if (katIdx >= 0) _cmbKategori.SelectedIndex = katIdx;

            _numTutar.Value = Math.Clamp(_mevcutIslem.Tutar, _numTutar.Minimum, _numTutar.Maximum);
            _dtpTarih.Value = _mevcutIslem.Tarih;
            _txtAciklama.Text = _mevcutIslem.Aciklama;
        }

        private void BtnKaydet_Click(object? sender, EventArgs e)
        {
            if (_cmbHesap.SelectedItem is not Hesap seciliHesap)
            {
                MessageBox.Show("Lütfen bir hesap seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string kategori = _cmbKategori.SelectedItem?.ToString() ?? "Diğer";

                if (_rbGelir.Checked)
                {
                    SonucIslem = new GelirIslemi
                    {
                        KullaniciId = _kullaniciId,
                        HesapId = seciliHesap.Id,
                        Kategori = kategori,
                        Tutar = _numTutar.Value,
                        Tarih = _dtpTarih.Value.Date,
                        Aciklama = _txtAciklama.Text,
                        GelirKaynagi = string.IsNullOrWhiteSpace(_txtGelirKaynagi.Text) ? "Genel" : _txtGelirKaynagi.Text.Trim(),
                        DuzenliMi = _chkOzel.Checked
                    };
                }
                else
                {
                    SonucIslem = new GiderIslemi
                    {
                        KullaniciId = _kullaniciId,
                        HesapId = seciliHesap.Id,
                        Kategori = kategori,
                        Tutar = _numTutar.Value,
                        Tarih = _dtpTarih.Value.Date,
                        Aciklama = _txtAciklama.Text,
                        ZorunluMu = _chkOzel.Checked
                    };
                }

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Doğrulama Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
