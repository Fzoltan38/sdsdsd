// ======================================================================
// 31. feladat – Beolvasás és fordított kiírás – MEGOLDÁS
// Nehézség: ★★☆☆ | Téma: int[] tömb, for ciklus, indexelés
// ----------------------------------------------------------------------
// FELADAT:
//   Kérj be 5 egész számot egy int[] tömbbe, majd írd ki őket fordított sorrendben, egy sorban, szóközzel elválasztva.
//
// PÉLDA FUTÁS:
//   1. szám: 4
//   2. szám: 8
//   3. szám: 15
//   4. szám: 16
//   5. szám: 23
//   Fordított sorrendben: 23 16 15 8 4
//
// A megoldás a gondolatmenetet követő kommentekkel készült. Más helyes megoldás is lehet!
// Használat: új Console App projekt (.NET, "Do not use top-level statements"), ez a fájl a Program.cs.
// ======================================================================
namespace Feladat31
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] tomb = new int[5]; // 5 elemű egész tömb, az elemei kezdetben 0-k

            for (int i = 0; i < tomb.Length; i++) // az indexek 0-tól Length - 1-ig mennek
            {
                Console.Write($"{i + 1}. szám: "); // a felhasználónak 1-től számolunk, a tömb indexe viszont 0-tól indul
                tomb[i] = Convert.ToInt32(Console.ReadLine()); // a beolvasott szám közvetlenül az i. helyre kerül
            }

            Console.Write("Fordított sorrendben:");
            for (int i = tomb.Length - 1; i >= 0; i--) // hátulról indulunk: az utolsó elem indexe Length - 1
            {
                Console.Write($" {tomb[i]}"); // minden szám elé egy szóköz kerül, így nem lesz a végén felesleges
            }
            Console.WriteLine(); // sortörés a kiírás végén
        }
    }
}
