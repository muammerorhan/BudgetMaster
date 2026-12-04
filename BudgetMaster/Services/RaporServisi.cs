using System.Text;
using BudgetMaster.Interfaces;
using BudgetMaster.Models;

namespace BudgetMaster.Services
{
    /// <summary>
    /// IRaporlanabilir arayüzünü uygulayan nesnelerden Text ve CSV raporu üreten servis.
    /// </summary>
    public class RaporServisi
    {
        public void TextRaporuKaydet(
            string dosyaYolu,
            Kullanici kullanici,
            DateTime baslangic,
            DateTime bitis,
            IEnumerable<Hesap> hesaplar,
            IEnumerable<FinansalIslem> islemler,
            IEnumerable<ButceHedefi> hedefler)
        {
            var sb = new StringBuilder();
            sb.AppendLine("========================================================================");
            sb.AppendLine("             BUDGETMASTER - KİŞİSEL FİNANS RAPORU                       ");
            sb.AppendLine("========================================================================");
            sb.AppendLine($"Kullanıcı       : {kullanici.AdSoyad} ({kullanici.Eposta})");
            sb.AppendLine($"Tarih Aralığı   : {baslangic:dd.MM.yyyy} - {bitis:dd.MM.yyyy}");
            sb.AppendLine($"Oluşturma Tarihi: {DateTime.Now:dd.MM.yyyy HH:mm}");
            sb.AppendLine();

            var islemListesi = islemler.ToList();
            decimal toplamGelir = islemListesi.OfType<GelirIslemi>().Sum(x => x.Tutar);
            decimal toplamGider = islemListesi.OfType<GiderIslemi>().Sum(x => x.Tutar);

            sb.AppendLine("--- ÖZET ---");
            sb.AppendLine($"Toplam Gelir    : {toplamGelir:N2} TL");
            sb.AppendLine($"Toplam Gider    : {toplamGider:N2} TL");
            sb.AppendLine($"Net Nakit Akışı : {toplamGelir - toplamGider:N2} TL");
            sb.AppendLine();

            sb.AppendLine("--- HESAPLAR ---");
            foreach (IRaporlanabilir hesap in hesaplar)
            {
                sb.AppendLine("  * " + hesap.RaporOlustur());
            }
            sb.AppendLine();

            sb.AppendLine("--- BÜTÇE HEDEFLERİ ---");
            foreach (IRaporlanabilir hedef in hedefler)
            {
                sb.AppendLine("  * " + hedef.RaporOlustur());
            }
            sb.AppendLine();

            sb.AppendLine("--- İŞLEM DÖKÜMÜ ---");
            if (islemListesi.Count == 0)
            {
                sb.AppendLine("  Seçilen tarih aralığında işlem bulunamadı.");
            }
            else
            {
                foreach (IRaporlanabilir islem in islemListesi.OrderByDescending(i => i.Tarih))
                {
                    sb.AppendLine("  " + islem.RaporOlustur());
                }
            }

            sb.AppendLine("========================================================================");
            File.WriteAllText(dosyaYolu, sb.ToString(), new UTF8Encoding(true));
        }

        public void CsvRaporuKaydet(string dosyaYolu, IEnumerable<FinansalIslem> islemler)
        {
            var sb = new StringBuilder();
            sb.AppendLine("IslemId;Tarih;Tur;Kategori;Tutar;Aciklama");

            foreach (IRaporlanabilir islem in islemler.OrderByDescending(i => i.Tarih))
            {
                sb.AppendLine(islem.CsvSatiriOlustur());
            }

            File.WriteAllText(dosyaYolu, sb.ToString(), new UTF8Encoding(true));
        }
    }
}
