// ======================================================================
// 1. feladat – Milyen az idő? – MEGOLDÁS
// Nehézség: ★☆☆ | Téma: if – else if – else
// ----------------------------------------------------------------------
// FELADAT:
//   Kérd be a hőmérsékletet (egész szám).
//   Ha 0 foknál kisebb: "Fagy van!", ha 0 és 19 között van: "Hűvös idő.",
//   egyébként: "Meleg van!".
//
// PÉLDA FUTÁS:
//   Hőmérséklet: 12
//   Hűvös idő.
//
// Más helyes megoldás is lehet!
// Használat: új Console App projekt (.NET, "Do not use top-level statements"), ez a fájl a Program.cs.
// ======================================================================
namespace Alap01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Hőmérséklet: ");
            int fok = Convert.ToInt32(Console.ReadLine());

            if (fok < 0)
            {
                Console.WriteLine("Fagy van!");
            }
            else if (fok < 20) // ide már csak 0 vagy nagyobb érték juthat
            {
                Console.WriteLine("Hűvös idő.");
            }
            else
            {
                Console.WriteLine("Meleg van!");
            }
        }
    }
}
