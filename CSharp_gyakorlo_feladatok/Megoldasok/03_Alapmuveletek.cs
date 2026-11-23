// ======================================================================
// 3. feladat – Négy alapművelet – MEGOLDÁS
// Nehézség: ★☆☆☆ | Téma: int, double, osztás, maradék (%)
// ----------------------------------------------------------------------
// FELADAT:
//   Kérj be két egész számot (a másodikra tegyük fel, hogy nem 0), és írd ki az összegüket, különbségüket,
//   szorzatukat, hányadosukat (tizedes törttel) és az osztási maradékot.
//
// PÉLDA FUTÁS:
//   a = 7, b = 2
//   7 + 2 = 9
//   7 - 2 = 5
//   7 * 2 = 14
//   7 / 2 = 3,5
//   7 % 2 = 1
//
// A megoldás a gondolatmenetet követő kommentekkel készült. Más helyes megoldás is lehet!
// Használat: új Console App projekt (.NET, "Do not use top-level statements"), ez a fájl a Program.cs.
// ======================================================================
namespace Feladat03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int a;
            int b;

            Console.Write("a = ");
            a = Convert.ToInt32(Console.ReadLine());
            Console.Write("b = ");
            b = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine($"{a} + {b} = {a + b}");
            Console.WriteLine($"{a} - {b} = {a - b}");
            Console.WriteLine($"{a} * {b} = {a * b}");
            // int / int egész osztás lenne; a (double) átalakítás miatt az osztás tizedes törtet ad
            double hanyados = (double)a / b;
            Console.WriteLine($"{a} / {b} = {hanyados}");
            Console.WriteLine($"{a} % {b} = {a % b}"); // % = osztási maradék
        }
    }
}
