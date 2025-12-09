using System;
using System.Collections.Generic;
using System.Text;

namespace dz1
{
    internal class RGB
    {
        public int R;
        public int G;
        public int B;

        public RGB(int r, int g, int b)
        {
            R = r;
            G = g;
            B = b;
        }

        public string HEX()
        {
            string hex = "0123456789ABCDEF";

            int r1 = R / 16;
            int r2 = R % 16;

            int g1 = G / 16;
            int g2 = G % 16;

            int b1 = B / 16;
            int b2 = B % 16;

            return "#" +  hex[r1] + hex[r2] + hex[g1] + hex[g2] + hex[b1] + hex[b2];
        }

        public (double H, double S, double L) ToHSL()
        {
            double r = R / 255.0;
            double g = G / 255.0;
            double b = B / 255.0;

            double max = Math.Max(r, Math.Max(g, b));
            double min = Math.Min(r, Math.Min(g, b));

            double h = 0;
            double l = (max + min) / 2.0;
            double s;

            if (max == min)
            {
                s = 0;
            }
            else
            {
                double diff = max - min;

                if (l < 0.5) s = diff / (max + min);
                else s = diff / (2 - max - min);

                if (max == r) h = (g - b) / diff + (g < b ? 6 : 0);
                else if (max == g) h = (b - r) / diff + 2;
                else h = (r - g) / diff + 4;

                h /= 6;
            }

            return (h * 360, s * 100, l * 100);
        }

        public (double C, double M, double Y, double K) ToCMYK()
        {
            double r = R / 255.0;
            double g = G / 255.0;
            double b = B / 255.0;

            double k = 1 - Math.Max(r, Math.Max(g, b));

            if (k == 1) return (0, 0, 0, 100);

            double c = (1 - r - k) / (1 - k);
            double m = (1 - g - k) / (1 - k);
            double y = (1 - b - k) / (1 - k);

            return (c * 100, m * 100, y * 100, k * 100);
        }
    }
}
