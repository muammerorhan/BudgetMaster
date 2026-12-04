namespace BudgetMaster.Models
{
    /// <summary>
    /// FinansalIslem sınıfından kalıtım alan Gelir işlemi sınıfı.
    /// </summary>
    public class GelirIslemi : FinansalIslem
    {
        public string GelirKaynagi { get; set; } = "Maaş / Genel";
        public bool DuzenliMi { get; set; }

        public override string IslemTuru => "Gelir";

        public override decimal BakiyeEtkisiHesapla() => +Tutar;

        public override string RaporOlustur()
        {
            string duzenliEtiket = DuzenliMi ? " (Düzenli)" : "";
            return $"{base.RaporOlustur()} [Kaynak: {GelirKaynagi}{duzenliEtiket}]";
        }
    }
}
