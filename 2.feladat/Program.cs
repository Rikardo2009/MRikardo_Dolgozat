using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2.feladat
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
            int[] homersekletek = { 12, 8, -3, 5, 14, -7, 2 };

            Console.WriteLine("A heti hőmérsékletek:");
            foreach (int h in homersekletek)
            {
                Console.Write(h + " ");
            }

            
            int min = homersekletek[0];
            int max = homersekletek[0];
            int osszeg = 0;

            foreach (int h in homersekletek)
            {
                if (h < min)
                {
                    min = h;
                }
                if (h > max)
                { 
                    max = h;
                    osszeg += h;
                }
            }

            double atlag = osszeg / 7.0;

            Console.WriteLine("\nA legalacsonyabb hőmérséklet: " + min + " °C");
            Console.WriteLine("A legmagasabb hőmérséklet: " + max + " °C");
            Console.WriteLine("A heti átlaghőmérséklet: " + atlag.ToString("0.0") + " °C");
            Console.ReadKey();
        }
    }
}
