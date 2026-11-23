// ======================================================================
// 25. feladat – Az 5-tel osztható számok 100-ig – MEGOLDÁS
// Nehézség: ★★★☆ | Téma: while ciklus, léptetés a ciklusmagban
// ----------------------------------------------------------------------
// FELADAT:
//   Írd ki az 5-nek többszöröseit 5-től 100-ig while ciklussal.
//
// PÉLDA FUTÁS:
//   5 10 15 20 ... 100
//
// A megoldás a gondolatmenetet követő kommentekkel készült. Más helyes megoldás is lehet!
// Használat: új Console App projekt (.NET, "Do not use top-level statements"), ez a fájl a Program.cs.
// ======================================================================
namespace Feladat25
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int szam = 5; // kezdőérték

            while (szam <= 100) // a feltételt minden kör ELŐTT ellenőrzi
            {
                Console.Write(szam + " ");
                szam = szam + 5; // léptetés: enélkül a ciklus sosem állna le
            }
            Console.WriteLine();
        }
    }
}
