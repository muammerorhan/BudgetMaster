namespace BudgetMaster.Interfaces
{
    public enum BildirimSeviyesi
    {
        Bilgi,
        Uyari,
        Kritik
    }

    /// <summary>
    /// Bütçe aşımı veya kritik bakiye durumlarında kullanıcıyı uyaran bildirim arayüzü.
    /// </summary>
    public interface IBildirimGonderici
    {
        void BildirimGonder(string baslik, string mesaj, BildirimSeviyesi seviye);
    }
}
