// Metric Thread Profile - ISO metric screw thread calculator and profile viewer.
// Single file, no installation, no internet connection required.
// Data: ISO 261 (diameter/pitch combinations), formulas: ISO 68-1 basic profile.
//
// Copyright (C) 2026 kerimkalelioglu
// This program is free software: you can redistribute it and/or modify it under the
// terms of the GNU General Public License as published by the Free Software Foundation,
// either version 3 of the License, or (at your option) any later version.
// This program is distributed WITHOUT ANY WARRANTY. See the LICENSE file for details.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;

[assembly: System.Reflection.AssemblyTitle("Metric Thread Profile")]
[assembly: System.Reflection.AssemblyProduct("Metric Thread Profile")]
[assembly: System.Reflection.AssemblyCopyright("Copyright (C) 2026 kerimkalelioglu - GPL-3.0")]
[assembly: System.Reflection.AssemblyVersion("1.3.0.0")]
[assembly: System.Reflection.AssemblyFileVersion("1.3.0.0")]

namespace MetricThread
{
    class ThreadSpec
    {
        public double D;
        public double Coarse;      // 0 = no coarse pitch defined
        public double[] Fine;
    }

    static class IsoData
    {
        // diameter | coarse pitch | fine pitches   (ISO 261)
        static readonly string[] Raw = new string[] {
            "1|0.25|0.2", "1.1|0.25|0.2", "1.2|0.25|0.2", "1.4|0.3|0.2", "1.6|0.35|0.2",
            "1.8|0.35|0.2", "2|0.4|0.25", "2.2|0.45|0.25", "2.5|0.45|0.35", "3|0.5|0.35",
            "3.5|0.6|0.35", "4|0.7|0.5", "4.5|0.75|0.5", "5|0.8|0.5", "5.5||0.5",
            "6|1|0.75", "7|1|0.75", "8|1.25|1,0.75", "9|1.25|1,0.75", "10|1.5|1.25,1,0.75",
            "11|1.5|1,0.75", "12|1.75|1.5,1.25,1", "14|2|1.5,1.25,1", "15||1.5,1", "16|2|1.5,1",
            "17||1.5,1", "18|2.5|2,1.5,1", "20|2.5|2,1.5,1", "22|2.5|2,1.5,1", "24|3|2,1.5,1",
            "25||2,1.5,1", "26||1.5", "27|3|2,1.5,1", "28||2,1.5,1", "30|3.5|3,2,1.5,1",
            "32||2,1.5", "33|3.5|3,2,1.5", "35||1.5", "36|4|3,2,1.5", "38||1.5",
            "39|4|3,2,1.5", "40||3,2,1.5", "42|4.5|4,3,2,1.5", "45|4.5|4,3,2,1.5", "48|5|4,3,2,1.5",
            "50||3,2,1.5", "52|5|4,3,2,1.5", "55||4,3,2,1.5", "56|5.5|4,3,2,1.5", "58||4,3,2,1.5",
            "60|5.5|4,3,2,1.5", "62||4,3,2,1.5", "64|6|4,3,2,1.5", "65||4,3,2,1.5", "68|6|4,3,2,1.5",
            "70||6,4,3,2,1.5", "72||6,4,3,2,1.5", "75||4,3,2,1.5", "76||6,4,3,2,1.5", "78||2",
            "80||6,4,3,2,1.5", "82||2", "85||6,4,3,2", "90||6,4,3,2", "95||6,4,3,2", "100||6,4,3,2"
        };

        public static readonly double[] AllPitches = new double[] {
            0.2, 0.25, 0.3, 0.35, 0.4, 0.45, 0.5, 0.6, 0.7, 0.75, 0.8, 1, 1.25, 1.5,
            1.75, 2, 2.5, 3, 3.5, 4, 4.5, 5, 5.5, 6 };

        public static readonly List<ThreadSpec> Specs = new List<ThreadSpec>();

        static IsoData()
        {
            foreach (string line in Raw)
            {
                string[] p = line.Split('|');
                ThreadSpec s = new ThreadSpec();
                s.D = Num(p[0]);
                s.Coarse = p[1].Length > 0 ? Num(p[1]) : 0;
                List<double> f = new List<double>();
                foreach (string x in p[2].Split(',')) if (x.Length > 0) f.Add(Num(x));
                s.Fine = f.ToArray();
                Specs.Add(s);
            }
        }

        static double Num(string s) { return double.Parse(s, CultureInfo.InvariantCulture); }

        public static ThreadSpec Find(double d)
        {
            foreach (ThreadSpec s in Specs) if (Math.Abs(s.D - d) < 1e-9) return s;
            return null;
        }

        // "coarse", "fine" or null (non-standard)
        public static string Kind(double d, double p)
        {
            ThreadSpec s = Find(d);
            if (s == null) return null;
            if (Math.Abs(s.Coarse - p) < 1e-9) return "coarse";
            foreach (double f in s.Fine) if (Math.Abs(f - p) < 1e-9) return "fine";
            return null;
        }
    }

    class ThreadCalc
    {
        public double d, P, H, d2, d1, d3, h3, H1, r, crestFlat, rootFlat, vMajor, vMinor,
                      drill, infeedDia, compExt, compInt;

