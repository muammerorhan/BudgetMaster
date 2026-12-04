namespace BudgetMaster.Models
{
    /// <summary>
    /// Birikim / Tasarruf hesabı. Hedef tutar ve yıllık faiz getiri hesaplaması içerir.
    /// </summary>
    public class BirikimHesabi : Hesap
    {
        private decimal _yillikFaizOrani = 35m;
        private decimal _hedefTutar = 100000m;

        public decimal YillikFaizOrani
        {
            get => _yillikFaizOrani;
            set
            {
                if (value < 0 || value > 200)
                    throw new ArgumentException("Faiz oranı 0 ile 200 arasında olmalıdır.");
                _yillikFaizOrani = value;
            }
        }

        public decimal HedefTutar
        {
            get => _hedefTutar;
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Hedef tutar 0'dan büyük olmalıdır.");
                _hedefTutar = Math.Round(value, 2);
            }
        }

        public override string HesapTuru => "Birikim Hesabı";

        public decimal AylikTahminiGetiriHesapla()
        {
            return Math.Round(Bakiye * (YillikFaizOrani / 100m) / 12m, 2);
        }

        public override bool LimitKontrol(decimal harcamaTutari, out string mesaj)
        {
            if (!base.LimitKontrol(harcamaTutari, out mesaj))
                return false;

            if (harcamaTutari > Bakiye)
            {
                mesaj = $"{HesapAdi} birikim hesabında yeterli tutar yok! (Mevcut: {Bakiye:N2} ₺)";
                return false;
            }

            mesaj = "Birikim hesabından çekim yapılabilir.";
            return true;
        }

        public override string RaporOlustur()
        {
            return $"{base.RaporOlustur()} | Hedef: {HedefTutar:N2} TL | Tahmini Aylık Getiri: {AylikTahminiGetiriHesapla():N2} TL";
        }
    }
}
