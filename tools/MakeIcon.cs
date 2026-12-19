// Generates src\app.ico (multi-size, PNG-compressed entries) for MetricThread.exe.
// Build & run: see build.bat (only needed when the icon design changes).
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;

static class MakeIcon
{
    static void Main(string[] args)
    {
        string outPath = args.Length > 0 ? args[0] : "app.ico";
        int[] sizes = { 16, 20, 24, 32, 40, 48, 64, 128, 256 };
        List<byte[]> pngs = new List<byte[]>();
        foreach (int n in sizes) pngs.Add(n >= 256 ? Render(n) : ToDib(Render(n)));

        using (BinaryWriter w = new BinaryWriter(File.Create(outPath)))
        {
            w.Write((short)0); w.Write((short)1); w.Write((short)sizes.Length);
            int offset = 6 + 16 * sizes.Length;
            for (int i = 0; i < sizes.Length; i++)
            {
                w.Write((byte)(sizes[i] >= 256 ? 0 : sizes[i]));
                w.Write((byte)(sizes[i] >= 256 ? 0 : sizes[i]));
                w.Write((byte)0); w.Write((byte)0);
                w.Write((short)1); w.Write((short)32);
                w.Write(pngs[i].Length); w.Write(offset);
                offset += pngs[i].Length;
            }
            foreach (byte[] p in pngs) w.Write(p);
        }
        if (args.Length > 1) using (MemoryStream ms = new MemoryStream(Render(256))) File.WriteAllBytes(args[1], ms.ToArray());
    }

    static byte[] Render(int n)
    {
        using (Bitmap bmp = new Bitmap(n, n, PixelFormat.Format32bppArgb))
        using (Graphics g = Graphics.FromImage(bmp))
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            g.Clear(Color.Transparent);
            float u = n / 256f;

            // background: rounded square, deep blue gradient
            float m = n <= 24 ? 0 : 8 * u, rad = (n <= 24 ? 40 : 52) * u;
            RectangleF bg = new RectangleF(m, m, n - 2 * m, n - 2 * m);
            using (GraphicsPath p = Rounded(bg, rad))
            using (LinearGradientBrush b = new LinearGradientBrush(bg, Color.FromArgb(46, 98, 160), Color.FromArgb(18, 40, 74), 90f))
            {
                g.FillPath(b, p);
                if (n >= 48) using (Pen edge = new Pen(Color.FromArgb(70, 255, 255, 255), 2 * u)) g.DrawPath(edge, p);
            }

            // thread profile: ISO-like teeth (flat crest, flat root) - steel colored, filling the bottom
            float x0 = m, x1 = n - m;
            int teeth = n <= 24 ? 2 : 3;
            float pitch = (x1 - x0) / (teeth + 0.0f);
            float yCrest = (n >= 48 ? 122 : 70) * u, yRoot = yCrest + 0.6495f * pitch;   // true 60° flanks
            float hFlat = pitch / 8, rFlat = pitch / 4;
            List<PointF> pts = new List<PointF>();
            // start at a root on the left
            for (int t = 0; t <= teeth; t++)
            {
                float c = x0 + t * pitch;           // root center
                pts.Add(new PointF(c - rFlat / 2, yRoot));
                pts.Add(new PointF(c + rFlat / 2, yRoot));
                float a = c + pitch / 2;            // crest center
                if (t < teeth)
                {
                    pts.Add(new PointF(a - hFlat / 2 - (n <= 24 ? 0 : 0), yCrest));
                    pts.Add(new PointF(a + hFlat / 2, yCrest));
                }
            }
            pts.Add(new PointF(x1 + pitch, n + 10));
            pts.Add(new PointF(x0 - pitch, n + 10));

            using (GraphicsPath clip = Rounded(bg, rad))
            {
                g.SetClip(clip);
                using (LinearGradientBrush steel = new LinearGradientBrush(new RectangleF(0, yCrest, n, n - yCrest),
                    Color.FromArgb(245, 248, 252), Color.FromArgb(160, 176, 196), 90f))
                    g.FillPolygon(steel, pts.ToArray());
                if (n >= 32)
                    using (Pen outline = new Pen(Color.FromArgb(10, 25, 50), Math.Max(1.5f, 5 * u)))
                    {
                        outline.LineJoin = LineJoin.Round;
                        g.DrawLines(outline, pts.GetRange(0, pts.Count - 2).ToArray());
                    }
                g.ResetClip();
            }

            // pitch-diameter line (orange dash-dot) and 60° accent at larger sizes
            if (n >= 32)
            {
                float yPd = (yCrest + yRoot) / 2;
                using (Pen pd = new Pen(Color.FromArgb(255, 160, 40), Math.Max(1f, 6 * u)))
                {
                    if (n >= 64) pd.DashPattern = new float[] { 5, 1.5f, 1, 1.5f };
                    g.DrawLine(pd, m + 4 * u, yPd, n - m - 4 * u, yPd);
                }
            }

            // "M" letter at the top for larger sizes
            if (n >= 48)
            {
                using (Font f = new Font("Segoe UI", 88 * u, FontStyle.Bold, GraphicsUnit.Pixel))
                using (StringFormat sf = new StringFormat())
                {
                    sf.Alignment = StringAlignment.Center; sf.LineAlignment = StringAlignment.Center;
                    g.DrawString("M", f, Brushes.White, new RectangleF(0, 10 * u, n, 108 * u), sf);
                }
            }
            // bottom strip "axis" accent
            if (n >= 48)
                using (Pen ax = new Pen(Color.FromArgb(18, 40, 74), Math.Max(1f, 4 * u)))
                {
                    ax.DashPattern = new float[] { 6, 2, 1, 2 };
                    g.DrawLine(ax, m + 16 * u, 218 * u, n - m - 16 * u, 218 * u);
                }

            using (MemoryStream ms = new MemoryStream())
            {
                bmp.Save(ms, ImageFormat.Png);
                return ms.ToArray();
            }
        }
    }

    // Classic ICO entry: BITMAPINFOHEADER + bottom-up 32bpp BGRA + 1bpp AND mask (all zero).
    static byte[] ToDib(byte[] png)
    {
        using (Bitmap b = new Bitmap(new MemoryStream(png)))
        using (MemoryStream ms = new MemoryStream())
        using (BinaryWriter w = new BinaryWriter(ms))
        {
            int n = b.Width;
            int maskStride = ((n + 31) / 32) * 4;
            w.Write(40); w.Write(n); w.Write(n * 2); w.Write((short)1); w.Write((short)32);
            w.Write(0); w.Write(n * n * 4 + maskStride * n); w.Write(0); w.Write(0); w.Write(0); w.Write(0);
            for (int y = n - 1; y >= 0; y--)
                for (int x = 0; x < n; x++)
                {
                    Color c = b.GetPixel(x, y);
                    w.Write(c.B); w.Write(c.G); w.Write(c.R); w.Write(c.A);
                }
            w.Write(new byte[maskStride * n]);
            return ms.ToArray();
        }
    }

    static GraphicsPath Rounded(RectangleF r, float rad)
    {
        GraphicsPath p = new GraphicsPath();
        float d = rad * 2;
        p.AddArc(r.X, r.Y, d, d, 180, 90);
        p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
        p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
        p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
        p.CloseFigure();
        return p;
    }
}
