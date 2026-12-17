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
                Console.WriteLine();
            }
            int alus = 2 * kõrgus - 1;
            Console.WriteLine("Ristküliku ümbermõõt on " + 2 * kõrgus + alus);
        }
        static void Ristkülik()
        {
            int laius, kõrgus;
            Console.WriteLine("Sisesta ristküliku kõrgus!");
            kõrgus = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Sisesta ristküliku laius!");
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
            Console.WriteLine("Sisesta ruudu suurus!");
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
        static void Trapets()
        {
            int a, b, c, d;
            Console.WriteLine("Sisesta trapeti a külg!");
            a = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Sisesta trapeti b külg!");
            b = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Sisesta trapeti c külg!");
            c = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Sisesta trapeti d külg!");
            d = Convert.ToInt32(Console.ReadLine());

            int ümbermõõt = a + b + c + d;
            int pindala = (a+c)*b;

            //Pindala
            Console.WriteLine("Ruudu pindala on " + pindala);

            //Ümbermõõt
            Console.WriteLine("Ruudu ümbermõõt on " + ümbermõõt);

        }


        static void Main(string[] args)
        {
            Console.WriteLine("Kirjuta mis kujundi soovid näha!");
            Console.WriteLine("On võimalik teha püramiidi, ristküliku, ruud ja trapetsi");
            string input = Console.ReadLine();
            if (input == "Puramiid")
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
                Trapets();
            }
            else
            {
                Console.WriteLine("Midagi läks valesti, proovi kirjutada kujundi nimetus " +
                    "nimetavas käändes ja suure algustähega!");
            }
        }
    }
}