        public ThreadCalc(double d, double p)
        {
            this.d = d; P = p;
            H = Math.Sqrt(3) / 2 * p;          // 0.866025 P
            d2 = d - 0.75 * H;                 // d - 0.649519 P
            d1 = d - 1.25 * H;                 // d - 1.082532 P   (D1)
            h3 = 17.0 / 24.0 * H;              // 0.613435 P
            d3 = d - 2 * h3;                   // d - 1.226869 P
            H1 = 5.0 / 8.0 * H;                // 0.541266 P
            r = H / 6;                         // 0.144338 P
            crestFlat = p / 8;                 // flat width at d
            rootFlat = p / 4;                  // flat width at D1
            vMajor = d + H / 4;                // sharp-V peak diameter    d + 0.216506 P
            vMinor = d - 1.75 * H;             // sharp-V bottom diameter  d - 1.515544 P
            drill = d - p;
            infeedDia = 2 * h3;
            double c = Math.Cos(29.5 * Math.PI / 180);
            compExt = h3 / c;
            compInt = H1 / c;
            Tol = new Tolerance(d, p);
        }

        public Tolerance Tol;
    }

    // Tolerance classes 6g (external) and 6H (internal) per ISO 965-1, medium quality, normal engagement.
    // Values are the tabulated ISO 965-1 values (verified against ISO 965-2 limits of sizes);
    // where no tabulated value is stored, the ISO 965-1 formula is used, rounded to the R40 series (marked approximate).
    class Tolerance
    {
        // µm, all for tolerance grade 6
        public int es, Td, TD1, Td2, TD2;
        public bool Approx;
        // limits, mm
        public double dMax, dMin, d2Max, d2Min, d3Min, D2Min, D2Max, D1Min, D1Max;

        static readonly double[] Pitches = { 0.2, 0.25, 0.3, 0.35, 0.4, 0.45, 0.5, 0.6, 0.7, 0.75, 0.8,
                                             1, 1.25, 1.5, 1.75, 2, 2.5, 3, 3.5, 4, 4.5, 5, 5.5, 6 };
        static readonly int[] EsG = { 17, 18, 18, 19, 19, 20, 20, 21, 22, 22, 24,
                                      26, 28, 32, 34, 38, 42, 48, 53, 60, 63, 71, 75, 80 };
        static readonly int[] Td6 = { 56, 67, 75, 85, 95, 100, 106, 125, 140, 140, 150,
                                      180, 212, 236, 265, 280, 335, 375, 425, 475, 500, 530, 560, 600 };
        // TD1(6) for P < 0.35 is not used by ISO 965-2 (5H there) -> formula (0)
        static readonly int[] TD16 = { 0, 0, 0, 100, 112, 125, 140, 160, 180, 190, 200,
                                       236, 265, 300, 335, 375, 450, 500, 560, 600, 670, 710, 750, 800 };

        // diameter ranges: over Lo up to and including Hi
        static readonly double[] RangeLo = { 0.99, 1.4, 2.8, 5.6, 11.2, 22.4, 45, 90, 180 };
        static readonly double[] RangeHi = { 1.4, 2.8, 5.6, 11.2, 22.4, 45, 90, 180, 355 };

        // Td2(6) and TD2(6) per range: "pitch:value" pairs
        static readonly string[] Td2Tab = {
            "0.2:48 0.25:53 0.3:56",
            "0.2:50 0.25:56 0.35:63 0.4:67 0.45:71",
            "0.35:67 0.5:75 0.6:85 0.7:90 0.75:90 0.8:95",
            "0.75:100 1:112 1.25:118 1.5:132",
            "1:118 1.25:132 1.5:140 1.75:150 2:160 2.5:170",
            "1:125 1.5:150 2:170 3:200 3.5:212 4:224 4.5:236",
            "1.5:160 2:180 3:212 4:236 5:250 5.5:265 6:280",
            "2:190 3:224 4:250 6:300",
            "" };
        static readonly string[] TD2Tab = {
            "0.25:71 0.3:75",
            "0.35:85 0.4:90 0.45:95",
            "0.5:100 0.6:112 0.7:118 0.8:125",
            "0.75:132 1:150 1.25:160 1.5:180",
            "1:160 1.25:180 1.5:190 1.75:200 2:212 2.5:224",
            "1.5:200 2:224 3:265 3.5:280 4:300 4.5:315",
            "1.5:212 2:236 5:335 5.5:355 6:375",
            "2:250 3:300 6:400",
            "" };

        static readonly double[] R40 = { 10, 10.6, 11.2, 11.8, 12.5, 13.2, 14, 15, 16, 17, 18, 19, 20, 21.2,
            22.4, 23.6, 25, 26.5, 28, 30, 31.5, 33.5, 35.5, 37.5, 40, 42.5, 45, 47.5, 50, 53, 56, 60, 63,
            67, 71, 75, 80, 85, 90, 95 };

