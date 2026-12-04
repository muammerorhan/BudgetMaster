namespace BudgetMaster.Models
{
    /// <summary>
    /// Kredi kartı hesabı. Kredi limiti ve hesap kesim günü kurallarını uygular.
    /// Kredi kartında negatif bakiye güncel borcu ifade eder.
    /// </summary>
    public class KrediKartiHesabi : Hesap
    {
        private decimal _krediLimiti = 25000m;
        private int _hesapKesimGunu = 15;

        public decimal KrediLimiti
        {
            get => _krediLimiti;
            set
            {
                if (value < 0)
                    throw new ArgumentException("Kredi limiti negatif olamaz.");
                _krediLimiti = Math.Round(value, 2);
            }
        }

        public int HesapKesimGunu
        {
            get => _hesapKesimGunu;
            set
            {
                if (value < 1 || value > 31)
                    throw new ArgumentException("Hesap kesim günü 1 ile 31 arasında olmalıdır.");
                _hesapKesimGunu = value;
            }
        }

        public override string HesapTuru => "Kredi Kartı";

        public decimal KullanilabilirLimit => KrediLimiti + Bakiye;

        public override bool LimitKontrol(decimal harcamaTutari, out string mesaj)
        {
            if (!base.LimitKontrol(harcamaTutari, out mesaj))
                return false;

            if (harcamaTutari > KullanilabilirLimit)
            {
                mesaj = $"{HesapAdi} kart limiti aşılıyor! (Kullanılabilir Limit: {KullanilabilirLimit:N2} ₺)";
                return false;
            }

            mesaj = "Kredi kartı limiti uygun.";
            return true;
        }

        public override string RaporOlustur()
        {
            return $"{base.RaporOlustur()} | Limit: {KrediLimiti:N2} TL | Kullanılabilir: {KullanilabilirLimit:N2} TL | Kesim Günü: {HesapKesimGunu}";
        }
    }
}
