using BudgetMaster.Interfaces;

namespace BudgetMaster.Models
{
    public enum ButceDurumu
    {
        Normal,
        Uyari,
        Asildi
    }

    /// <summary>
    /// Kategori bazlı aylık harcama limitlerini temsil eden sınıf.
    /// </summary>
    public class ButceHedefi : IRaporlanabilir
    {
        private decimal _aylikLimit;
        private string _kategori = "Genel";

        public string Id { get; set; } = Guid.NewGuid().ToString("N")[..8].ToUpper();
        public string KullaniciId { get; set; } = string.Empty;
        public int Ay { get; set; } = DateTime.Now.Month;
        public int Yil { get; set; } = DateTime.Now.Year;

        public string Kategori
        {
            get => _kategori;
            set => _kategori = string.IsNullOrWhiteSpace(value) ? "Genel" : value.Trim();
        }

        public decimal AylikLimit
        {
            get => _aylikLimit;
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Aylık bütçe limiti 0'dan büyük olmalıdır.");
                _aylikLimit = Math.Round(value, 2);
            }
        }

        public double KullanimYuzdesiHesapla(decimal harcanan)
        {
            if (AylikLimit <= 0) return 0;
            return Math.Round((double)(harcanan / AylikLimit) * 100.0, 1);
        }

        public ButceDurumu DurumBelirle(decimal harcanan)
        {
            double yuzde = KullanimYuzdesiHesapla(harcanan);
            if (yuzde >= 100.0) return ButceDurumu.Asildi;
            if (yuzde >= 80.0) return ButceDurumu.Uyari;
            return ButceDurumu.Normal;
        }

        public string RaporOlustur()
        {
            return $"Bütçe Hedefi ({Ay:D2}/{Yil}) | Kategori: {Kategori,-14} | Limit: {AylikLimit:N2} TL";
        }

        public string CsvSatiriOlustur()
        {
            return $"{Id};{Yil}-{Ay:D2};{Kategori};{AylikLimit:F2}";
        }
    }
}
