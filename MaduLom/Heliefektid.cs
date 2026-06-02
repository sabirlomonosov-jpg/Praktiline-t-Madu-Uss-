using System;
using System.Threading.Tasks;

namespace SnakeGame
{
    public static class Heliefektid
    {
        public static void MängiSöömist()
        {
            Task.Run(() =>
            {
                Console.Beep(800, 100);
            });
        }

        public static void MängiKaotust()
        {
            Task.Run(() =>
            {
                Console.Beep(400, 200);
                Console.Beep(300, 200);
                Console.Beep(200, 400);
            });
        }
    }
}