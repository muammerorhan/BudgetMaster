using BudgetMaster.Forms;
using BudgetMaster.Services;

namespace BudgetMaster
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            var dosyaYonetici = new DosyaYonetici();
            var bildirimServisi = new BildirimServisi();
            var finansServisi = new FinansServisi(dosyaYonetici, bildirimServisi);
            var raporServisi = new RaporServisi();

            while (true)
            {
                using var loginForm = new LoginForm(finansServisi);
                if (loginForm.ShowDialog() != DialogResult.OK || loginForm.GirisYapanKullanici == null)
                    break;

                using var mainForm = new MainForm(loginForm.GirisYapanKullanici, finansServisi, raporServisi);
                Application.Run(mainForm);

                if (!mainForm.CikisYapildi)
                    break;
            }
        }
    }
}
