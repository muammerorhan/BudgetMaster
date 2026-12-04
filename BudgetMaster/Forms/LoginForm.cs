using BudgetMaster.Models;
using BudgetMaster.Services;

namespace BudgetMaster.Forms
{
    public class LoginForm : Form
    {
        private readonly FinansServisi _finansServisi;
        private TextBox _txtEposta = null!;
        private TextBox _txtSifre = null!;
        private Label _lblHata = null!;

        public Kullanici? GirisYapanKullanici { get; private set; }

        public LoginForm(FinansServisi finansServisi)
        {
            _finansServisi = finansServisi;
            ArayuzuOlustur();
        }

        private void ArayuzuOlustur()
        {
            Text = "BudgetMaster - Giriş";
            Size = new Size(460, 500);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            BackColor = Color.FromArgb(241, 245, 249);
            Font = new Font("Segoe UI", 10f);

            var kart = new Panel
            {
                Size = new Size(370, 400),
                Location = new Point(37, 28),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            var lblLogo = new Label
            {
                Text = "BudgetMaster",
                Font = new Font("Segoe UI", 20f, FontStyle.Bold),
                ForeColor = Color.FromArgb(15, 23, 42),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(330, 42),
                Location = new Point(20, 22)
            };

            var lblAltBaslik = new Label
            {
                Text = "Kişisel Finans ve Akıllı Bütçe Yönetimi",
                Font = new Font("Segoe UI", 9.5f),
                ForeColor = Color.FromArgb(100, 116, 139),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(330, 24),
                Location = new Point(20, 64)
            };

            var lblEposta = new Label
            {
                Text = "E-Posta Adresi",
                ForeColor = Color.FromArgb(51, 65, 85),
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                Location = new Point(30, 110),
                AutoSize = true
            };

            _txtEposta = new TextBox
            {
                Location = new Point(30, 134),
                Size = new Size(310, 30),
                PlaceholderText = "ornek@eposta.com",
                Text = "demo@budgetmaster.com"
            };

            var lblSifre = new Label
            {
                Text = "Şifre",
                ForeColor = Color.FromArgb(51, 65, 85),
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                Location = new Point(30, 178),
                AutoSize = true
            };

            _txtSifre = new TextBox
            {
                Location = new Point(30, 202),
                Size = new Size(310, 30),
                UseSystemPasswordChar = true,
                PlaceholderText = "Şifrenizi giriniz",
                Text = "1234"
            };

            _lblHata = new Label
            {
                ForeColor = Color.FromArgb(220, 38, 38),
                Font = new Font("Segoe UI", 9f),
                Location = new Point(30, 238),
                Size = new Size(310, 22),
                Text = ""
            };

            var btnGiris = new Button
            {
                Text = "Giriş Yap",
                Location = new Point(30, 268),
                Size = new Size(310, 40),
                BackColor = Color.FromArgb(37, 99, 235),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnGiris.FlatAppearance.BorderSize = 0;
            btnGiris.Click += BtnGiris_Click;

            var btnKayit = new Button
            {
                Text = "Yeni Hesap Oluştur",
                Location = new Point(30, 318),
                Size = new Size(310, 36),
                BackColor = Color.FromArgb(241, 245, 249),
                ForeColor = Color.FromArgb(30, 41, 59),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnKayit.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnKayit.Click += BtnKayit_Click;

            var lblDemoBilgi = new Label
            {
                Text = "Demo Giriş: demo@budgetmaster.com / 1234",
                Font = new Font("Segoe UI", 8.5f),
                ForeColor = Color.FromArgb(100, 116, 139),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(330, 22),
                Location = new Point(20, 364)
            };

            kart.Controls.AddRange([lblLogo, lblAltBaslik, lblEposta, _txtEposta, lblSifre, _txtSifre, _lblHata, btnGiris, btnKayit, lblDemoBilgi]);
            Controls.Add(kart);

            AcceptButton = btnGiris;
        }

        private void BtnGiris_Click(object? sender, EventArgs e)
        {
            _lblHata.Text = "";
            var kullanici = _finansServisi.GirisYap(_txtEposta.Text, _txtSifre.Text);
            if (kullanici == null)
            {
                _lblHata.Text = "E-posta adresi veya şifre hatalı!";
                return;
            }

            GirisYapanKullanici = kullanici;
            DialogResult = DialogResult.OK;
            Close();
        }

        private void BtnKayit_Click(object? sender, EventArgs e)
        {
            using var kayitForm = new RegisterForm(_finansServisi);
            if (kayitForm.ShowDialog(this) == DialogResult.OK && kayitForm.OlusturulanKullanici != null)
            {
                _txtEposta.Text = kayitForm.OlusturulanKullanici.Eposta;
                _txtSifre.Text = "";
                _txtSifre.Focus();
                MessageBox.Show("Kayıt başarıyla oluşturuldu! Şimdi giriş yapabilirsiniz.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}
