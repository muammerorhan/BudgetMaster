namespace BudgetMaster.Models
{
    /// <summary>
    /// FinansalIslem sınıfından kalıtım alan Gider işlemi sınıfı.
    /// </summary>
    public class GiderIslemi : FinansalIslem
    {
        public bool ZorunluMu { get; set; } = true;

        public override string IslemTuru => "Gider";

        public override decimal BakiyeEtkisiHesapla() => -Tutar;

        public override string RaporOlustur()
        {
            string oncelik = ZorunluMu ? "Zorunlu" : "İsteğe Bağlı";
            return $"{base.RaporOlustur()} [{oncelik}]";
        }
    }
}
