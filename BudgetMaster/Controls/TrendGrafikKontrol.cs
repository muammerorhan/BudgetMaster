using System.ComponentModel;
using System.Drawing.Drawing2D;
using BudgetMaster.Services;

namespace BudgetMaster.Controls
{
    /// <summary>
    /// Aylara göre Gelir ve Gider karşılaştırmasını gösteren özel GDI+ Sütun Grafik kontrolü.
    /// </summary>
    public class TrendGrafikKontrol : Control
    {
        private List<AylikOzet> _veriler = new();
        private string _baslik = "Aylık Gelir / Gider Trendi (Son 6 Ay)";

        public TrendGrafikKontrol()
        {
            DoubleBuffered = true;
            ResizeRedraw = true;
            BackColor = Color.White;
            Font = new Font("Segoe UI", 9f);
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Baslik
        {
            get => _baslik;
            set { _baslik = value; Invalidate(); }
        }

        public void VeriAyarla(List<AylikOzet> veriler)
        {
            _veriler = veriler ?? new List<AylikOzet>();
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            using var kenarKalemi = new Pen(Color.FromArgb(226, 232, 240), 1);
            g.DrawRectangle(kenarKalemi, 0, 0, Width - 1, Height - 1);

            using var baslikFont = new Font("Segoe UI", 11.5f, FontStyle.Bold);
            using var koyuFirca = new SolidBrush(Color.FromArgb(30, 41, 59));
            using var griFirca = new SolidBrush(Color.FromArgb(100, 116, 139));
            g.DrawString(_baslik, baslikFont, koyuFirca, 16, 12);

            Color gelirRenk = Color.FromArgb(16, 185, 129);
            Color giderRenk = Color.FromArgb(239, 68, 68);

            // Sağ üst lejant
            using (var gf = new SolidBrush(gelirRenk))
            using (var df = new SolidBrush(giderRenk))
            {
                g.FillRectangle(gf, Width - 175, 16, 12, 12);
                g.DrawString("Gelir", Font, koyuFirca, Width - 158, 13);
                g.FillRectangle(df, Width - 105, 16, 12, 12);
                g.DrawString("Gider", Font, koyuFirca, Width - 88, 13);
            }

            if (_veriler.Count == 0) return;

            int solBosluk = 68;
            int sagBosluk = 24;
            int ustBosluk = 54;
            int altBosluk = 42;

            int grafikGenislik = Math.Max(100, Width - solBosluk - sagBosluk);
            int grafikYukseklik = Math.Max(80, Height - ustBosluk - altBosluk);

            decimal maxDeger = _veriler.SelectMany(v => new[] { v.Gelir, v.Gider }).DefaultIfEmpty(1000m).Max();
            if (maxDeger <= 0) maxDeger = 1000m;
            maxDeger = Math.Ceiling(maxDeger / 5000m) * 5000m;
            if (maxDeger < 1000m) maxDeger = 1000m;

            // Yatay kılavuz çizgileri ve Y ekseni değerleri
            int bolumSayisi = 4;
            using var kilavuzKalem = new Pen(Color.FromArgb(241, 245, 249), 1);
            using var eksenKalem = new Pen(Color.FromArgb(203, 213, 225), 1);
            using var eksenFont = new Font("Segoe UI", 8f);
            var sagFormat = new StringFormat { Alignment = StringAlignment.Far, LineAlignment = StringAlignment.Center };

            for (int i = 0; i <= bolumSayisi; i++)
            {
                float y = ustBosluk + grafikYukseklik - (grafikYukseklik * i / (float)bolumSayisi);
                decimal deger = maxDeger * i / bolumSayisi;
                g.DrawLine(i == 0 ? eksenKalem : kilavuzKalem, solBosluk, y, solBosluk + grafikGenislik, y);
                g.DrawString($"{deger:N0} ₺", eksenFont, griFirca, new RectangleF(4, y - 10, solBosluk - 10, 20), sagFormat);
            }

            // Sütunları çiz
            float grupGenislik = grafikGenislik / (float)_veriler.Count;
            float sutunGenislik = Math.Min(26f, grupGenislik * 0.32f);
            var ortaFormat = new StringFormat { Alignment = StringAlignment.Center };

            using var gelirFirca = new SolidBrush(gelirRenk);
            using var giderFirca = new SolidBrush(giderRenk);

            for (int i = 0; i < _veriler.Count; i++)
            {
                var item = _veriler[i];
                float grupMerkezX = solBosluk + grupGenislik * i + grupGenislik / 2f;

                float gelirYukseklik = (float)(item.Gelir / maxDeger) * grafikYukseklik;
                float giderYukseklik = (float)(item.Gider / maxDeger) * grafikYukseklik;

                float gelirX = grupMerkezX - sutunGenislik - 2;
                float giderX = grupMerkezX + 2;

                if (gelirYukseklik > 0)
                {
                    g.FillRectangle(gelirFirca, gelirX, ustBosluk + grafikYukseklik - gelirYukseklik, sutunGenislik, gelirYukseklik);
                }

                if (giderYukseklik > 0)
                {
                    g.FillRectangle(giderFirca, giderX, ustBosluk + grafikYukseklik - giderYukseklik, sutunGenislik, giderYukseklik);
                }

                g.DrawString(item.AyEtiketi, eksenFont, koyuFirca, new RectangleF(grupMerkezX - 35, ustBosluk + grafikYukseklik + 8, 70, 20), ortaFormat);
            }
        }
    }
}
