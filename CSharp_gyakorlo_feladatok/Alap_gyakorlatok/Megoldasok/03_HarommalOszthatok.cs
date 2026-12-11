// ======================================================================
// 3. feladat – Hárommal osztható számok – MEGOLDÁS
// Nehézség: ★☆☆ | Téma: for ciklus, if, számlálás
// ----------------------------------------------------------------------
// FELADAT:
//   Írd ki 1-től 30-ig a 3-mal osztható számokat egy sorba,
//   majd írd ki, hogy hány ilyen szám volt.
//
// PÉLDA FUTÁS:
//   3 6 9 12 15 18 21 24 27 30
//   Darabszám: 10
//
// Más helyes megoldás is lehet!
// Használat: új Console App projekt (.NET, "Do not use top-level statements"), ez a fájl a Program.cs.
// ======================================================================
namespace Alap03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int db = 0; // itt számoljuk a találatokat

            for (int i = 1; i <= 30; i++)
            {
                if (i % 3 == 0)
                {
                    Console.Write(i + " ");
                    db++;
                }
            }

            Console.WriteLine(); // sortörés
            Console.WriteLine($"Darabszám: {db}");
        }
    }
}
