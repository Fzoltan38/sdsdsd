// ======================================================================
// 10. feladat – A nagyobb szám – MEGOLDÁS
// Nehézség: ★★☆☆ | Téma: if – else if – else, összehasonlítás
// ----------------------------------------------------------------------
// FELADAT:
//   Kérj be két egész számot, és írd ki, melyik a nagyobb. Ha egyenlők, azt is jelezd.
//
// PÉLDA FUTÁS:
//   Első szám: 8
//   Második szám: 12
//   A második szám a nagyobb
//
// A megoldás a gondolatmenetet követő kommentekkel készült. Más helyes megoldás is lehet!
// Használat: új Console App projekt (.NET, "Do not use top-level statements"), ez a fájl a Program.cs.
// ======================================================================
namespace Feladat10
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int a;
            int b;

            Console.Write("Első szám: ");
            a = Convert.ToInt32(Console.ReadLine());
            Console.Write("Második szám: ");
            b = Convert.ToInt32(Console.ReadLine());

            if (a > b)
            {
                Console.WriteLine("Az első szám a nagyobb");
            }
            else if (b > a)
            {
                Console.WriteLine("A második szám a nagyobb");
            }
            else // ha egyik sem nagyobb, akkor egyenlők
            {
                Console.WriteLine("A két szám egyenlő");
            }
        }
    }
}
