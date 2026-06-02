using System.Collections.Generic;
using System.Linq;

namespace SnakeGame
{
    public class Uss
    {
        private List<Punkt> keha = new List<Punkt>();

        public Suund PraeguneSuund { get; set; }

        public Uss(int x, int y, int pikkus)
        {
            PraeguneSuund = Suund.Paremale;

            for (int i = 0; i < pikkus; i++)
            {
                Punkt p = new Punkt(x - i, y, '*');

                keha.Add(p);
                p.Joonista();
            }
        }

        public void Liigu()
        {
            Punkt pea = keha.First();

            Punkt uusPea = new Punkt(pea.X, pea.Y, '*');

            switch (PraeguneSuund)
            {
                case Suund.Paremale:
                    uusPea.X++;
                    break;

                case Suund.Vasakule:
                    uusPea.X--;
                    break;

                case Suund.Üles:
                    uusPea.Y--;
                    break;

                case Suund.Alla:
                    uusPea.Y++;
                    break;
            }

            keha.Insert(0, uusPea);
            uusPea.Joonista();

            Punkt saba = keha.Last();

            saba.Kustuta();
            keha.Remove(saba);
        }

        public Punkt HangiPea()
        {
            return keha.First();
        }

        public void Kasva()
        {
            keha.Add(new Punkt(
                keha.Last().X,
                keha.Last().Y,
                '*'));
        }

        public bool KontrolliEnnast()
        {
            Punkt pea = keha.First();

            return keha.Skip(1)
                .Any(x => x.X == pea.X &&
                          x.Y == pea.Y);
        }
    }
}