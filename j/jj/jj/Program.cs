using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace jatek
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int palyaSzelesseg = 20;
            int autoPozicio = palyaSzelesseg / 2;
            int akadalyPozicio = 0;
            int akadalySor = 0;
            int pont = 0;

            Random rnd = new Random();

            Console.CursorVisible = false;

            while (true)
            {
                Console.Clear();

                // új akadály ha leért
                if (akadalySor == 0)
                {
                    akadalyPozicio = rnd.Next(0, palyaSzelesseg);
                }

                // pálya kirajzolása
                for (int i = 0; i < 10; i++)
                {
                    for (int j = 0; j < palyaSzelesseg; j++)
                    {
                        if (i == 9 && j == autoPozicio)
                            Console.Write("A"); // autó
                        else if (i == akadalySor && j == akadalyPozicio)
                            Console.Write("X"); // akadály
                        else
                            Console.Write(".");
                    }
                    Console.WriteLine();
                }

                // ütközés
                if (akadalySor == 9 && akadalyPozicio == autoPozicio)
                {
                    Console.WriteLine("Vége a játéknak!");
                    Console.WriteLine("Pontszám: " + pont);
                    break;
                }

                pont++;
                Console.WriteLine("Pont: " + pont);

                // irányítás
                if (Console.KeyAvailable)
                {
                    var gomb = Console.ReadKey(true).Key;

                    if (gomb == ConsoleKey.LeftArrow && autoPozicio > 0)
                        autoPozicio--;

                    if (gomb == ConsoleKey.RightArrow && autoPozicio < palyaSzelesseg - 1)
                        autoPozicio++;
                }

                akadalySor++;

                if (akadalySor > 9)
                    akadalySor = 0;

                Thread.Sleep(150);
            }

            Console.ReadKey();
        }
    }
}
