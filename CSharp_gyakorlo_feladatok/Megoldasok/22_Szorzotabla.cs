// ======================================================================
// 22. feladat – Szorzótábla – MEGOLDÁS
// Nehézség: ★★☆☆ | Téma: for ciklus, ciklusváltozó használata a kiírásban
// ----------------------------------------------------------------------
// FELADAT:
//   Kérj be egy számot, és írd ki a szorzótábláját 1-től 10-ig.
//
// PÉLDA FUTÁS:
//   Melyik szám szorzótáblája? 7
//   7 x 1 = 7
//   7 x 2 = 14
//   ...
//   7 x 10 = 70
//
// A megoldás a gondolatmenetet követő kommentekkel készült. Más helyes megoldás is lehet!
// Használat: új Console App projekt (.NET, "Do not use top-level statements"), ez a fájl a Program.cs.
// ======================================================================
namespace Feladat22
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int szam;

            Console.Write("Melyik szám szorzótáblája? ");
            szam = Convert.ToInt32(Console.ReadLine());

            for (int i = 1; i <= 10; i++) // az i a szorzó: 1, 2, … 10
            {
                Console.WriteLine($"{szam} x {i} = {szam * i}");
            }
        }
    }
}
