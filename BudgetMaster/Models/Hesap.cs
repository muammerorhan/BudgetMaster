using System.Text.Json.Serialization;
using BudgetMaster.Interfaces;

namespace BudgetMaster.Models
{
    /// <summary>
    /// Tüm finansal hesap türlerinin (Vadesiz, Kredi Kartı, Birikim) temel soyut sınıfı.
    /// </summary>
    [JsonPolymorphic(TypeDiscriminatorPropertyName = "$hesapTuru")]
    [JsonDerivedType(typeof(VadesizHesap), typeDiscriminator: "Vadesiz")]
    [JsonDerivedType(typeof(KrediKartiHesabi), typeDiscriminator: "KrediKarti")]
    [JsonDerivedType(typeof(BirikimHesabi), typeDiscriminator: "Birikim")]
    public abstract class Hesap : IRaporlanabilir
    {
        private string _hesapAdi = "Hesap";
        private decimal _bakiye;

        public string Id { get; set; } = Guid.NewGuid().ToString("N")[..8].ToUpper();
        public string KullaniciId { get; set; } = string.Empty;
        public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;

        public string HesapAdi
        {
            get => _hesapAdi;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Hesap adı boş olamaz.");
                _hesapAdi = value.Trim();
            }
        }

        public decimal Bakiye
        {
            get => _bakiye;
            set => _bakiye = Math.Round(value, 2);
        }

        [JsonIgnore]
        public abstract string HesapTuru { get; }

        /// <summary>
        /// Çok biçimli bakiye güncelleme metodu.
        /// </summary>
        public virtual void BakiyeGuncelle(decimal miktar)
        {
            Bakiye += miktar;
        }

        /// <summary>
        /// Çok biçimli harcama limit kontrol metodu.
        /// </summary>
        public virtual bool LimitKontrol(decimal harcamaTutari, out string mesaj)
        {
            if (harcamaTutari <= 0)
            {
                mesaj = "Harcama tutarı pozitif olmalıdır.";
                return false;
            }
            mesaj = "İşlem onaylandı.";
            return true;
        }

        public virtual string RaporOlustur()
        {
            return $"{HesapAdi} ({HesapTuru}) | Güncel Bakiye: {Bakiye:N2} TL";
        }

        public virtual string CsvSatiriOlustur()
        {
            return $"{Id};{HesapAdi};{HesapTuru};{Bakiye:F2}";
        }

        public override string ToString() => $"{HesapAdi} ({HesapTuru} - {Bakiye:N2} ₺)";
    }
}
