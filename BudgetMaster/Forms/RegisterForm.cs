using BudgetMaster.Models;
using BudgetMaster.Services;

namespace BudgetMaster.Forms
{
    public class RegisterForm : Form
    {
        private readonly FinansServisi _finansServisi;
        private TextBox _txtAdSoyad = null!;
        private TextBox _txtEposta = null!;
        private TextBox _txtSifre = null!;
        private TextBox _txtSifreTekrar = null!;

        public Kullanici? OlusturulanKullanici { get; private set; }

        public RegisterForm(FinansServisi finansServisi)
        {
            _finansServisi = finansServisi;
            ArayuzuOlustur();
        }

        private void ArayuzuOlustur()
        {
            Text = "BudgetMaster - Yeni Kullanıcı Kaydı";
            Size = new Size(430, 420);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            BackColor = Color.White;
            Font = new Font("Segoe UI", 10f);

            var lblBaslik = new Label
            {
                Text = "Yeni Hesap Oluştur",
                Font = new Font("Segoe UI", 15f, FontStyle.Bold),
                ForeColor = Color.FromArgb(15, 23, 42),
                Location = new Point(30, 20),
                AutoSize = true
            };

            int y = 70;
            _txtAdSoyad = AlanEkle("Ad Soyad", ref y, false);
            _txtEposta = AlanEkle("E-Posta Adresi", ref y, false);
            _txtSifre = AlanEkle("Şifre (En az 4 karakter)", ref y, true);
            _txtSifreTekrar = AlanEkle("Şifre Tekrar", ref y, true);

            var btnKaydet = new Button
            {
                Text = "Kayıt Ol",
                Location = new Point(30, y + 10),
                Size = new Size(350, 40),
                BackColor = Color.FromArgb(16, 185, 129),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnKaydet.FlatAppearance.BorderSize = 0;
            btnKaydet.Click += BtnKaydet_Click;

            Controls.Add(lblBaslik);
            Controls.Add(btnKaydet);
            AcceptButton = btnKaydet;
        }

        private TextBox AlanEkle(string etiket, ref int y, bool sifreMi)
        {
            var lbl = new Label
            {
                Text = etiket,
                Location = new Point(30, y),
                AutoSize = true,
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                ForeColor = Color.FromArgb(51, 65, 85)
            };
            var txt = new TextBox
            {
                Location = new Point(30, y + 22),
                Size = new Size(350, 28),
                UseSystemPasswordChar = sifreMi
            };
            Controls.Add(lbl);
            Controls.Add(txt);
            y += 64;
            return txt;
        }

        private void BtnKaydet_Click(object? sender, EventArgs e)
        {
            try
            {
                if (_txtSifre.Text != _txtSifreTekrar.Text)
                {
                    MessageBox.Show("Girilen şifreler birbiriyle eşleşmiyor!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                OlusturulanKullanici = _finansServisi.KayitOl(_txtAdSoyad.Text, _txtEposta.Text, _txtSifre.Text);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Kayıt Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
