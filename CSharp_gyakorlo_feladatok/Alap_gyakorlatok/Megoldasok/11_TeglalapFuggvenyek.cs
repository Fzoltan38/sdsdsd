// ======================================================================
// 11. feladat – Téglalap függvényekkel – MEGOLDÁS
// Nehézség: ★★☆ | Téma: függvény, paraméterek, return
// ----------------------------------------------------------------------
// FELADAT:
//   Írj egy Terulet(int a, int b) és egy Kerulet(int a, int b) függvényt.
//   A Main-ben kérd be a téglalap két oldalát, és írd ki a területet és a kerületet.
//
// PÉLDA FUTÁS:
//   a oldal: 3
//   b oldal: 5
//   Terület: 15
//   Kerület: 16
//
// Más helyes megoldás is lehet!
// Használat: új Console App projekt (.NET, "Do not use top-level statements"), ez a fájl a Program.cs.
// ======================================================================
namespace Alap11
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("a oldal: ");
            int a = Convert.ToInt32(Console.ReadLine());
            Console.Write("b oldal: ");
            int b = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine($"Terület: {Terulet(a, b)}");
            Console.WriteLine($"Kerület: {Kerulet(a, b)}");
        }

        static int Terulet(int a, int b)
        {
            return a * b;
        }

        static int Kerulet(int a, int b)
        {
            return 2 * (a + b);
        }
    }
}
