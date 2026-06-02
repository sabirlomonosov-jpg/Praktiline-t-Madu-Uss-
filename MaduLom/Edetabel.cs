using System;
using System.IO;
using System.Linq;

namespace SnakeGame
{
    public static class Edetabel
    {
        private static string failiTee = "skoorid.txt";

        public static void Salvesta(string nimi, int skoor)
        {
            File.AppendAllLines(failiTee,
                new[] { $"{nimi};{skoor}" });
        }

        public static void KuvaEdetabel()
        {
            if (!File.Exists(failiTee))
                return;

            var tulemused = File.ReadAllLines(failiTee)
                .Select(r => r.Split(';'))
                .Select(r => new
                {
                    Nimi = r[0],
                    Punktid = int.Parse(r[1])
                })
                .OrderByDescending(x => x.Punktid)
                .Take(5);

            Console.Clear();

            Console.WriteLine("===== TOP 5 =====");
            Console.WriteLine();

            foreach (var t in tulemused)
            {
                Console.WriteLine($"{t.Nimi} - {t.Punktid}");
            }
        }
    }
}