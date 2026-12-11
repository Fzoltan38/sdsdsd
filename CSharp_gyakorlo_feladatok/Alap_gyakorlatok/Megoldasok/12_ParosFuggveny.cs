// ======================================================================
// 12. feladat – Páros-e? – MEGOLDÁS
// Nehézség: ★★☆ | Téma: bool függvény, for ciklus
// ----------------------------------------------------------------------
// FELADAT:
//   Írj egy ParosE(int szam) függvényt, amely igazat (true) ad vissza, ha a szám páros.
//   A Main-ben írd ki 1-től 10-ig minden számról, hogy páros vagy páratlan.
//
// PÉLDA FUTÁS:
//   1 - páratlan
//   2 - páros
//   3 - páratlan
//   ...
//   10 - páros
//
// Más helyes megoldás is lehet!
// Használat: új Console App projekt (.NET, "Do not use top-level statements"), ez a fájl a Program.cs.
// ======================================================================
namespace Alap12
{
    internal class Program
    {
        static void Main(string[] args)
        {
            for (int i = 1; i <= 10; i++)
            {
                if (ParosE(i))
                {
                    Console.WriteLine($"{i} - páros");
                }
                else
                {
                    Console.WriteLine($"{i} - páratlan");
                }
            }
        }

        static bool ParosE(int szam)
        {
            return szam % 2 == 0; // a feltétel eredménye már maga true vagy false
        }
    }
}
