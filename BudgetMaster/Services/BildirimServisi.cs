using BudgetMaster.Interfaces;

namespace BudgetMaster.Services
{
    /// <summary>
    /// IBildirimGonderici arayüzünü uygulayan Windows Forms bildirim servisi.
    /// </summary>
    public class BildirimServisi : IBildirimGonderici
    {
        public List<string> SonBildirimler { get; } = new();

        public void BildirimGonder(string baslik, string mesaj, BildirimSeviyesi seviye)
        {
            SonBildirimler.Insert(0, $"[{DateTime.Now:HH:mm}] {baslik}: {mesaj}");
            if (SonBildirimler.Count > 20)
                SonBildirimler.RemoveAt(SonBildirimler.Count - 1);

            MessageBoxIcon ikon = seviye switch
            {
                BildirimSeviyesi.Kritik => MessageBoxIcon.Error,
                BildirimSeviyesi.Uyari => MessageBoxIcon.Warning,
                _ => MessageBoxIcon.Information
            };

            MessageBox.Show(mesaj, baslik, MessageBoxButtons.OK, ikon);
        }
    }
}
