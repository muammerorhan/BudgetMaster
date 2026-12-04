namespace BudgetMaster.Models
{
    /// <summary>
    /// Nakit / Banka vadesiz hesabı. Negatif bakiyeye düşülmesini engeller.
    /// </summary>
    public class VadesizHesap : Hesap
    {
        public string BankaAdi { get; set; } = "Nakit / Genel";

        public override string HesapTuru => "Vadesiz Hesap";

        public override bool LimitKontrol(decimal harcamaTutari, out string mesaj)
        {
            if (!base.LimitKontrol(harcamaTutari, out mesaj))
                return false;

            if (harcamaTutari > Bakiye)
            {
                mesaj = $"{HesapAdi} hesabında yetersiz bakiye! (Mevcut: {Bakiye:N2} ₺, İstenen: {harcamaTutari:N2} ₺)";
                return false;
            }

            mesaj = "Vadesiz hesap bakiyesi yeterli.";
            return true;
        }

        public override string RaporOlustur()
        {
            return $"{base.RaporOlustur()} | Banka: {BankaAdi}";
        }
    }
}
