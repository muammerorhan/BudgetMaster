using System.Security.Cryptography;
using System.Text;

namespace BudgetMaster.Models
{
    /// <summary>
    /// Uygulama kullanıcı bilgilerini kapsülleyen model sınıfı.
    /// </summary>
    public class Kullanici
    {
        private string _adSoyad = string.Empty;
        private string _eposta = string.Empty;

        public string Id { get; set; } = Guid.NewGuid().ToString("N")[..8].ToUpper();
        public DateTime KayitTarihi { get; set; } = DateTime.Now;

        public string AdSoyad
        {
            get => _adSoyad;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Ad Soyad boş olamaz.");
                _adSoyad = value.Trim();
            }
        }

        public string Eposta
        {
            get => _eposta;
            set
            {
                if (string.IsNullOrWhiteSpace(value) || !value.Contains('@'))
                    throw new ArgumentException("Geçerli bir e-posta adresi giriniz.");
                _eposta = value.Trim().ToLowerInvariant();
            }
        }

        public string SifreHash { get; set; } = string.Empty;

        public void SifreAyarla(string duzSifre)
        {
            if (string.IsNullOrWhiteSpace(duzSifre) || duzSifre.Length < 4)
                throw new ArgumentException("Şifre en az 4 karakter olmalıdır.");
            SifreHash = HashOlustur(duzSifre);
        }

        public bool SifreDogrula(string duzSifre)
        {
            return SifreHash == HashOlustur(duzSifre);
        }

        private static string HashOlustur(string girdi)
        {
            byte[] bytes = SHA256.HashData(Encoding.UTF8.GetBytes(girdi));
            return Convert.ToHexString(bytes);
        }
    }
}
