using BudgetMaster.Interfaces;
using BudgetMaster.Models;

namespace BudgetMaster.Services
{
    public record AylikOzet(string AyEtiketi, decimal Gelir, decimal Gider);

    /// <summary>
    /// Uygulamanın tüm iş mantığını (kullanıcı, hesap, işlem, bütçe ve analiz) yöneten servis.
    /// </summary>
    public class FinansServisi
    {
        private readonly DosyaYonetici _dosyaYonetici;
        private readonly IBildirimGonderici _bildirimGonderici;
        private readonly UygulamaVerisi _veri;

        public static readonly string[] GelirKategorileri =
        [
            "Maaş", "Freelance", "Burs / Harçlık", "Yatırım Getirisi", "Kira Geliri", "Diğer"
        ];

        public static readonly string[] GiderKategorileri =
        [
            "Kira", "Market", "Yemek", "Fatura", "Ulaşım", "Eğlence", "Sağlık", "Giyim", "Eğitim", "Diğer"
        ];

        public FinansServisi(DosyaYonetici dosyaYonetici, IBildirimGonderici bildirimGonderici)
        {
            _dosyaYonetici = dosyaYonetici;
            _bildirimGonderici = bildirimGonderici;
            _veri = _dosyaYonetici.VerileriYukle();
        }

        public string VeriDosyaYolu => _dosyaYonetici.DosyaYolu;

        // --- KULLANICI İŞLEMLERİ ---

        public Kullanici? GirisYap(string eposta, string sifre)
        {
            string normEposta = eposta.Trim().ToLowerInvariant();
            var kullanici = _veri.Kullanicilar.FirstOrDefault(k => k.Eposta == normEposta);
            if (kullanici != null && kullanici.SifreDogrula(sifre))
                return kullanici;
            return null;
        }

        public Kullanici KayitOl(string adSoyad, string eposta, string sifre)
        {
            string normEposta = eposta.Trim().ToLowerInvariant();
            if (_veri.Kullanicilar.Any(k => k.Eposta == normEposta))
                throw new InvalidOperationException("Bu e-posta adresi ile kayıtlı bir kullanıcı zaten var.");

            var yeniKullanici = new Kullanici
            {
                AdSoyad = adSoyad,
                Eposta = normEposta
            };
            yeniKullanici.SifreAyarla(sifre);
            _veri.Kullanicilar.Add(yeniKullanici);

            // Yeni kullanıcı için başlangıç vadesiz hesabı oluştur
            _veri.Hesaplar.Add(new VadesizHesap
            {
                KullaniciId = yeniKullanici.Id,
                HesapAdi = "Ana Vadesiz Hesap",
                BankaAdi = "Nakit / Banka",
                Bakiye = 0m
            });

            Kaydet();
            return yeniKullanici;
        }

        // --- HESAP İŞLEMLERİ ---

        public List<Hesap> HesaplariGetir(string kullaniciId) =>
            _veri.Hesaplar.Where(h => h.KullaniciId == kullaniciId).ToList();

        public Hesap? HesapBul(string hesapId) =>
            _veri.Hesaplar.FirstOrDefault(h => h.Id == hesapId);

        public void HesapEkle(Hesap hesap)
        {
            _veri.Hesaplar.Add(hesap);
            Kaydet();
        }

        public void HesapSil(string hesapId)
        {
            if (_veri.Islemler.Any(i => i.HesapId == hesapId))
                throw new InvalidOperationException("Bu hesaba bağlı işlemler bulunduğu için silinemez. Önce ilgili işlemleri silin.");

            var hesap = HesapBul(hesapId);
            if (hesap != null)
            {
                _veri.Hesaplar.Remove(hesap);
                Kaydet();
            }
        }

        // --- FİNANSAL İŞLEM (CRUD) ---

        public List<FinansalIslem> IslemleriGetir(string kullaniciId) =>
            _veri.Islemler
                .Where(i => i.KullaniciId == kullaniciId)
                .OrderByDescending(i => i.Tarih)
                .ToList();

