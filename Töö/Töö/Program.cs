namespace Töö
{
    internal class Program
    {
        static void Püramiid()
        {
            Console.WriteLine("Sisesta püramiidi suurus!");
            int i, j, n;
            n = Convert.ToInt32(Console.ReadLine());

            for (i = 0; i <= n; i++)
            {
                for (j = 1; j <= n - i; j++)
                {
                    Console.Write(" ");
                }
                for (j = 1; j <= 2 * i - 1; j++)
                {
                    Console.Write("*");
                }
                Console.Write("\n");

            }
        }
        static void Ristkülik()
        {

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
