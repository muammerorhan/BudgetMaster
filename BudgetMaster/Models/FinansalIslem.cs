using System.Text.Json.Serialization;
using BudgetMaster.Interfaces;

namespace BudgetMaster.Models
{
    /// <summary>
    /// Tüm gelir ve gider işlemlerinin türediği soyut (abstract) temel sınıf.
    /// Soyutlama, kapsülleme ve çok biçimlilik ilkelerini uygular.
    /// </summary>
    [JsonPolymorphic(TypeDiscriminatorPropertyName = "$tur")]
    [JsonDerivedType(typeof(GelirIslemi), typeDiscriminator: "Gelir")]
    [JsonDerivedType(typeof(GiderIslemi), typeDiscriminator: "Gider")]
    public abstract class FinansalIslem : IRaporlanabilir
    {
        private decimal _tutar;
        private string _kategori = "Diğer";
        private string _aciklama = string.Empty;

        public string Id { get; set; } = Guid.NewGuid().ToString("N")[..8].ToUpper();
        public string KullaniciId { get; set; } = string.Empty;
        public string HesapId { get; set; } = string.Empty;
        public DateTime Tarih { get; set; } = DateTime.Now;

        public decimal Tutar
        {
            get => _tutar;
            set
            {
                if (value <= 0)
                    throw new ArgumentException("İşlem tutarı 0'dan büyük olmalıdır.");
                _tutar = Math.Round(value, 2);
            }
        }

        public string Kategori
        {
            get => _kategori;
            set => _kategori = string.IsNullOrWhiteSpace(value) ? "Diğer" : value.Trim();
        }

        public string Aciklama
        {
            get => _aciklama;
            set => _aciklama = value?.Trim() ?? string.Empty;
        }

        [JsonIgnore]
        public abstract string IslemTuru { get; }

        /// <summary>
        /// Çok biçimli (polymorphic) bakiye etkisi: Gelir (+) , Gider (-) döner.
        /// </summary>
        public abstract decimal BakiyeEtkisiHesapla();

        public virtual string RaporOlustur()
        {
            return $"[{Tarih:dd.MM.yyyy}] {IslemTuru,-6} | {Kategori,-14} | {BakiyeEtkisiHesapla(),10:N2} TL | {Aciklama}";
        }

        public virtual string CsvSatiriOlustur()
        {
            string temizAciklama = Aciklama.Replace(";", ",").Replace("\n", " ");
            return $"{Id};{Tarih:yyyy-MM-dd};{IslemTuru};{Kategori};{BakiyeEtkisiHesapla():F2};{temizAciklama}";
        }
    }
}
