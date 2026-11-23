// ======================================================================
// 11. feladat – Három szám közül a legnagyobb – MEGOLDÁS
// Nehézség: ★★☆☆ | Téma: if, változó értékének cseréje
// ----------------------------------------------------------------------
// FELADAT:
//   Kérj be három egész számot, és írd ki a legnagyobbat.
//
// PÉLDA FUTÁS:
//   Számok: 4, 19, 7
//   A legnagyobb: 19
//
// A megoldás a gondolatmenetet követő kommentekkel készült. Más helyes megoldás is lehet!
// Használat: új Console App projekt (.NET, "Do not use top-level statements"), ez a fájl a Program.cs.
// ======================================================================
namespace Feladat11
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int a;
            int b;
            int c;

            Console.Write("a = ");
            a = Convert.ToInt32(Console.ReadLine());
            Console.Write("b = ");
            b = Convert.ToInt32(Console.ReadLine());
            Console.Write("c = ");
            c = Convert.ToInt32(Console.ReadLine());

            int legnagyobb = a; // kezdetben az első szám a "legnagyobb"
            if (b > legnagyobb)
            {
                legnagyobb = b; // a b nagyobb, ő lett a legnagyobb
            }
            if (c > legnagyobb)
            {
                legnagyobb = c; // a c még nagyobb
            }

            Console.WriteLine($"A legnagyobb: {legnagyobb}");
        }
    }
}