        public void IslemEkle(FinansalIslem islem)
        {
            var hesap = HesapBul(islem.HesapId)
                ?? throw new InvalidOperationException("Seçilen hesap bulunamadı.");

            if (islem is GiderIslemi)
            {
                if (!hesap.LimitKontrol(islem.Tutar, out string mesaj))
                    throw new InvalidOperationException(mesaj);
            }

            hesap.BakiyeGuncelle(islem.BakiyeEtkisiHesapla());
            _veri.Islemler.Add(islem);
            Kaydet();

            if (islem is GiderIslemi gider)
            {
                ButceKontrolEtVeBildir(gider.KullaniciId, gider.Kategori, gider.Tarih.Month, gider.Tarih.Year);
            }
        }

        public void IslemGuncelle(string eskiIslemId, FinansalIslem yeniIslem)
        {
            var eski = _veri.Islemler.FirstOrDefault(i => i.Id == eskiIslemId)
                ?? throw new InvalidOperationException("Güncellenecek işlem bulunamadı.");

            // Eski işlemin bakiye etkisini geri al
            var eskiHesap = HesapBul(eski.HesapId);
            eskiHesap?.BakiyeGuncelle(-eski.BakiyeEtkisiHesapla());

            // Yeni hesap limit kontrolü
            var yeniHesap = HesapBul(yeniIslem.HesapId)
                ?? throw new InvalidOperationException("Seçilen hesap bulunamadı.");

            if (yeniIslem is GiderIslemi && !yeniHesap.LimitKontrol(yeniIslem.Tutar, out string mesaj))
            {
                // Hata olursa eski bakiyeyi geri yükle
                eskiHesap?.BakiyeGuncelle(eski.BakiyeEtkisiHesapla());
                throw new InvalidOperationException(mesaj);
            }

            yeniIslem.Id = eski.Id;
            yeniHesap.BakiyeGuncelle(yeniIslem.BakiyeEtkisiHesapla());

            int index = _veri.Islemler.IndexOf(eski);
            _veri.Islemler[index] = yeniIslem;
            Kaydet();

            if (yeniIslem is GiderIslemi gider)
            {
                ButceKontrolEtVeBildir(gider.KullaniciId, gider.Kategori, gider.Tarih.Month, gider.Tarih.Year);
            }
        }

        public void IslemSil(string islemId)
        {
            var islem = _veri.Islemler.FirstOrDefault(i => i.Id == islemId);
            if (islem == null) return;

            var hesap = HesapBul(islem.HesapId);
            hesap?.BakiyeGuncelle(-islem.BakiyeEtkisiHesapla());

            _veri.Islemler.Remove(islem);
            Kaydet();
        }

        // --- BÜTÇE HEDEFLERİ ---

        public List<ButceHedefi> ButceHedefleriGetir(string kullaniciId, int ay, int yil) =>
            _veri.ButceHedefleri
                .Where(b => b.KullaniciId == kullaniciId && b.Ay == ay && b.Yil == yil)
                .OrderBy(b => b.Kategori)
                .ToList();

        public void ButceHedefiKaydet(ButceHedefi hedef)
        {
            var mevcut = _veri.ButceHedefleri.FirstOrDefault(b =>
                b.KullaniciId == hedef.KullaniciId &&
                b.Kategori.Equals(hedef.Kategori, StringComparison.OrdinalIgnoreCase) &&
                b.Ay == hedef.Ay &&
                b.Yil == hedef.Yil);

            if (mevcut != null)
            {
                mevcut.AylikLimit = hedef.AylikLimit;
            }
            else
            {
                _veri.ButceHedefleri.Add(hedef);
            }

            Kaydet();
        }

        public void ButceHedefiSil(string hedefId)
        {
            var hedef = _veri.ButceHedefleri.FirstOrDefault(b => b.Id == hedefId);
            if (hedef != null)
            {
                _veri.ButceHedefleri.Remove(hedef);
                Kaydet();
            }
        }

        public decimal KategoriAylikHarcamaGetir(string kullaniciId, string kategori, int ay, int yil) =>
            _veri.Islemler
                .OfType<GiderIslemi>()
                .Where(g => g.KullaniciId == kullaniciId &&
                            g.Kategori.Equals(kategori, StringComparison.OrdinalIgnoreCase) &&
                            g.Tarih.Month == ay &&
                            g.Tarih.Year == yil)
                .Sum(g => g.Tutar);

