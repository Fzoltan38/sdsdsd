// ======================================================================
// 14. feladat – Évszak a hónap számából – MEGOLDÁS
// Nehézség: ★★☆☆ | Téma: if – else if, && és || operátorok
// ----------------------------------------------------------------------
// FELADAT:
//   Kérj be egy hónapot (1–12), és írd ki az évszakot: tél (12, 1, 2), tavasz (3–5), nyár (6–8), ősz (9–11).
//   Más számra: Nincs ilyen hónap.
//
// PÉLDA FUTÁS:
//   Hónap: 7
//   Nyár
//
// A megoldás a gondolatmenetet követő kommentekkel készült. Más helyes megoldás is lehet!
// Használat: új Console App projekt (.NET, "Do not use top-level statements"), ez a fájl a Program.cs.
// ======================================================================
namespace Feladat14
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int ho;

            Console.Write("Hónap: ");
            ho = Convert.ToInt32(Console.ReadLine());

            if (ho == 12 || ho == 1 || ho == 2) // || : elég, ha az egyik feltétel igaz
            {
                Console.WriteLine("Tél");
            }
            else if (ho >= 3 && ho <= 5) // && : mindkét feltételnek igaznak kell lennie
            {
                Console.WriteLine("Tavasz");
            }
            else if (ho >= 6 && ho <= 8)
            {
                Console.WriteLine("Nyár");
            }
            else if (ho >= 9 && ho <= 11)
            {
                Console.WriteLine("Ősz");
            }
            else
            {
                Console.WriteLine("Nincs ilyen hónap");
            }
        }
    }
}
