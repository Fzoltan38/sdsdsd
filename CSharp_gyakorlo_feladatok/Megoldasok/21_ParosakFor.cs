// ======================================================================
// 21. feladat – Páros számok for ciklussal – MEGOLDÁS
// Nehézség: ★★☆☆ | Téma: for ciklus, léptetés kettesével
// ----------------------------------------------------------------------
// FELADAT:
//   Írd ki a páros számokat 2-től 20-ig for ciklussal úgy, hogy a ciklusváltozó kettesével lépjen.
//
// PÉLDA FUTÁS:
//   2 4 6 8 10 12 14 16 18 20
//
// A megoldás a gondolatmenetet követő kommentekkel készült. Más helyes megoldás is lehet!
// Használat: új Console App projekt (.NET, "Do not use top-level statements"), ez a fájl a Program.cs.
// ======================================================================
namespace Feladat21
{
    internal class Program
    {
        static void Main(string[] args)
        {
            for (int i = 2; i <= 20; i = i + 2) // kettesével lépünk, így csak páros számokat kapunk
            {
                Console.Write(i + " ");
            }
            Console.WriteLine();
        }
    }
}
