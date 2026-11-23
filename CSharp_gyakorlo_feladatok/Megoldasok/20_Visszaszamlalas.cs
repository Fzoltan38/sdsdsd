// ======================================================================
// 20. feladat – Visszaszámlálás – MEGOLDÁS
// Nehézség: ★★☆☆ | Téma: for ciklus visszafelé (i--)
// ----------------------------------------------------------------------
// FELADAT:
//   Számolj vissza 10-től 1-ig, majd írd ki: Indulás!
//
// PÉLDA FUTÁS:
//   10 9 8 7 6 5 4 3 2 1 Indulás!
//
// A megoldás a gondolatmenetet követő kommentekkel készült. Más helyes megoldás is lehet!
// Használat: új Console App projekt (.NET, "Do not use top-level statements"), ez a fájl a Program.cs.
// ======================================================================
namespace Feladat20
{
    internal class Program
    {
        static void Main(string[] args)
        {
            for (int i = 10; i >= 1; i--) // visszafelé: i csökken, a feltétel a kisebb határt vizsgálja
            {
                Console.Write(i + " ");
            }
            Console.WriteLine("Indulás!");
        }
    }
}
