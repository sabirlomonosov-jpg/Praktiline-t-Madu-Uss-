using System;

namespace SnakeGame
{
    public class Toit
    {
        private Random rnd = new Random();

        private int laius;
        private int kõrgus;

        public Punkt Asukoht { get; private set; }

        public Toit(int laius, int kõrgus)
        {
            this.laius = laius;
            this.kõrgus = kõrgus;

            LooUusToit();
        }

        public void LooUusToit()
        {
            int x = rnd.Next(2, laius - 2);
            int y = rnd.Next(2, kõrgus - 2);

            Asukoht = new Punkt(x, y, '@');
            Asukoht.Joonista();
        }
    }
}