// ======================================================================
// 2. feladat – Két szám összege – MEGOLDÁS
// Nehézség: ★☆☆☆ | Téma: Convert.ToInt32, int, műveletek
// ----------------------------------------------------------------------
// FELADAT:
//   Kérj be két egész számot, majd írd ki az összegüket.
//
// PÉLDA FUTÁS:
//   Kérem az első számot: 12
//   Kérem a második számot: 30
//   12 + 30 = 42
//
// A megoldás a gondolatmenetet követő kommentekkel készült. Más helyes megoldás is lehet!
// Használat: új Console App projekt (.NET, "Do not use top-level statements"), ez a fájl a Program.cs.
// ======================================================================
namespace Feladat02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int a; // első szám
            int b; // második szám

            Console.Write("Kérem az első számot: ");
            a = Convert.ToInt32(Console.ReadLine()); // szöveg → egész szám
            Console.Write("Kérem a második számot: ");
            b = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine($"{a} + {b} = {a + b}"); // a {} közé kifejezés is írható
        }
    }
}
