// ======================================================================
// 26. feladat – Számjegyek összege – MEGOLDÁS
// Nehézség: ★★★☆ | Téma: while ciklus, % 10 és / 10
// ----------------------------------------------------------------------
// FELADAT:
//   Kérj be egy pozitív egész számot, és számold ki a számjegyeinek összegét (pl. 1234 → 1 + 2 + 3 + 4 = 10).
//
// PÉLDA FUTÁS:
//   Kérek egy számot: 1234
//   A számjegyek összege: 10
//
// A megoldás a gondolatmenetet követő kommentekkel készült. Más helyes megoldás is lehet!
// Használat: új Console App projekt (.NET, "Do not use top-level statements"), ez a fájl a Program.cs.
// ======================================================================
namespace Feladat26
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int szam;

            Console.Write("Kérek egy számot: ");
            szam = Convert.ToInt32(Console.ReadLine());

            int osszeg = 0; // itt gyűjtjük a számjegyeket
            while (szam > 0) // amíg van még számjegy
            {
                osszeg = osszeg + szam % 10; // az utolsó számjegy hozzáadása (1234 % 10 = 4)
                szam = szam / 10; // az utolsó számjegy levágása (egész osztás: 1234 / 10 = 123)
            }

            Console.WriteLine($"A számjegyek összege: {osszeg}");
        }
    }
}
