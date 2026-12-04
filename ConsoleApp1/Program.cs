
using System;
using System.Threading;
using System.Diagnostics;

namespace ConsoleApp1
{
    internal class Program
    {
        static string[,] palya = new string[15, 30];
        static string[] hajo = new string[30];

        static int hajohelye = 10;

        static bool[,] ellensegek = new bool[15, 30];
        static bool[,] lovedekek = new bool[15, 30];

        static int elet = 3;
        static int pont = 0;

        static Random random = new Random();

        static Stopwatch ora = Stopwatch.StartNew();

        static long utolsoEllensegLepes = 0;
        static long utolsoLovedekLepes = 0;

        static int ellensegSebesseg = 700;
        static int lovedekSebesseg = 50;

        static bool jatek = true;

        static void feltoltes(string[,] palya)
        {
            for (int i = 0; i < palya.GetLength(0); i++)
            {
                for (int j = 0; j < palya.GetLength(1); j++)
                {
                    palya[i, j] = " ";
                }
            }
        }

        static void hajoFeltoltese()
        {
            for (int i = 0; i < hajo.Length; i++)
            {
                hajo[i] = " ";
            }

            hajo[hajohelye] = "A";
        }

        static void ellensegUj()
        {
            int oszlop = random.Next(0, 30);

            ellensegek[0, oszlop] = true;
        }

        static void ellensegekInditasa()
        {
            for (int i = 0; i < 5; i++)
            {
                int sor = random.Next(0, 5);
                int oszlop = random.Next(0, 30);

                ellensegek[sor, oszlop] = true;
            }
        }

        static void ellensegMozgatas()
        {
            long most = ora.ElapsedMilliseconds;

            if (most - utolsoEllensegLepes >= ellensegSebesseg)
            {
                bool[,] ujEllensegek = new bool[15, 30];

                for (int i = 0; i < 15; i++)
                {
                    for (int j = 0; j < 30; j++)
                    {
                        if (ellensegek[i, j])
                        {
                            if (i + 1 < 15)
                            {
                                ujEllensegek[i + 1, j] = true;
                            }
                            else
                            {
                                elet--;

                                if (elet <= 0)
                                {
                                    jatek = false;
                                }
                            }
                        }
                    }
                }

                ellensegek = ujEllensegek; 

                ellensegUj();

                utolsoEllensegLepes = most;
            }
        }

        static void lovedekLetrehozasa()
        {
            lovedekek[14, hajohelye] = true;
        }

        static void lovedekMozgatas()
        {
            long most = ora.ElapsedMilliseconds;

            if (most - utolsoLovedekLepes >= lovedekSebesseg)
            {
                bool[,] ujLovedekek = new bool[15, 30];

                for (int i = 0; i < 15; i++)
                {
                    for (int j = 0; j < 30; j++)
                    {
                        if (lovedekek[i, j] && i - 1 >= 0)
                        {
                            ujLovedekek[i - 1, j] = true;
                        }
                    }
                }

                lovedekek = ujLovedekek;

                utolsoLovedekLepes = most;
            }
        }

        static void utkozesVizsgalat()
        {
            for (int i = 0; i < 15; i++)
            {
                for (int j = 0; j < 30; j++)
                {
                    if (ellensegek[i, j] && lovedekek[i, j])
                    {
                        ellensegek[i, j] = false;
                        lovedekek[i, j] = false;

                        pont++;
                    }
                }
            }
        }

        static void hajoMozgatas()
        {
            if (Console.KeyAvailable)
            {
                ConsoleKeyInfo gomb = Console.ReadKey(true);

                if (gomb.Key == ConsoleKey.LeftArrow && hajohelye > 0)
                {
                    hajohelye--;
                }
                else if (gomb.Key == ConsoleKey.RightArrow && hajohelye < 29)
                {
                    hajohelye++;
                }
                else if (gomb.Key == ConsoleKey.Spacebar)
                {
                    lovedekLetrehozasa();
                }
                else if (gomb.Key == ConsoleKey.Escape)
                {
                    jatek = false;
                }

                hajoFeltoltese();
            }
        }

        static void palyaFrissitese()
        {
            feltoltes(palya);

            for (int i = 0; i < 15; i++)
            {
                for (int j = 0; j < 30; j++)
                {
                    if (ellensegek[i, j])
                    {  
                        palya[i, j] = "V";
                    }

                    if (lovedekek[i, j])
                    {
                        palya[i, j] = "*";
                    }
                }
            }
        }

        static void kiiratas(string[,] palya)
        {
            Console.SetCursorPosition(0, 0);

            for (int i = 0; i < palya.GetLength(0); i++)
            {
                for (int j = 0; j < palya.GetLength(1); j++)
                {
                    Console.Write(palya[i, j]);
                }

                Console.WriteLine();
            }

            for (int i = 0; i < hajo.Length; i++)
            {
                Console.Write(hajo[i]);
            }

            Console.WriteLine();
            Console.WriteLine("ELETEK: " + elet + " | PONT: " + pont);
            Console.WriteLine("NYILAK - MOZGAS | SPACE - LOVES | ESC - KILEPES");
        }

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;
            Console.CursorVisible = false;
            Console.Clear();

            feltoltes(palya);
            hajoFeltoltese();
            ellensegekInditasa();

            while (jatek)
            {
                hajoMozgatas();

                ellensegMozgatas();

                lovedekMozgatas();

                utkozesVizsgalat();

                palyaFrissitese();

                kiiratas(palya);

                Thread.Sleep(10);
            }

            Console.Clear();
            Console.CursorVisible = true;

            Console.WriteLine("JATEK VEGE!");
            Console.WriteLine("PONTSZAM: " + pont);
            Console.WriteLine("MEGMARADT ELETEK: " + elet);
        }
    }
}
