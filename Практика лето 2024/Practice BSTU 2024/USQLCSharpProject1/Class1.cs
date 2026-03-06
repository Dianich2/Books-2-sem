using System;
using System.Collections.Generic;
using System.Text;
using System.IO;
using System.Globalization;
using System.Collections;
using System.Linq;
using System.Text.RegularExpressions;
namespace Practice_BSTU_2024
{
    namespace Slide01
    {
        public class Program
        {
            public static void Main()
            {
                string[] a = Console.ReadLine().Split(' ');
                int n;
                string buf = "";
                int ost = 0;
                bool t = true;
                if (a[0].Length > a[1].Length)
                {
                    n = a[1].Length;
                }
                else
                {
                    n = a[0].Length;
                    t = false;
                }
                int l1 = a[0].Length;
                int l2 = a[1].Length;
                for (int i = 1; i <= n; i++)
                {
                    int g = (a[0][l1 - i] - '0') + (a[1][l2 - i] - '0');
                    if (ost != 0)
                    {
                        g += ost;
                    }
                    ost = g / 3;
                    g = g % 3;
                    buf += (g.ToString());
                }
                int h;
                if (t)
                {
                    h = a[0].Length;
                }
                else
                {
                    h = a[1].Length;
                }
                if (t)
                {
                    for (int i = l1 - n - 1; i >= 0; i--)
                    {
                        if (ost != 0)
                        {
                            buf += (((a[0][i] - '0') + ost) % 3);
                            ost = (((a[0][i] - '0') + ost) / 3);
                        }
                        buf += a[0][i];
                    }
                }
                else
                {
                    for (int i = l2 - n - 1; i >= 0; i--)
                    {
                        if (ost != 0)
                        {
                            buf += (((a[1][i] - '0') + ost) / 3);
                            ost = (((a[1][i] - '0') + ost) % 3);
                        }
                        buf += a[1][i];
                    }
                }
                if (ost != 0)
                {
                    buf += (ost.ToString());
                }
                buf = string.Concat(buf.Reverse());
                long ans = 0;
                int step = 0;
                for (int i = buf.Length - 1; i >= 0; i--)
                {
                    ans += ((buf[i] - '0') * (int)Math.Pow(3, step));
                    step++;
                }
                Console.WriteLine(ans);
            }
        }
    }
}