        public Tolerance(double d, double p)
        {
            int pi = IndexOf(Pitches, p);
            int ri = RangeLo.Length - 1;
            for (int i = 0; i < RangeLo.Length; i++) if (d <= RangeHi[i]) { ri = i; break; }

            es = pi >= 0 ? EsG[pi] : Approximate(15 + 11 * p);
            Td = pi >= 0 ? Td6[pi] : Approximate(180 * Math.Pow(p, 2.0 / 3) - 3.15 / Math.Sqrt(p));
            TD1 = pi >= 0 && TD16[pi] > 0 ? TD16[pi]
                : Approximate(p < 1 ? 433 * p - 190 * Math.Pow(p, 1.22) : 230 * Math.Pow(p, 0.7));

            double dm = Math.Sqrt(RangeLo[ri] * RangeHi[ri]);
            int v;
            Td2 = Lookup(Td2Tab[ri], p, out v) ? v : Approximate(90 * Math.Pow(p, 0.4) * Math.Pow(dm, 0.1));
            TD2 = Lookup(TD2Tab[ri], p, out v) ? v : Approximate(1.32 * Td2);

            double H = Math.Sqrt(3) / 2 * p;
            // the standard rounds basic diameters to 0.001 mm before applying deviations
            double d2 = Math.Round(d - 0.75 * H, 3), d1 = Math.Round(d - 1.25 * H, 3);
            dMax = d - es / 1000.0;          dMin = dMax - Td / 1000.0;
            d2Max = d2 - es / 1000.0;        d2Min = d2Max - Td2 / 1000.0;
            d3Min = Math.Round(d2Min - H + 0.25 * p, 3);   // rounded root, minimum radius 0.125 P
            D2Min = d2;                      D2Max = d2 + TD2 / 1000.0;
            D1Min = d1;                      D1Max = d1 + TD1 / 1000.0;
        }

        int Approximate(double um) { Approx = true; return RoundR40(um); }

        static int RoundR40(double x)
        {
            double scale = 1;
            while (x >= 100) { x /= 10; scale *= 10; }
            while (x < 10) { x *= 10; scale /= 10; }
            double best = R40[0];
            foreach (double r in R40) if (Math.Abs(r - x) < Math.Abs(best - x)) best = r;
            if (Math.Abs(100 - x) < Math.Abs(best - x)) best = 100;
            return (int)Math.Round(best * scale);
        }

        static int IndexOf(double[] a, double p)
        {
            for (int i = 0; i < a.Length; i++) if (Math.Abs(a[i] - p) < 1e-9) return i;
            return -1;
        }

