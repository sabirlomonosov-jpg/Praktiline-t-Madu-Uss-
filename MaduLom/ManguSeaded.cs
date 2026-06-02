namespace SnakeGame
{
    public class ManguSeaded
    {
        public int Laius { get; set; }
        public int Kõrgus { get; set; }
        public int KiirusMS { get; set; }

        public ManguSeaded(int tase)
        {
            switch (tase)
            {
                case 1:
                    Laius = 40;
                    Kõrgus = 20;
                    KiirusMS = 200;
                    break;

                case 2:
                    Laius = 30;
                    Kõrgus = 15;
                    KiirusMS = 120;
                    break;

                case 3:
                    Laius = 20;
                    Kõrgus = 10;
                    KiirusMS = 70;
                    break;

                default:
                    Laius = 40;
                    Kõrgus = 20;
                    KiirusMS = 150;
                    break;
            }
        }
    }
}