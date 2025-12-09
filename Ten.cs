using System;
using System.Collections.Generic;
using System.Text;

namespace dz1
{
    internal class Ten
    {
        public int V;

        public Ten(int v)
        {
            V = v;
        }

        public string Odinol()
        {
            int v = V;
            string s = "";

            if (v == 0) return "0";

            while (v > 0)
            {
                int r = v % 2;
                s = r + s;
                v = v / 2;
            }
            return s;
        }

        public string Vosem()
        {
            int v = V;
            string n = "";

            if (v == 0) return "0";

            while (v > 0)
            {
                int r = v % 8;
                n = r + n;
                v = v / 8;
            }
            return n;
        }

        public string SixSev()
        {
            int v = V;
            string n = "";
            string six = "0123456789ABCDEF";

            if (v == 0) return "0";

            while (v > 0)
            {
                int r = v % 16;
                n = six[r] + n;
                v = v / 16;
            }
            return n;
        }
    }
}
