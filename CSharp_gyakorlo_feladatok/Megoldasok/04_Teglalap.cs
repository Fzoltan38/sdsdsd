// ======================================================================
// 4. feladat – Téglalap kerülete és területe – MEGOLDÁS
// Nehézség: ★☆☆☆ | Téma: int, kifejezések
// ----------------------------------------------------------------------
// FELADAT:
//   Kérd be egy téglalap két oldalának hosszát (egész számok), és írd ki a kerületét és a területét.
//
// PÉLDA FUTÁS:
//   a oldal: 5
//   b oldal: 3
//   Kerület: 16
//   Terület: 15
//
// A megoldás a gondolatmenetet követő kommentekkel készült. Más helyes megoldás is lehet!
// Használat: új Console App projekt (.NET, "Do not use top-level statements"), ez a fájl a Program.cs.
// ======================================================================
namespace Feladat04
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int a; // az egyik oldal
            int b; // a másik oldal

            Console.Write("a oldal: ");
            a = Convert.ToInt32(Console.ReadLine());
            Console.Write("b oldal: ");
            b = Convert.ToInt32(Console.ReadLine());

            int kerulet = 2 * (a + b); // a zárójel miatt előbb az összeg készül el
            int terulet = a * b;

            Console.WriteLine($"Kerület: {kerulet}");
            Console.WriteLine($"Terület: {terulet}");
        }
    }
}
