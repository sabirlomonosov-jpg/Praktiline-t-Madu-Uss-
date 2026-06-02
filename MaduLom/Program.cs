using System;
using System.Linq;
using System.Threading;

namespace SnakeGame
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== USSIMÄNG ===");
            Console.WriteLine("1 - Lihtne");
            Console.WriteLine("2 - Keskmine");
            Console.WriteLine("3 - Raske");
            Console.Write("Valik: ");

            int tase = int.Parse(Console.ReadLine());

            ManguSeaded seaded =
                new ManguSeaded(tase);

            Console.Clear();

            Console.SetWindowSize(
                seaded.Laius + 2,
                seaded.Kõrgus + 2);

            Console.CursorVisible = false;

            Kaart kaart =
                new Kaart(seaded.Laius,
                          seaded.Kõrgus);

            kaart.Joonista();

            Uss uss = new Uss(10, 10, 3);

            Toit toit =
                new Toit(seaded.Laius,
                         seaded.Kõrgus);

            int skoor = 0;

            while (true)
            {
                Console.SetCursorPosition(2, 0);
                Console.Write($"Skoor: {skoor} ");

                if (Console.KeyAvailable)
                {
                    ConsoleKeyInfo klahv =
                        Console.ReadKey(true);

                    if (klahv.Key == ConsoleKey.UpArrow &&
                        uss.PraeguneSuund != Suund.Alla)
                        uss.PraeguneSuund = Suund.Üles;

                    else if (klahv.Key == ConsoleKey.DownArrow &&
                             uss.PraeguneSuund != Suund.Üles)
                        uss.PraeguneSuund = Suund.Alla;

                    else if (klahv.Key == ConsoleKey.LeftArrow &&
                             uss.PraeguneSuund != Suund.Paremale)
                        uss.PraeguneSuund = Suund.Vasakule;

                    else if (klahv.Key == ConsoleKey.RightArrow &&
                             uss.PraeguneSuund != Suund.Vasakule)
                        uss.PraeguneSuund = Suund.Paremale;
                }

                uss.Liigu();

                Punkt pea = uss.HangiPea();

                if (kaart.Takistused.Any(
                    t => t.X == pea.X &&
                         t.Y == pea.Y))
                {
                    Heliefektid.MängiKaotust();
                    break;
                }

                if (uss.KontrolliEnnast())
                {
                    Heliefektid.MängiKaotust();
                    break;
                }

                if (pea.X == toit.Asukoht.X &&
                    pea.Y == toit.Asukoht.Y)
                {
                    skoor += 10;

                    uss.Kasva();

                    toit.LooUusToit();

                    Heliefektid.MängiSöömist();

                    if (skoor % 50 == 0 &&
                        seaded.KiirusMS > 30)
                    {
                        seaded.KiirusMS -= 10;
                    }
                }

                Thread.Sleep(seaded.KiirusMS);
            }

            Console.Clear();

            Console.WriteLine("MÄNG LÄBI!");
            Console.WriteLine($"Sinu skoor: {skoor}");
            Console.WriteLine();

            Console.Write("Sisesta nimi: ");

            string nimi = Console.ReadLine();

            Edetabel.Salvesta(nimi, skoor);

            Edetabel.KuvaEdetabel();

            Console.ReadKey();
        }
    }
}