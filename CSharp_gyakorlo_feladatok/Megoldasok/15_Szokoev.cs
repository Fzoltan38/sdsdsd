// ======================================================================
// 15. feladat – Szökőév – MEGOLDÁS
// Nehézség: ★★☆☆ | Téma: összetett feltétel: &&, ||, %
// ----------------------------------------------------------------------
// FELADAT:
//   Kérj be egy évszámot, és döntsd el, hogy szökőév-e.
//   Szabály: szökőév, ha osztható 4-gyel, de nem osztható 100-zal; kivéve, ha osztható 400-zal is.
//
// PÉLDA FUTÁS:
//   Évszám: 2024
//   Szökőév
//
//   Évszám: 1900
//   Nem szökőév
//
// A megoldás a gondolatmenetet követő kommentekkel készült. Más helyes megoldás is lehet!
// Használat: új Console App projekt (.NET, "Do not use top-level statements"), ez a fájl a Program.cs.
// ======================================================================
namespace Feladat15
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int ev;

            Console.Write("Évszám: ");
            ev = Convert.ToInt32(Console.ReadLine());

            // a zárójelezés számít: az && előbb értékelődik ki, mint a ||
            if ((ev % 4 == 0 && ev % 100 != 0) || ev % 400 == 0)
            {
                Console.WriteLine("Szökőév");
            }
            else
            {
                Console.WriteLine("Nem szökőév");
            }
        }
    }
}
