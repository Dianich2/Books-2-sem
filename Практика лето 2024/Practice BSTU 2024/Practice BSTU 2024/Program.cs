using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace Practice_BSTU_2024.Slide01
{
    class Program5
    {
        enum month
        {
            January = 1,
            February = 2,
            March = 3,
            April = 4,
            May = 5,
            June = 6,
            July = 7,
            August = 8,
            September = 9,
            October = 10,
            November = 11,
            December = 12
        }

        public class Computer : IComparable
        {
            static readonly string producer = "ASUS";
            static string model = "ASUS";
            public int number;

            public Computer(int num) { 
                this.number = num;
            }

            public int CompareTo(object obj)
            {
                Computer other = obj as Computer;
                if (this.number == other.number)
                {
                    return 0;
                }
                if (this.number > other.number)
                {
                    return 1;
                }
                return -1;
            }

        }

        interface IGood
        {
            void Fine();
        }

        public abstract class Something
        {
            public abstract void ItsOk();
        }

        public class Case : Something, IGood
        {
            public void Fine()
            {
                Console.WriteLine("Fine");
            }

            public override void ItsOk()
            {
                Console.WriteLine("ItsOk");
            }
        }

        static void Main()
        {
            Console.WriteLine($"{month.January} {(int)month.January} ");
            Console.WriteLine($"{month.February} {(int)month.February}");
            Console.WriteLine($"{month.March} {(int)month.March}");
            Console.WriteLine($"{month.April} {(int)month.April}");
            Console.WriteLine($"{month.May} {(int)month.May}");
            Console.WriteLine($"{month.June} {(int)month.June}");
            Console.WriteLine($"{month.July} {(int)month.July}");
     
            Console.WriteLine(month.July);
            Console.WriteLine(month.August);
            Console.WriteLine(month.September);
            Console.WriteLine(month.October);
            Console.WriteLine(month.November);
            Console.WriteLine(month.December);

            string a = "123.345.678.";
            var mas = a.Split('.').Take(3);
            foreach(var m in mas)
            {
                Console.WriteLine(m);
            }

            ///////////////////////////////////////////
            
            Computer comp1 = new Computer(1);
            Computer comp2 = new Computer(2);

            Console.WriteLine(comp1.CompareTo(comp2));
            

            /////////////////////////////////////////
            
            Case cas = new Case();

            cas.Fine();
            cas.ItsOk();
        }
    }
}