using System.Text.Encodings.Web;
using System.Text.Json;
using BudgetMaster.Models;

namespace BudgetMaster.Services
{
    /// <summary>
    /// Uygulama verilerini JSON formatında metin dosyasına kaydeden ve okuyan veri yönetim sınıfı.
    /// </summary>
    public class DosyaYonetici
    {
        private readonly string _dosyaYolu;
        private readonly JsonSerializerOptions _jsonAyarlari;

        public DosyaYonetici(string? ozelDosyaYolu = null)
        {
            string veriKlasoru = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Veriler");
            Directory.CreateDirectory(veriKlasoru);
            _dosyaYolu = ozelDosyaYolu ?? Path.Combine(veriKlasoru, "budgetmaster_veriler.json");

            _jsonAyarlari = new JsonSerializerOptions
            {
                WriteIndented = true,
                Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            };
        }

        public string DosyaYolu => _dosyaYolu;

        public UygulamaVerisi VerileriYukle()
        {
            if (!File.Exists(_dosyaYolu))
            {
                var ornekVeri = OrnekVeriOlustur();
                VerileriKaydet(ornekVeri);
                return ornekVeri;
            }

            try
            {
                string json = File.ReadAllText(_dosyaYolu);
                var veri = JsonSerializer.Deserialize<UygulamaVerisi>(json, _jsonAyarlari);
                return veri ?? new UygulamaVerisi();
            }
            catch
            {
                var ornekVeri = OrnekVeriOlustur();
                VerileriKaydet(ornekVeri);
                return ornekVeri;
            }
        }

        public void VerileriKaydet(UygulamaVerisi veri)
        {
            string json = JsonSerializer.Serialize(veri, _jsonAyarlari);
            File.WriteAllText(_dosyaYolu, json);
        }

