// ======================================================================
// 19. feladat – Számolás 1-től 10-ig – MEGOLDÁS
// Nehézség: ★★☆☆ | Téma: for ciklus
// ----------------------------------------------------------------------
// FELADAT:
//   Írd ki a számokat 1-től 10-ig egymás mellé, szóközzel elválasztva, for ciklussal.
//
// PÉLDA FUTÁS:
//   1 2 3 4 5 6 7 8 9 10
//
// A megoldás a gondolatmenetet követő kommentekkel készült. Más helyes megoldás is lehet!
// Használat: új Console App projekt (.NET, "Do not use top-level statements"), ez a fájl a Program.cs.
// ======================================================================
namespace Feladat19
{
    internal class Program
    {
        static void Main(string[] args)
        {
            for (int i = 1; i <= 10; i++) // kezdőérték: 1; amíg i <= 10; minden kör végén i nő eggyel
            {
                Console.Write(i + " "); // aktuális szám + szóköz, sortörés nélkül
            }
            Console.WriteLine(); // a végén egy sortörés
        }
    }
}
