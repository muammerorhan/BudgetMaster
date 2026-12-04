namespace BudgetMaster.Models
{
    /// <summary>
    /// JSON dosyasına serileştirilecek tüm uygulama verilerinin kök kapsayıcısı.
    /// </summary>
    public class UygulamaVerisi
    {
        public List<Kullanici> Kullanicilar { get; set; } = new();
        public List<Hesap> Hesaplar { get; set; } = new();
        public List<FinansalIslem> Islemler { get; set; } = new();
        public List<ButceHedefi> ButceHedefleri { get; set; } = new();
    }
}