        private void ButceKontrolEtVeBildir(string kullaniciId, string kategori, int ay, int yil)
        {
            var hedef = _veri.ButceHedefleri.FirstOrDefault(b =>
                b.KullaniciId == kullaniciId &&
                b.Kategori.Equals(kategori, StringComparison.OrdinalIgnoreCase) &&
                b.Ay == ay &&
                b.Yil == yil);

            if (hedef == null) return;

            decimal harcanan = KategoriAylikHarcamaGetir(kullaniciId, kategori, ay, yil);
            double yuzde = hedef.KullanimYuzdesiHesapla(harcanan);
            ButceDurumu durum = hedef.DurumBelirle(harcanan);

            if (durum == ButceDurumu.Asildi)
            {
                _bildirimGonderici.BildirimGonder(
                    "Bütçe Limiti Aşıldı!",
                    $"'{kategori}' kategorisi için belirlediğiniz {hedef.AylikLimit:N2} ₺ limit aşıldı!\nToplam Harcama: {harcanan:N2} ₺ (%{yuzde:F1})",
                    BildirimSeviyesi.Kritik);
            }
            else if (durum == ButceDurumu.Uyari)
            {
                _bildirimGonderici.BildirimGonder(
                    "Bütçe Uyarısı (%80+)",
                    $"'{kategori}' kategorisinde aylık limitinizin %{yuzde:F1}'ine ulaştınız.\nHarcanan: {harcanan:N2} ₺ / Limit: {hedef.AylikLimit:N2} ₺",
                    BildirimSeviyesi.Uyari);
            }
        }

        // --- ANALİZ & İSTATİSTİK ---

        public decimal ToplamNetVarlik(string kullaniciId) =>
            _veri.Hesaplar.Where(h => h.KullaniciId == kullaniciId).Sum(h => h.Bakiye);

        public decimal AylikToplamGelir(string kullaniciId, int ay, int yil) =>
            _veri.Islemler
                .OfType<GelirIslemi>()
                .Where(g => g.KullaniciId == kullaniciId && g.Tarih.Month == ay && g.Tarih.Year == yil)
                .Sum(g => g.Tutar);

        public decimal AylikToplamGider(string kullaniciId, int ay, int yil) =>
            _veri.Islemler
                .OfType<GiderIslemi>()
                .Where(g => g.KullaniciId == kullaniciId && g.Tarih.Month == ay && g.Tarih.Year == yil)
                .Sum(g => g.Tutar);

        public Dictionary<string, decimal> KategoriGiderDagilimi(string kullaniciId, int? ay = null, int? yil = null)
        {
            var sorgu = _veri.Islemler
                .OfType<GiderIslemi>()
                .Where(g => g.KullaniciId == kullaniciId);

            if (ay.HasValue && yil.HasValue)
                sorgu = sorgu.Where(g => g.Tarih.Month == ay.Value && g.Tarih.Year == yil.Value);

            return sorgu
                .GroupBy(g => g.Kategori)
                .ToDictionary(g => g.Key, g => g.Sum(x => x.Tutar))
                .OrderByDescending(kv => kv.Value)
                .ToDictionary(kv => kv.Key, kv => kv.Value);
        }

        public List<AylikOzet> AylikTrendGetir(string kullaniciId, int sonKacAy = 6)
        {
            var liste = new List<AylikOzet>();
            DateTime referans = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);

            for (int i = sonKacAy - 1; i >= 0; i--)
            {
                DateTime ayTarihi = referans.AddMonths(-i);
                decimal gelir = AylikToplamGelir(kullaniciId, ayTarihi.Month, ayTarihi.Year);
                decimal gider = AylikToplamGider(kullaniciId, ayTarihi.Month, ayTarihi.Year);
                liste.Add(new AylikOzet(ayTarihi.ToString("MMM yy"), gelir, gider));
            }

            return liste;
        }

        private void Kaydet() => _dosyaYonetici.VerileriKaydet(_veri);
    }
}
