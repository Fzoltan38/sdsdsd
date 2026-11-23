// ======================================================================
// 9. feladat – Pozitív, negatív vagy nulla – MEGOLDÁS
// Nehézség: ★★☆☆ | Téma: if – else if – else
// ----------------------------------------------------------------------
// FELADAT:
//   Kérj be egy egész számot, és írd ki, hogy pozitív, negatív vagy nulla.
//
// PÉLDA FUTÁS:
//   Kérek egy számot: -4
//   Negatív
//
// A megoldás a gondolatmenetet követő kommentekkel készült. Más helyes megoldás is lehet!
// Használat: új Console App projekt (.NET, "Do not use top-level statements"), ez a fájl a Program.cs.
// ======================================================================
namespace Feladat09
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int szam;

            Console.Write("Kérek egy számot: ");
            szam = Convert.ToInt32(Console.ReadLine());

            if (szam > 0) // az első feltétel
            {
                Console.WriteLine("Pozitív");
            }
            else if (szam < 0) // ide csak akkor jut, ha az első feltétel hamis volt
            {
                Console.WriteLine("Negatív");
            }
            else // ami se pozitív, se negatív: a nulla
            {
                Console.WriteLine("Nulla");
            }
        }
    }
}
