using BudgetMaster.Models;

namespace BudgetMaster.Forms
{
    public class HesapEkleForm : Form
    {
        private readonly string _kullaniciId;
        private ComboBox _cmbTur = null!;
        private TextBox _txtAd = null!;
        private NumericUpDown _numBakiye = null!;

        // Türe özel dinamik alanlar
        private Label _lblEk1 = null!;
        private TextBox _txtEk1 = null!;
        private NumericUpDown _numEk1 = null!;
        private Label _lblEk2 = null!;
        private NumericUpDown _numEk2 = null!;

        public Hesap? OlusturulanHesap { get; private set; }

        public HesapEkleForm(string kullaniciId)
        {
            _kullaniciId = kullaniciId;
            ArayuzuOlustur();
        }

        private void ArayuzuOlustur()
        {
            Text = "Yeni Hesap Oluştur";
            Size = new Size(430, 420);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            BackColor = Color.White;
            Font = new Font("Segoe UI", 9.5f);

            var lblTur = new Label { Text = "Hesap Türü", Location = new Point(28, 20), AutoSize = true, Font = new Font("Segoe UI", 9.5f, FontStyle.Bold) };
            _cmbTur = new ComboBox { Location = new Point(28, 44), Size = new Size(355, 28), DropDownStyle = ComboBoxStyle.DropDownList };
            _cmbTur.Items.AddRange(["Vadesiz Hesap", "Kredi Kartı", "Birikim Hesabı"]);
            _cmbTur.SelectedIndex = 0;
            _cmbTur.SelectedIndexChanged += (_, _) => TurDegisti();

            var lblAd = new Label { Text = "Hesap Adı", Location = new Point(28, 84), AutoSize = true, Font = new Font("Segoe UI", 9.5f, FontStyle.Bold) };
            _txtAd = new TextBox { Location = new Point(28, 108), Size = new Size(355, 28), PlaceholderText = "Örn: Maaş Hesabım, Tatil Birikimi" };

            var lblBakiye = new Label { Text = "Başlangıç Bakiyesi (₺)", Location = new Point(28, 148), AutoSize = true, Font = new Font("Segoe UI", 9.5f, FontStyle.Bold) };
            _numBakiye = new NumericUpDown
            {
                Location = new Point(28, 172),
                Size = new Size(355, 28),
                DecimalPlaces = 2,
                Minimum = -1_000_000m,
                Maximum = 50_000_000m,
                ThousandsSeparator = true
            };

            _lblEk1 = new Label { Location = new Point(28, 212), AutoSize = true, Font = new Font("Segoe UI", 9.5f, FontStyle.Bold) };
            _txtEk1 = new TextBox { Location = new Point(28, 236), Size = new Size(355, 28) };
            _numEk1 = new NumericUpDown { Location = new Point(28, 236), Size = new Size(170, 28), DecimalPlaces = 2, Maximum = 10_000_000m, ThousandsSeparator = true };

            _lblEk2 = new Label { Location = new Point(213, 212), AutoSize = true, Font = new Font("Segoe UI", 9.5f, FontStyle.Bold) };
            _numEk2 = new NumericUpDown { Location = new Point(213, 236), Size = new Size(170, 28), DecimalPlaces = 2, Maximum = 50_000_000m, ThousandsSeparator = true };

            var btnKaydet = new Button
            {
                Text = "Hesabı Oluştur",
                Location = new Point(28, 305),
                Size = new Size(355, 40),
                BackColor = Color.FromArgb(16, 185, 129),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnKaydet.FlatAppearance.BorderSize = 0;
            btnKaydet.Click += BtnKaydet_Click;

            Controls.AddRange([lblTur, _cmbTur, lblAd, _txtAd, lblBakiye, _numBakiye, _lblEk1, _txtEk1, _numEk1, _lblEk2, _numEk2, btnKaydet]);
            TurDegisti();
            AcceptButton = btnKaydet;
        }

        private void TurDegisti()
        {
            if (_cmbTur.SelectedIndex == 0) // Vadesiz
            {
                _lblEk1.Text = "Banka Adı / Nakit";
                _txtEk1.Text = "Nakit / Banka";
                _txtEk1.Visible = true;
                _numEk1.Visible = false;
                _lblEk2.Visible = false;
                _numEk2.Visible = false;
            }
            else if (_cmbTur.SelectedIndex == 1) // Kredi Kartı
            {
                _lblEk1.Text = "Kredi Limiti (₺)";
                _txtEk1.Visible = false;
                _numEk1.Visible = true;
                _numEk1.DecimalPlaces = 2;
                _numEk1.Maximum = 10_000_000m;
                _numEk1.Value = 30000m;

                _lblEk2.Text = "Hesap Kesim Günü (1-31)";
                _lblEk2.Visible = true;
                _numEk2.Visible = true;
                _numEk2.DecimalPlaces = 0;
                _numEk2.Minimum = 1;
                _numEk2.Maximum = 31;
                _numEk2.Value = 15;
            }
            else // Birikim
            {
                _lblEk1.Text = "Yıllık Faiz Oranı (%)";
                _txtEk1.Visible = false;
                _numEk1.Visible = true;
                _numEk1.DecimalPlaces = 1;
                _numEk1.Maximum = 200m;
                _numEk1.Value = 40m;

                _lblEk2.Text = "Birikim Hedef Tutarı (₺)";
                _lblEk2.Visible = true;
                _numEk2.Visible = true;
                _numEk2.DecimalPlaces = 2;
                _numEk2.Minimum = 1;
                _numEk2.Maximum = 50_000_000m;
                _numEk2.Value = 100000m;
            }
        }

        private void BtnKaydet_Click(object? sender, EventArgs e)
        {
            try
            {
                if (_cmbTur.SelectedIndex == 0)
                {
                    OlusturulanHesap = new VadesizHesap
                    {
                        KullaniciId = _kullaniciId,
                        HesapAdi = _txtAd.Text,
                        Bakiye = _numBakiye.Value,
                        BankaAdi = string.IsNullOrWhiteSpace(_txtEk1.Text) ? "Genel" : _txtEk1.Text.Trim()
                    };
                }
                else if (_cmbTur.SelectedIndex == 1)
                {
                    OlusturulanHesap = new KrediKartiHesabi
                    {
                        KullaniciId = _kullaniciId,
                        HesapAdi = _txtAd.Text,
                        Bakiye = _numBakiye.Value,
                        KrediLimiti = _numEk1.Value,
                        HesapKesimGunu = (int)_numEk2.Value
                    };
                }
                else
                {
                    OlusturulanHesap = new BirikimHesabi
                    {
                        KullaniciId = _kullaniciId,
                        HesapAdi = _txtAd.Text,
                        Bakiye = _numBakiye.Value,
                        YillikFaizOrani = _numEk1.Value,
                        HedefTutar = _numEk2.Value
                    };
                }

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Hesap Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
