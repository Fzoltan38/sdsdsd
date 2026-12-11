// ======================================================================
// 2. feladat – Hőmérséklet-napló – MEGOLDÁS
// Nehézség: ★★☆ | Téma: tömbök, átlag, maximum indexe
// ----------------------------------------------------------------------
// FELADAT:
//   Adott a heti hőmérsékletek tömbje: { 18, 22, 25, 19, 21, 15, 20 }, és a napnevek tömbje.
//   Írd ki az átlagot, a legmelegebb nap nevét, és az átlagnál melegebb napokat.
//
//   ELJÁRÁSOK ÉS FÜGGVÉNYEK:
//     static double Atlag(int[] t)
//         függvény | kapja: a hőmérsékletek tömbje | visszaadja: az átlag
//     static int MaxIndex(int[] t)
//         függvény | kapja: a hőmérsékletek tömbje | visszaadja: a legnagyobb elem indexe
//     static void AtlagFelett(string[] napok, int[] t)
//         eljárás | kapja: a napnevek és a hőmérsékletek | nem ad vissza semmit
//
// PÉLDA FUTÁS:
//   Átlag: 20
//   Legmelegebb nap: Szerda (25 fok)
//   Átlag feletti napok:
//   Kedd: 22
//   Szerda: 25
//   Péntek: 21
//
// Más helyes megoldás is lehet!
// Használat: új Console App projekt (.NET, "Do not use top-level statements"), ez a fájl a Program.cs.
// ======================================================================
namespace Kozep02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] napok = { "Hétfő", "Kedd", "Szerda", "Csütörtök", "Péntek", "Szombat", "Vasárnap" };
            int[] fokok = { 18, 22, 25, 19, 21, 15, 20 };

            Console.WriteLine($"Átlag: {Math.Round(Atlag(fokok), 2)}");

            int max = MaxIndex(fokok);
            Console.WriteLine($"Legmelegebb nap: {napok[max]} ({fokok[max]} fok)");

            Console.WriteLine("Átlag feletti napok:");
            AtlagFelett(napok, fokok);
        }

        static double Atlag(int[] t)
        {
            int osszeg = 0;
            foreach (int elem in t)
            {
                osszeg += elem;
            }
            return (double)osszeg / t.Length;
        }

        static int MaxIndex(int[] t)
        {
            int max = 0; // az eddigi legnagyobb elem indexe
            for (int i = 1; i < t.Length; i++)
            {
                if (t[i] > t[max])
                {
                    max = i;
                }
            }
            return max;
        }

        static void AtlagFelett(string[] napok, int[] t)
        {
            double atlag = Atlag(t);
            for (int i = 0; i < t.Length; i++)
            {
                if (t[i] > atlag)
                {
                    Console.WriteLine($"{napok[i]}: {t[i]}");
                }
            }
        }
    }
}
