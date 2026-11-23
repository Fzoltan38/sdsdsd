// ======================================================================
// 12. feladat – Pontszám → jegy – MEGOLDÁS
// Nehézség: ★★☆☆ | Téma: if – else if tartományokkal, ||
// ----------------------------------------------------------------------
// FELADAT:
//   Kérj be egy dolgozat pontszámát (0–100), és írd ki a jegyet:
//   85-től jeles (5), 70-től jó (4), 55-től közepes (3), 40-től elégséges (2), alatta elégtelen (1).
//   Ha a pontszám nem 0 és 100 közötti, írd ki: Érvénytelen pontszám.
//
// PÉLDA FUTÁS:
//   Pontszám: 72
//   Jegy: 4 (jó)
//
// A megoldás a gondolatmenetet követő kommentekkel készült. Más helyes megoldás is lehet!
// Használat: új Console App projekt (.NET, "Do not use top-level statements"), ez a fájl a Program.cs.
// ======================================================================
namespace Feladat12
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int pont;

            Console.Write("Pontszám: ");
            pont = Convert.ToInt32(Console.ReadLine());

            if (pont < 0 || pont > 100) // vagy: bármelyik feltétel igaz → érvénytelen
            {
                Console.WriteLine("Érvénytelen pontszám");
            }
            else if (pont >= 85) // a fentről lefelé vizsgálat miatt ide már csak 0–100 közötti érték jut
            {
                Console.WriteLine("Jegy: 5 (jeles)");
            }
            else if (pont >= 70)
            {
                Console.WriteLine("Jegy: 4 (jó)");
            }
            else if (pont >= 55)
            {
                Console.WriteLine("Jegy: 3 (közepes)");
            }
            else if (pont >= 40)
            {
                Console.WriteLine("Jegy: 2 (elégséges)");
            }
            else
            {
                Console.WriteLine("Jegy: 1 (elégtelen)");
            }
        }
    }
}
