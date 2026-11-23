// ======================================================================
// 8. feladat – Páros vagy páratlan? – MEGOLDÁS
// Nehézség: ★★☆☆ | Téma: if – else, % (osztási maradék), ==
// ----------------------------------------------------------------------
// FELADAT:
//   Kérj be egy egész számot, és írd ki, hogy páros vagy páratlan.
//
// PÉLDA FUTÁS:
//   Kérek egy számot: 7
//   Páratlan szám
//
// A megoldás a gondolatmenetet követő kommentekkel készült. Más helyes megoldás is lehet!
// Használat: új Console App projekt (.NET, "Do not use top-level statements"), ez a fájl a Program.cs.
// ======================================================================
namespace Feladat08
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int szam;

            Console.Write("Kérek egy számot: ");
            szam = Convert.ToInt32(Console.ReadLine());

            if (szam % 2 == 0) // az osztási maradék 0 → páros
            {
                Console.WriteLine("Páros szám");
            }
            else // minden más esetben páratlan
            {
                Console.WriteLine("Páratlan szám");
            }
        }
    }
}