        /// <summary>
        /// İlk çalıştırmada sunum ve test için hazır demo kullanıcı ve son 5 aylık finansal veriler oluşturur.
        /// </summary>
        private static UygulamaVerisi OrnekVeriOlustur()
        {
            var veri = new UygulamaVerisi();

            var demoKullanici = new Kullanici
            {
                Id = "DEMO0001",
                AdSoyad = "Demo Kullanıcı",
                Eposta = "demo@budgetmaster.com",
                KayitTarihi = DateTime.Now.AddMonths(-5)
            };
            demoKullanici.SifreAyarla("1234");
            veri.Kullanicilar.Add(demoKullanici);

            var vadesiz = new VadesizHesap
            {
                Id = "HSP00001",
                KullaniciId = demoKullanici.Id,
                HesapAdi = "Maaş Hesabı",
                BankaAdi = "Ziraat Bankası",
                Bakiye = 34500m
            };
            var krediKarti = new KrediKartiHesabi
            {
                Id = "HSP00002",
                KullaniciId = demoKullanici.Id,
                HesapAdi = "Bonus Kredi Kartı",
                KrediLimiti = 45000m,
                HesapKesimGunu = 15,
                Bakiye = -6850m
            };
            var birikim = new BirikimHesabi
            {
                Id = "HSP00003",
                KullaniciId = demoKullanici.Id,
                HesapAdi = "Acil Durum Birikimi",
                Bakiye = 52000m,
                YillikFaizOrani = 42m,
                HedefTutar = 100000m
            };
            veri.Hesaplar.AddRange([vadesiz, krediKarti, birikim]);

            DateTime bugun = DateTime.Today;

            // Son 5 ay için gelir & gider örnekleri
            for (int i = 4; i >= 1; i--)
            {
                DateTime ay = bugun.AddMonths(-i);
                int yil = ay.Year;
                int ayNo = ay.Month;

                veri.Islemler.Add(new GelirIslemi
                {
                    KullaniciId = demoKullanici.Id,
                    HesapId = vadesiz.Id,
                    Tarih = new DateTime(yil, ayNo, 1),
                    Kategori = "Maaş",
                    Tutar = 48000m + (4 - i) * 1000m,
                    Aciklama = $"{ay:MMMM} ayı maaş ödemesi",
                    GelirKaynagi = "Şirket Maaş",
                    DuzenliMi = true
                });

                veri.Islemler.Add(new GiderIslemi
                {
                    KullaniciId = demoKullanici.Id,
                    HesapId = vadesiz.Id,
                    Tarih = new DateTime(yil, ayNo, 3),
                    Kategori = "Kira",
                    Tutar = 16000m,
                    Aciklama = "Aylık ev kirası",
                    ZorunluMu = true
                });

                veri.Islemler.Add(new GiderIslemi
                {
                    KullaniciId = demoKullanici.Id,
                    HesapId = krediKarti.Id,
                    Tarih = new DateTime(yil, ayNo, 10),
                    Kategori = "Market",
                    Tutar = 6800m + i * 350m,
                    Aciklama = "Aylık mutfak ve market alışverişi",
                    ZorunluMu = true
                });

                veri.Islemler.Add(new GiderIslemi
                {
                    KullaniciId = demoKullanici.Id,
                    HesapId = vadesiz.Id,
                    Tarih = new DateTime(yil, ayNo, 14),
                    Kategori = "Fatura",
                    Tutar = 2600m + i * 150m,
                    Aciklama = "Elektrik, su, doğalgaz ve internet",
                    ZorunluMu = true
                });

                veri.Islemler.Add(new GiderIslemi
                {
                    KullaniciId = demoKullanici.Id,
                    HesapId = krediKarti.Id,
                    Tarih = new DateTime(yil, ayNo, 20),
                    Kategori = "Eğlence",
                    Tutar = 2900m + (i % 2) * 800m,
                    Aciklama = "Sinema, kafe ve sosyal etkinlikler",
                    ZorunluMu = false
                });
            }

            // Mevcut ayın işlemleri
            int buYil = bugun.Year;
            int buAy = bugun.Month;
            int maxGun = Math.Min(bugun.Day, 28);

            veri.Islemler.AddRange([
                new GelirIslemi
                {
                    KullaniciId = demoKullanici.Id,
                    HesapId = vadesiz.Id,
                    Tarih = new DateTime(buYil, buAy, 1),
                    Kategori = "Maaş",
                    Tutar = 52000m,
                    Aciklama = "Bu ayın maaş ödemesi",
                    GelirKaynagi = "Şirket Maaş",
                    DuzenliMi = true
                },
                new GelirIslemi
                {
                    KullaniciId = demoKullanici.Id,
                    HesapId = vadesiz.Id,
                    Tarih = new DateTime(buYil, buAy, Math.Min(8, maxGun)),
                    Kategori = "Freelance",
                    Tutar = 7500m,
                    Aciklama = "Web arayüz danışmanlık geliri",
                    GelirKaynagi = "Serbest Çalışma",
                    DuzenliMi = false
                },
                new GiderIslemi
                {
                    KullaniciId = demoKullanici.Id,
                    HesapId = vadesiz.Id,
                    Tarih = new DateTime(buYil, buAy, Math.Min(2, maxGun)),
                    Kategori = "Kira",
                    Tutar = 16000m,
                    Aciklama = "Aylık ev kirası",
                    ZorunluMu = true
                },
                new GiderIslemi
                {
                    KullaniciId = demoKullanici.Id,
                    HesapId = krediKarti.Id,
                    Tarih = new DateTime(buYil, buAy, Math.Min(6, maxGun)),
                    Kategori = "Market",
                    Tutar = 6950m,
                    Aciklama = "Haftalık süpermarket alışverişleri",
                    ZorunluMu = true
                },
                new GiderIslemi
                {
                    KullaniciId = demoKullanici.Id,
                    HesapId = vadesiz.Id,
                    Tarih = new DateTime(buYil, buAy, Math.Min(11, maxGun)),
                    Kategori = "Fatura",
                    Tutar = 3100m,
                    Aciklama = "Elektrik, internet, telefon faturaları",
                    ZorunluMu = true
                },
                new GiderIslemi
                {
                    KullaniciId = demoKullanici.Id,
                    HesapId = krediKarti.Id,
                    Tarih = new DateTime(buYil, buAy, Math.Min(15, maxGun)),
                    Kategori = "Yemek",
                    Tutar = 4600m,
                    Aciklama = "Dışarıda öğle/akşam yemekleri",
                    ZorunluMu = false
                },
                new GiderIslemi
                {
                    KullaniciId = demoKullanici.Id,
                    HesapId = krediKarti.Id,
                    Tarih = new DateTime(buYil, buAy, Math.Min(18, maxGun)),
                    Kategori = "Ulaşım",
                    Tutar = 2200m,
                    Aciklama = "Akaryakıt ve toplu taşıma",
                    ZorunluMu = true
                },
                new GiderIslemi
                {
                    KullaniciId = demoKullanici.Id,
                    HesapId = krediKarti.Id,
                    Tarih = new DateTime(buYil, buAy, Math.Min(21, maxGun)),
                    Kategori = "Eğlence",
                    Tutar = 4200m,
                    Aciklama = "Konser bileti ve hafta sonu etkinliği",
                    ZorunluMu = false
                }
            ]);

            // Mevcut ayın bütçe hedefleri (Normal, %80+ Uyarı ve %100+ Aşım örneği içerecek şekilde)
            veri.ButceHedefleri.AddRange([
                new ButceHedefi { KullaniciId = demoKullanici.Id, Kategori = "Market", AylikLimit = 8000m, Ay = buAy, Yil = buYil },
                new ButceHedefi { KullaniciId = demoKullanici.Id, Kategori = "Yemek", AylikLimit = 5000m, Ay = buAy, Yil = buYil },
                new ButceHedefi { KullaniciId = demoKullanici.Id, Kategori = "Eğlence", AylikLimit = 3500m, Ay = buAy, Yil = buYil },
                new ButceHedefi { KullaniciId = demoKullanici.Id, Kategori = "Fatura", AylikLimit = 4500m, Ay = buAy, Yil = buYil },
                new ButceHedefi { KullaniciId = demoKullanici.Id, Kategori = "Ulaşım", AylikLimit = 3500m, Ay = buAy, Yil = buYil }
            ]);

            return veri;
        }
    }
}
