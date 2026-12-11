// ======================================================================
// 4. feladat – Összeadás nulláig – MEGOLDÁS
// Nehézség: ★★☆ | Téma: while ciklus, összegzés
// ----------------------------------------------------------------------
// FELADAT:
//   Kérj be egész számokat addig, amíg a felhasználó 0-t nem ír be.
//   Végül írd ki a beírt számok összegét.
//
// PÉLDA FUTÁS:
//   Szám (0 = vége): 5
//   Szám (0 = vége): 8
//   Szám (0 = vége): 2
//   Szám (0 = vége): 0
//   Összeg: 15
//
// Más helyes megoldás is lehet!
// Használat: új Console App projekt (.NET, "Do not use top-level statements"), ez a fájl a Program.cs.
// ======================================================================
namespace Alap04
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int osszeg = 0;

            Console.Write("Szám (0 = vége): ");
            int szam = Convert.ToInt32(Console.ReadLine());

            while (szam != 0)
            {
                osszeg += szam;

                Console.Write("Szám (0 = vége): ");
                szam = Convert.ToInt32(Console.ReadLine()); // következő szám
            }

            Console.WriteLine($"Összeg: {osszeg}");
        }
    }
}
