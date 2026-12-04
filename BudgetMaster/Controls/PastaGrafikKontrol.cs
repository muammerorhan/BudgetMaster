using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace BudgetMaster.Controls
{
    /// <summary>
    /// Harcamaların kategorik dağılımını gösteren özel GDI+ Pasta (Donut) Grafik kontrolü.
    /// </summary>
    public class PastaGrafikKontrol : Control
    {
        private Dictionary<string, decimal> _veriler = new();
        private string _baslik = "Kategori Bazlı Harcama Dağılımı";

        private static readonly Color[] RenkPaleti =
        [
            Color.FromArgb(59, 130, 246),   // Mavi
            Color.FromArgb(239, 68, 68),    // Kırmızı
            Color.FromArgb(16, 185, 129),   // Yeşil
            Color.FromArgb(245, 158, 11),   // Turuncu
            Color.FromArgb(139, 92, 246),   // Mor
            Color.FromArgb(236, 72, 153),   // Pembe
            Color.FromArgb(20, 184, 166),   // Turkuaz
            Color.FromArgb(99, 102, 241),   // İndigo
            Color.FromArgb(107, 114, 128)   // Gri
        ];

        public PastaGrafikKontrol()
        {
            DoubleBuffered = true;
            ResizeRedraw = true;
            BackColor = Color.White;
            Font = new Font("Segoe UI", 9.5f);
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Baslik
        {
            get => _baslik;
            set { _baslik = value; Invalidate(); }
        }

        public void VeriAyarla(Dictionary<string, decimal> veriler)
        {
            _veriler = veriler ?? new Dictionary<string, decimal>();
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            // Kenarlık ve başlık
            using var kenarKalemi = new Pen(Color.FromArgb(226, 232, 240), 1);
            g.DrawRectangle(kenarKalemi, 0, 0, Width - 1, Height - 1);

            using var baslikFont = new Font("Segoe UI", 11.5f, FontStyle.Bold);
            using var baslikFirca = new SolidBrush(Color.FromArgb(30, 41, 59));
            g.DrawString(_baslik, baslikFont, baslikFirca, 16, 12);

            decimal toplam = _veriler.Values.Sum();
            if (_veriler.Count == 0 || toplam <= 0)
            {
                using var bosFirca = new SolidBrush(Color.FromArgb(148, 163, 184));
                var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                g.DrawString("Gösterilecek harcama verisi bulunamadı.", Font, bosFirca, new RectangleF(0, 40, Width, Height - 40), sf);
                return;
            }

            int icerikUst = 48;
            int kullanilabilirYukseklik = Math.Max(120, Height - icerikUst - 20);
            int lejantGenislik = Math.Min(230, Width / 2);
            int cap = Math.Min(kullanilabilirYukseklik, Math.Max(120, Width - lejantGenislik - 45));

            int pastaX = 24;
            int pastaY = icerikUst + (kullanilabilirYukseklik - cap) / 2;
            var pastaAlani = new RectangleF(pastaX, pastaY, cap, cap);

            float baslangicAcisi = -90f;
            int indeks = 0;

            foreach (var kv in _veriler)
            {
                float aci = (float)(kv.Value / toplam) * 360f;
                Color renk = RenkPaleti[indeks % RenkPaleti.Length];

                using var firca = new SolidBrush(renk);
                g.FillPie(firca, pastaAlani, baslangicAcisi, aci);

                using var ayirici = new Pen(Color.White, 2f);
                g.DrawPie(ayirici, pastaAlani, baslangicAcisi, aci);

                baslangicAcisi += aci;
                indeks++;
            }

            // Donut iç dairesi
            float icCap = cap * 0.56f;
            float icX = pastaX + (cap - icCap) / 2f;
            float icY = pastaY + (cap - icCap) / 2f;
            using (var beyazFirca = new SolidBrush(Color.White))
            {
                g.FillEllipse(beyazFirca, icX, icY, icCap, icCap);
            }

            // Ortadaki toplam etiketi
            var ortaFormat = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
            using var kucukFont = new Font("Segoe UI", 8.5f);
            using var tutarFont = new Font("Segoe UI", 10.5f, FontStyle.Bold);
            using var griFirca = new SolidBrush(Color.FromArgb(100, 116, 139));
            g.DrawString("Toplam Gider", kucukFont, griFirca, new RectangleF(icX, icY + icCap * 0.25f, icCap, 20), ortaFormat);
            g.DrawString($"{toplam:N0} ₺", tutarFont, baslikFirca, new RectangleF(icX, icY + icCap * 0.45f, icCap, 24), ortaFormat);

            // Sağ tarafta lejant
            int lejantX = pastaX + cap + 24;
            int lejantY = icerikUst + 8;
            int satirYukseklik = 26;
            indeks = 0;

            using var lejantFont = new Font("Segoe UI", 9f);
            using var kalinFont = new Font("Segoe UI", 9f, FontStyle.Bold);

            foreach (var kv in _veriler)
            {
                if (lejantY + satirYukseklik > Height - 10) break;

                Color renk = RenkPaleti[indeks % RenkPaleti.Length];
                double yuzde = (double)(kv.Value / toplam) * 100.0;

                using var kutuFirca = new SolidBrush(renk);
                g.FillRectangle(kutuFirca, lejantX, lejantY + 4, 12, 12);

                g.DrawString(kv.Key, kalinFont, baslikFirca, lejantX + 18, lejantY + 1);
                string detay = $"{kv.Value:N0} ₺ (%{yuzde:F1})";
                g.DrawString(detay, lejantFont, griFirca, lejantX + 95, lejantY + 1);

                lejantY += satirYukseklik;
                indeks++;
            }
        }
    }
}