        static bool Lookup(string tab, double p, out int val)
        {
            val = 0;
            foreach (string pair in tab.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries))
            {
                string[] kv = pair.Split(':');
                if (Math.Abs(double.Parse(kv[0], CultureInfo.InvariantCulture) - p) < 1e-9)
                { val = int.Parse(kv[1]); return true; }
            }
            return false;
        }
    }

    class DiagramPanel : Panel
    {
        public ThreadCalc Calc;
        public string Title = "";

        public DiagramPanel()
        {
            DoubleBuffered = true;
            ResizeRedraw = true;
            BackColor = Color.White;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Draw(e.Graphics, ClientRectangle);
        }

        static string F(double v) { return v.ToString("0.000", CultureInfo.InvariantCulture); }
        const string DIA = "\u00D8";   // Ø

        public void Draw(Graphics g, Rectangle area)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            g.Clear(Color.White);
            if (Calc == null) return;

            float k = g.DpiX / 96f;
            double H = Math.Sqrt(3) / 2;       // profile units: P = 1
            double yd = 7 * H / 8, yd2 = H / 2, yD1 = H / 4, yd3 = H / 6, R = H / 6;
            const double xMin = -0.35, xMax = 1.35;

            float left = area.Left + 300 * k, right = area.Right - 280 * k;
            float top = area.Top + 170 * k, bottom = area.Bottom - 210 * k;
            float s = (float)Math.Min((right - left) / (xMax - xMin), (bottom - top) / H);
            if (s < 20) s = 20;
            float cx = (left + right) / 2;
            // center the whole drawing (pitch dimension ... diameter line ends) vertically
            float contentH = (float)(H * s) + 280 * k;
            float avail = (area.Bottom - 120 * k) - (area.Top + 60 * k);   // leaves room for the tolerance box
            float y0 = area.Top + 60 * k + Math.Max(0, (avail - contentH) / 2) + 110 * k + (float)(H * s);   // sharp-V bottom (y = 0)

            Func<double, float> X = delegate(double x) { return cx + (float)((x - 0.5) * s); };
            Func<double, float> Y = delegate(double y) { return y0 - (float)(y * s); };

            float xa = X(xMin), xb = X(xMax);
            float yAxis = Y(0) + 115 * k;      // thread axis (not to scale)
            float yDimEnd = yAxis + 55 * k;    // diameter lines continue past the axis

            using (Font fTitle = new Font("Segoe UI", 20, FontStyle.Bold))
            using (Font fDim = new Font("Segoe UI", 10.5f, FontStyle.Bold))
            using (Font fSmall = new Font("Segoe UI", 9))
            using (Pen thin = new Pen(Color.FromArgb(120, 120, 120), 1f * k))
            using (Pen bold = new Pen(Color.Black, 2.6f * k))
            using (Pen ext = new Pen(Color.FromArgb(90, 90, 90), 1f * k))
            using (Pen dashDot = new Pen(Color.FromArgb(90, 90, 90), 1f * k))
            using (Pen axisPen = new Pen(Color.FromArgb(40, 40, 40), 1.4f * k))
            using (Pen line = new Pen(Color.Black, 1.3f * k))
            using (Pen arrow1 = new Pen(Color.Black, 1.3f * k))
            using (Pen arrow2 = new Pen(Color.Black, 1.3f * k))
            using (SolidBrush boltFill = new SolidBrush(Color.FromArgb(214, 228, 245)))
            using (SolidBrush nutFill = new SolidBrush(Color.FromArgb(250, 230, 205)))
            {
                dashDot.DashPattern = new float[] { 12, 3, 2, 3 };
                axisPen.DashPattern = new float[] { 18, 4, 3, 4 };
                bold.LineJoin = LineJoin.Round;
                AdjustableArrowCap cap = new AdjustableArrowCap(4, 7, true);
                arrow1.CustomEndCap = cap;                               // single arrow
                arrow2.CustomEndCap = cap; arrow2.CustomStartCap = cap;  // double arrow

                // ---- Title
                g.DrawString(Title, fTitle, Brushes.Black, area.Left + 14 * k, area.Top + 8 * k);

                // ---- Profile geometry
                List<PointF> bolt = new List<PointF>();
                List<PointF> nut = new List<PointF>();
                for (int v = -1; v <= 2; v++)
                {
                    // external thread: root arc at V-bottom v (center (v, 2R), 210°..330°)
                    for (int i = 0; i <= 24; i++)
                    {
                        double a = (210 + 120.0 * i / 24) * Math.PI / 180;
                        bolt.Add(new PointF(X(v + R * Math.Cos(a)), Y(2 * R + R * Math.Sin(a))));
                    }
                    bolt.Add(new PointF(X(v + 0.4375), Y(yd)));
                    bolt.Add(new PointF(X(v + 0.5625), Y(yd)));
                    // internal thread: flat crest at D1, flat root at D
                    nut.Add(new PointF(X(v - 0.125), Y(yD1)));
                    nut.Add(new PointF(X(v + 0.125), Y(yD1)));
                    nut.Add(new PointF(X(v + 0.4375), Y(yd)));
                    nut.Add(new PointF(X(v + 0.5625), Y(yd)));
                }

                RectangleF clip = new RectangleF(xa, Y(H) - 5 * k, xb - xa, Y(0) - Y(H) + 30 * k);
                g.SetClip(clip);
                List<PointF> bf = new List<PointF>(bolt);
                bf.Add(new PointF(bolt[bolt.Count - 1].X, Y(0) + 30 * k));
                bf.Add(new PointF(bolt[0].X, Y(0) + 30 * k));
                g.FillPolygon(boltFill, bf.ToArray());
                List<PointF> nf = new List<PointF>(nut);
                nf.Add(new PointF(nut[nut.Count - 1].X, Y(H) - 5 * k));
                nf.Add(new PointF(nut[0].X, Y(H) - 5 * k));
                g.FillPolygon(nutFill, nf.ToArray());

                // fundamental triangle (thin)
                List<PointF> tri = new List<PointF>();
                for (int v = -1; v <= 2; v++) { tri.Add(new PointF(X(v), Y(0))); tri.Add(new PointF(X(v + 0.5), Y(H))); }
                g.DrawLines(thin, tri.ToArray());
                // profiles (bold)
                g.DrawLines(bold, bolt.ToArray());
                for (int v = -1; v <= 2; v++)
                    g.DrawLine(bold, X(v - 0.125), Y(yD1), X(v + 0.125), Y(yD1));
                g.ResetClip();

                // ---- Thread axis (centerline) — diameters are measured across it
                float xAxisL = xa - 290 * k, xAxisR = xb + 275 * k;
                g.DrawLine(axisPen, xAxisL, yAxis, xAxisR, yAxis);
                string axisTxt = "THREAD AXIS (not to scale)";
                SizeF axSz = g.MeasureString(axisTxt, fSmall);
                float axTx = (xa + xb) / 2 - axSz.Width / 2;
                g.FillRectangle(Brushes.White, axTx - 4 * k, yAxis - axSz.Height / 2, axSz.Width + 8 * k, axSz.Height);
                g.DrawString(axisTxt, fSmall, Brushes.DimGray, axTx, yAxis - axSz.Height / 2);

                // ---- Vertical centerlines (x = 0, 0.5, 1)
                g.DrawLine(dashDot, X(0), Y(H) - 120 * k, X(0), Y(0) + 25 * k);
                g.DrawLine(dashDot, X(1), Y(H) - 120 * k, X(1), Y(0) + 25 * k);
                g.DrawLine(dashDot, X(0.5), Y(H) - 10 * k, X(0.5), Y(yd2) + 30 * k);

                // ---- Pitch P (top)
                float yP = Y(H) - 105 * k;
                g.DrawLine(arrow2, X(0) + 1, yP, X(1) - 1, yP);
                TextH(g, "P = " + F(Calc.P), fDim, X(0.5), yP);

                // ---- Crest flat (P/8) at d  and  flat (P/4) at D1 — outside arrows
                float yFlat = Y(H) - 45 * k;
                FlatDim(g, ext, line, arrow1, fDim, X(0.4375), X(0.5625), Y(yd), yFlat, k,
                        "P/8 = " + F(Calc.crestFlat), -1);
                FlatDim(g, ext, line, arrow1, fDim, X(0.875), X(1.125), Y(yD1), yFlat, k,
                        "P/4 = " + F(Calc.rootFlat), +1);

                // ---- 60° arc
                float ar = (float)(0.42 * H * s);
                PointF apex = new PointF(X(0.5), Y(H));
                g.DrawArc(arrow2, apex.X - ar, apex.Y - ar, 2 * ar, 2 * ar, 62, 56);
                TextH(g, "60°", fDim, apex.X, apex.Y + ar + 13 * k);

                // ---- Left: diameters (sharp-V peak, d, d2, D1)
                float xL_v = xa - 235 * k, xL_d = xa - 175 * k, xL_d2 = xa - 115 * k, xL_D1 = xa - 55 * k;
                g.DrawLine(ext, xL_v - 8 * k, Y(H), X(0.5), Y(H));
                g.DrawLine(ext, xL_d - 8 * k, Y(yd), xb + 150 * k, Y(yd));
                g.DrawLine(dashDot, xL_d2 - 8 * k, Y(yd2), xb + 20 * k, Y(yd2));
                g.DrawLine(ext, xL_D1 - 8 * k, Y(yD1), xb + 120 * k, Y(yD1));

                DiaDim(g, arrow2, fDim, xL_v, Y(H), yDimEnd, (Y(H) + yAxis) / 2, DIA + " " + F(Calc.vMajor) + "  (sharp V)");
                DiaDim(g, arrow2, fDim, xL_d, Y(yd), yDimEnd, (Y(yd) + yAxis) / 2, "d = D = " + DIA + " " + F(Calc.d));
                DiaDim(g, arrow2, fDim, xL_d2, Y(yd2), yDimEnd, (Y(yd2) + yAxis) / 2, "d2 = D2 = " + DIA + " " + F(Calc.d2));
                DiaDim(g, arrow2, fDim, xL_D1, Y(yD1), yDimEnd, (Y(yD1) + yAxis) / 2, "D1 = " + DIA + " " + F(Calc.d1));

                // ---- Right: depths, sharp-V bottom diameter, d3
                float xR_h3 = xb + 50 * k, xR_H1 = xb + 110 * k, xR_v = xb + 170 * k, xR_d3 = xb + 230 * k;
                g.DrawLine(ext, X(1), Y(0), xR_v + 10 * k, Y(0));
                g.DrawLine(ext, X(1), Y(yd3), xR_d3 + 10 * k, Y(yd3));
                g.DrawLine(arrow2, xR_h3, Y(yd) + 1, xR_h3, Y(yd3) - 1);
                g.DrawLine(arrow2, xR_H1, Y(yd) + 1, xR_H1, Y(yD1) - 1);
                TextV(g, "h3 = " + F(Calc.h3), fDim, xR_h3, (Y(yd) + Y(yd3)) / 2);
                TextV(g, "H1 = " + F(Calc.H1), fDim, xR_H1, (Y(yd) + Y(yD1)) / 2);
                DiaDim(g, arrow2, fDim, xR_v, Y(0), yDimEnd, (Y(0) + yAxis) / 2 + 30 * k, DIA + " " + F(Calc.vMinor) + " (sharp V)");
                DiaDim(g, arrow2, fDim, xR_d3, Y(yd3), yDimEnd, (Y(yd3) + yAxis) / 2, "d3 = " + DIA + " " + F(Calc.d3));

                // ---- r (root radius)
                double ra = 300 * Math.PI / 180;
                PointF rp = new PointF(X(1 + R * Math.Cos(ra)), Y(2 * R + R * Math.Sin(ra)));
                PointF rt = new PointF(rp.X + 45 * k, rp.Y + 55 * k);
                g.DrawLine(arrow1, rt, rp);
                TextH(g, "r = " + F(Calc.r), fDim, rt.X + 8 * k, rt.Y + 12 * k);

                // ---- Tolerance box (6g / 6H limits)
                Tolerance t = Calc.Tol;
                string[] tl = {
                    "6g bolt     d  " + F(t.dMax) + " / " + F(t.dMin) + "     d2  " + F(t.d2Max) + " / " + F(t.d2Min) + "     d3 min  " + F(t.d3Min),
                    "6H nut     D1  " + F(t.D1Min) + " / " + F(t.D1Max) + "     D2  " + F(t.D2Min) + " / " + F(t.D2Max) + "     D min  " + F(Calc.d) };
                using (Font fTol = new Font("Consolas", 10.5f, FontStyle.Bold))
                {
                    float lh = g.MeasureString("X", fTol).Height;
                    float bw = Math.Max(g.MeasureString(tl[0], fTol).Width, g.MeasureString(tl[1], fTol).Width) + 20 * k;
                    float bh = 2 * lh + 14 * k;
                    float bx = area.Left + 14 * k, by = area.Bottom - 40 * k - bh;
                    using (SolidBrush bb = new SolidBrush(Color.FromArgb(246, 247, 249)))
                        g.FillRectangle(bb, bx, by, bw, bh);
                    g.DrawRectangle(thin, bx, by, bw, bh);
                    g.DrawString(tl[0], fTol, Brushes.Black, bx + 10 * k, by + 7 * k);
                    g.DrawString(tl[1], fTol, Brushes.Black, bx + 10 * k, by + 7 * k + lh);
                    g.DrawString("Limits in mm  ·  bolt: max / min  ·  nut: min / max" + (t.Approx ? "  —  ≈ from ISO 965-1 formulas" : "  —  ISO 965"),
                        fSmall, Brushes.Gray, bx, by - 20 * k);
                }

                // ---- Legend
                float ly = area.Bottom - 30 * k, lx = area.Left + 14 * k;
                g.FillRectangle(boltFill, lx, ly, 22 * k, 14 * k); g.DrawRectangle(thin, lx, ly, 22 * k, 14 * k);
                g.DrawString("External thread (bolt)", fSmall, Brushes.Black, lx + 28 * k, ly - 2 * k);
                lx += 185 * k;
                g.FillRectangle(nutFill, lx, ly, 22 * k, 14 * k); g.DrawRectangle(thin, lx, ly, 22 * k, 14 * k);
                g.DrawString("Internal thread (nut)", fSmall, Brushes.Black, lx + 28 * k, ly - 2 * k);
                lx += 175 * k;
                g.DrawString("ISO 68-1 basic profile  ·  dimensions in mm  ·  drawing not to scale (normalized to P)",
                    fSmall, Brushes.Gray, lx, ly - 2 * k);
            }
        }

        // Diameter dimension: arrow at the profile level, line crosses the axis and ends with an arrow beyond it.
        static void DiaDim(Graphics g, Pen arrow2, Font f, float x, float yTop, float yEnd, float yText, string t)
        {
            g.DrawLine(arrow2, x, yTop + 1, x, yEnd);
            TextV(g, t, f, x, yText);
        }

        // Small width dimension with arrows from outside, text above, extension lines from the flat.
        static void FlatDim(Graphics g, Pen ext, Pen line, Pen arrow1, Font f, float x1, float x2,
                            float yFrom, float yDim, float k, string t, int side)
        {
            g.DrawLine(ext, x1, yFrom, x1, yDim - 8 * k);
            g.DrawLine(ext, x2, yFrom, x2, yDim - 8 * k);
            float a = 22 * k;
            g.DrawLine(line, x1, yDim, x2, yDim);
            g.DrawLine(arrow1, x1 - a, yDim, x1, yDim);
            g.DrawLine(arrow1, x2 + a, yDim, x2, yDim);
            SizeF sz = g.MeasureString(t, f);
            float tx = side < 0 ? x1 - a - sz.Width - 2 * k : x2 + a + 2 * k;
            g.FillRectangle(Brushes.White, tx, yDim - sz.Height / 2, sz.Width, sz.Height);
            g.DrawString(t, f, Brushes.Black, tx, yDim - sz.Height / 2);
        }

        static void TextH(Graphics g, string t, Font f, float x, float y)
        {
            SizeF sz = g.MeasureString(t, f);
            g.FillRectangle(Brushes.White, x - sz.Width / 2, y - sz.Height / 2, sz.Width, sz.Height);
            g.DrawString(t, f, Brushes.Black, x - sz.Width / 2, y - sz.Height / 2);
        }

        static void TextV(Graphics g, string t, Font f, float x, float y)
        {
            GraphicsState st = g.Save();
            g.TranslateTransform(x, y);
            g.RotateTransform(-90);
            SizeF sz = g.MeasureString(t, f);
            g.FillRectangle(Brushes.White, -sz.Width / 2 - 2, -sz.Height / 2, sz.Width + 4, sz.Height);
            g.DrawString(t, f, Brushes.Black, -sz.Width / 2, -sz.Height / 2);
            g.Restore(st);
        }
    }

    class MainForm : Form
    {
        ComboBox cbD, cbP;
        Label lblKind;
        DiagramPanel diagram;
        ListView list;
        bool filling;

        static readonly CultureInfo Inv = CultureInfo.InvariantCulture;
        static string N(double v) { return v.ToString("0.###", Inv); }
        static string F(double v) { return v.ToString("0.000", Inv); }

        public MainForm()
        {
            Text = "Metric Thread Profile (ISO)";
            Font = new Font("Segoe UI", 10);
            AutoScaleMode = AutoScaleMode.Dpi;
            Size = new Size(1500, 950);
            MinimumSize = new Size(1100, 700);
            StartPosition = FormStartPosition.CenterScreen;
            try { Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath); } catch { }

            FlowLayoutPanel bar = new FlowLayoutPanel();
            bar.Dock = DockStyle.Top; bar.Height = 52; bar.Padding = new Padding(8, 10, 8, 4);
            bar.WrapContents = false;

            bar.Controls.Add(MkLabel("Diameter:"));
            cbD = new ComboBox(); cbD.Width = 110; cbD.DropDownStyle = ComboBoxStyle.DropDown;
            cbD.MaxDropDownItems = 25;
            foreach (ThreadSpec s in IsoData.Specs) cbD.Items.Add("M" + N(s.D));
            bar.Controls.Add(cbD);

            bar.Controls.Add(MkLabel("   Pitch:"));
            cbP = new ComboBox(); cbP.Width = 220; cbP.DropDownStyle = ComboBoxStyle.DropDown;
            cbP.MaxDropDownItems = 25;
            bar.Controls.Add(cbP);

            lblKind = MkLabel(""); lblKind.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblKind.Margin = new Padding(20, 6, 0, 0);
            bar.Controls.Add(lblKind);

            Button bCopy = new Button(); bCopy.Text = "Copy values"; bCopy.AutoSize = true;
            bCopy.Margin = new Padding(30, 1, 0, 0);
            bCopy.Click += delegate { CopyValues(); };
            bar.Controls.Add(bCopy);
            Button bSave = new Button(); bSave.Text = "Save image (PNG)"; bSave.AutoSize = true;
            bSave.Margin = new Padding(8, 1, 0, 0);
            bSave.Click += delegate { SavePng(); };
            bar.Controls.Add(bSave);

            list = new ListView();
            list.Dock = DockStyle.Right; list.Width = 480;
            list.View = View.Details; list.FullRowSelect = true; list.GridLines = true;
            list.HeaderStyle = ColumnHeaderStyle.Nonclickable;
            list.Columns.Add("Symbol", 75);
            list.Columns.Add("mm", 80, HorizontalAlignment.Right);
            list.Columns.Add("Description", 305);

            diagram = new DiagramPanel(); diagram.Dock = DockStyle.Fill;

            Controls.Add(diagram);
            Controls.Add(list);
            Controls.Add(bar);

            cbD.SelectedIndexChanged += delegate { if (!filling) OnDiameterChanged(); };
            cbD.TextUpdate += delegate { if (!filling) OnDiameterChanged(); };
            cbP.SelectedIndexChanged += delegate { if (!filling) UpdateAll(); };
            cbP.TextUpdate += delegate { if (!filling) UpdateAll(); };

            string[] args = Environment.GetCommandLineArgs();
            cbD.Text = args.Length > 1 ? args[1] : "M12";
            OnDiameterChanged();
            if (args.Length > 2)
            {
                double? ap = ParseNum(args[2]);
                for (int i = 0; ap.HasValue && i < cbP.Items.Count; i++)
                    if (Math.Abs(ParseNum(cbP.Items[i].ToString()).Value - ap.Value) < 1e-9) cbP.SelectedIndex = i;
            }
        }

        static Label MkLabel(string t)
        {
            Label l = new Label(); l.Text = t; l.AutoSize = true; l.Margin = new Padding(3, 6, 3, 0);
            return l;
        }

        static double? ParseNum(string t)
        {
            if (t == null) return null;
            t = t.Trim().TrimStart('M', 'm').Trim().Replace(',', '.');
            int sp = t.IndexOf(' ');
            if (sp > 0) t = t.Substring(0, sp);
            double v;
            if (double.TryParse(t, NumberStyles.Float, Inv, out v) && v > 0) return v;
            return null;
        }

        void OnDiameterChanged()
        {
            double? d = ParseNum(cbD.Text);
            double? oldP = ParseNum(cbP.Text);
            filling = true;
            cbP.Items.Clear();
            ThreadSpec s = d.HasValue ? IsoData.Find(d.Value) : null;
            List<double> used = new List<double>();
            if (s != null)
            {
                if (s.Coarse > 0) { cbP.Items.Add(N(s.Coarse) + "   (coarse)"); used.Add(s.Coarse); }
                foreach (double f in s.Fine) { cbP.Items.Add(N(f) + "   (fine)"); used.Add(f); }
            }
            foreach (double p in IsoData.AllPitches)
                if (!used.Contains(p)) cbP.Items.Add(N(p) + "   (non-standard)");

            // keep the previous pitch if present, otherwise select the first (coarse) one
            int idx = 0;
            if (oldP.HasValue)
                for (int i = 0; i < cbP.Items.Count; i++)
                    if (Math.Abs(ParseNum(cbP.Items[i].ToString()).Value - oldP.Value) < 1e-9) { idx = i; break; }
            if (cbP.Items.Count > 0) cbP.SelectedIndex = idx;
            filling = false;
            UpdateAll();
        }

        void UpdateAll()
        {
            double? d = ParseNum(cbD.Text);
            double? p = ParseNum(cbP.Text);
            list.Items.Clear();
            if (!d.HasValue || !p.HasValue || p.Value >= d.Value)
            {
                diagram.Calc = null; diagram.Invalidate();
                lblKind.Text = "Enter a valid diameter and pitch"; lblKind.ForeColor = Color.Firebrick;
                return;
            }
            ThreadCalc c = new ThreadCalc(d.Value, p.Value);
            string kind = IsoData.Kind(d.Value, p.Value);
            string name = kind == "coarse" ? "M" + N(c.d) : "M" + N(c.d) + " × " + N(c.P);
            if (kind == null) { lblKind.Text = name + "  —  not in ISO 261 (non-standard)"; lblKind.ForeColor = Color.DarkOrange; }
            else { lblKind.Text = name + "  —  ISO 261 " + kind + " thread"; lblKind.ForeColor = Color.DarkGreen; }

            diagram.Calc = c;
            diagram.Title = "M" + N(c.d) + " × " + N(c.P);
            diagram.Invalidate();

            Row("P", c.P, "Pitch");
            Row("d = D", c.d, "Major (nominal) diameter");
            Row("d2 = D2", c.d2, "Pitch diameter  = d − 0.6495·P");
            Row("D1", c.d1, "Nut minor diameter  = d − 1.0825·P");
            Row("d3", c.d3, "Bolt minor (root) diameter  = d − 1.2269·P");
            Row("H", c.H, "Fundamental triangle height  = 0.8660·P");
            Row("h3", c.h3, "Bolt thread depth  = 0.6134·P");
            Row("H1", c.H1, "Nut thread depth (engagement)  = 0.5413·P");
            Row("r", c.r, "Bolt root radius  = 0.1443·P");
            Row("P/8", c.crestFlat, "Crest flat width at d (basic)");
            Row("P/4", c.rootFlat, "Flat width at D1 (basic)");
            Row("Ø V max", c.vMajor, "Sharp-V peak diameter  = d + 0.2165·P");
            Row("Ø V min", c.vMinor, "Sharp-V bottom diameter  = d − 1.5155·P");
            Tolerance t = c.Tol;
            string ax = t.Approx ? "  (≈ formula)" : "";
            Header("6g — external thread (bolt)" + ax);
            RowS("es", "−" + F(t.es / 1000.0), "Fundamental deviation (allowance)");
            Row("d max", t.dMax, "Major diameter max");
            Row("d min", t.dMin, "Major diameter min  (Td = " + t.Td + " µm)");
            Row("d2 max", t.d2Max, "Pitch diameter max");
            Row("d2 min", t.d2Min, "Pitch diameter min  (Td2 = " + t.Td2 + " µm)");
            Row("d3 min", t.d3Min, "Minor diameter min (rounded root)");
            Header("6H — internal thread (nut)" + ax);
            Row("D1 min", t.D1Min, "Minor diameter min");
            Row("D1 max", t.D1Max, "Minor diameter max  (TD1 = " + t.TD1 + " µm)");
            Row("D2 min", t.D2Min, "Pitch diameter min");
            Row("D2 max", t.D2Max, "Pitch diameter max  (TD2 = " + t.TD2 + " µm)");
            Row("D min", c.d, "Major diameter min");
            Header("Lathe");
            Row("Drill", c.drill, "Tap drill size ≈ D − P");
            Row("2·h3", c.infeedDia, "External: total infeed on diameter (d − d3)");
            Row("h3/cos", c.compExt, "External: compound slide @29.5° total infeed");
            Row("H1/cos", c.compInt, "Internal: compound slide @29.5° total infeed");
        }

        void Row(string sym, double v, string desc) { RowS(sym, F(v), desc); }

        void RowS(string sym, string v, string desc)
        {
            list.Items.Add(new ListViewItem(new string[] { sym, v, desc }));
        }

        void Header(string text)
        {
            list.Items.Add(new ListViewItem(new string[] { "", "", "" }));
            ListViewItem it = new ListViewItem(new string[] { "", "", text });
            it.Font = new Font(list.Font, FontStyle.Bold);
            it.UseItemStyleForSubItems = true;
            list.Items.Add(it);
        }

        void CopyValues()
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine(diagram.Title);
            foreach (ListViewItem it in list.Items)
                if (it.SubItems[0].Text.Length == 0 && it.SubItems[2].Text.Length > 0)
                    sb.AppendLine().AppendLine(it.SubItems[2].Text);
                else if (it.SubItems[0].Text.Length > 0)
                    sb.AppendLine(it.SubItems[0].Text + "\t" + it.SubItems[1].Text + "\t" + it.SubItems[2].Text);
            Clipboard.SetText(sb.ToString());
        }

        void SavePng()
        {
            if (diagram.Calc == null) return;
            using (SaveFileDialog dlg = new SaveFileDialog())
            {
                dlg.Filter = "PNG image|*.png";
                dlg.FileName = diagram.Title.Replace(" × ", "x") + ".png";
                if (dlg.ShowDialog(this) != DialogResult.OK) return;
                Rectangle r = new Rectangle(0, 0, Math.Max(diagram.Width, 1100), Math.Max(diagram.Height, 800));
                using (Bitmap bmp = new Bitmap(r.Width, r.Height))
                {
                    using (Graphics g = Graphics.FromImage(bmp)) diagram.Draw(g, r);
                    bmp.Save(dlg.FileName, ImageFormat.Png);
                }
            }
        }
    }

    static class Program
    {
        [DllImport("user32.dll")] static extern bool SetProcessDPIAware();

        [STAThread]
        static void Main()
        {
            try { SetProcessDPIAware(); } catch { }
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
        }
    }
}
