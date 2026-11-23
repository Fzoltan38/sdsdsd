// ======================================================================
// 1. feladat – Köszönés – MEGOLDÁS
// Nehézség: ★☆☆☆ | Téma: Console.WriteLine, Console.ReadLine, string, $ sztring-interpoláció
// ----------------------------------------------------------------------
// FELADAT:
//   Kérdezd meg a felhasználó nevét, majd köszöntsd név szerint.
//
// PÉLDA FUTÁS:
//   Hogy hívnak? Anna
//   Szia, Anna!
//
// A megoldás a gondolatmenetet követő kommentekkel készült. Más helyes megoldás is lehet!
// Használat: új Console App projekt (.NET, "Do not use top-level statements"), ez a fájl a Program.cs.
// ======================================================================
namespace Feladat01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string? nev; // a ? azt jelzi, hogy a ReadLine eredménye lehet null is (ezért nem jelez hibát a fordító)

            Console.Write("Hogy hívnak? "); // kérdés sortörés nélkül, hogy a név ugyanabba a sorba kerüljön
            nev = Console.ReadLine(); // beolvassuk a sort; szöveg, így nem kell átalakítani

            Console.WriteLine($"Szia, {nev}!"); // a $ után a {} közé írt változó értéke beépül a szövegbe
        }
    }
}
