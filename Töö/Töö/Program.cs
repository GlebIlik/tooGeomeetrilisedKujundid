namespace Töö
{
    internal class Program
    {
        static void Püramiid()
        {
            Console.WriteLine("Sisesta püramiidi suurus!");
            int i, j, kõrgus;
            kõrgus = Convert.ToInt32(Console.ReadLine());

            for (i = 0; i <= kõrgus; i++)
            {
                for (j = 1; j <= kõrgus - i; j++)
                {
                    Console.Write(" ");
                }
                for (j = 1; j <= 2 * i - 1; j++)
                {
                    Console.Write("*");
                }
                Console.Write("\n");

            }
            //ümbermõõt
            Console.WriteLine("");

            //pindala
        }
        static void Ristkülik()
        {
            int laius, kõrgus;
            Console.WriteLine("Sisesta ristküliku kõrguse!");
            kõrgus = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Sisesta ristküliku laiuse!");
            laius = Convert.ToInt32(Console.ReadLine());

            for (int i = 0; i < kõrgus; i++)
            {
                for (int j = 0; j < laius; j++)
                {
                    Console.Write("* ");
                }
                Console.Write("\n");
            }

            //Pindala
            Console.WriteLine("Ristküliku pindala on " + kõrgus * laius);

            //Ümbermõõt
            Console.WriteLine("Ristküliku ümbermõõt on " + 2*(kõrgus+laius));
        }
        static void Ruut()
        {
            int laius;
            Console.WriteLine("Sisesta ruudu suuruse!");
            laius = Convert.ToInt32(Console.ReadLine());

            for (int i = 0; i < laius; i++)
            {
                for (int j = 0; j < laius; j++)
                {
                    Console.Write("* ");
                }
                Console.Write("\n");
            }
            //Pindala
            Console.WriteLine("Ruudu pindala on " + laius * laius);

            //Ümbermõõt
            Console.WriteLine("Ruudu ümbermõõt on " + 4 * laius);
        }



        static void Main(string[] args)
        {
            Console.WriteLine("Kirjuta mis kujundi soovid näha!");
            Console.WriteLine("On võimalik teha püramiidi, ristküliku, ruud ja trapetsi");
            string input = Console.ReadLine();
            if (input == "Püramiid")
            {
                Püramiid();
            }
            else if (input == "Ristkülik")
            {
                Ristkülik();
            }
            else if (input == "Ruut")
            {
                Ruut();
            }
            else if (input == "Trapets")
            {
                //Trapets();
            }
            else
            {
                Console.WriteLine("Midagi läks valesti, proovi kirjutada kujundi nimetus " +
                    "nimetavas käändes ja suure algustähega!");
            }
        }
    }
}
