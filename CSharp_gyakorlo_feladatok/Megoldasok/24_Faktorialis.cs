// ======================================================================
// 24. feladat – Faktoriális – MEGOLDÁS
// Nehézség: ★★★☆ | Téma: for ciklus, szorzó változó, long típus
// ----------------------------------------------------------------------
// FELADAT:
//   Kérj be egy egész számot 0 és 20 között, és írd ki a faktoriálisát (n! = 1 * 2 * … * n; 0! = 1).
//   Más számra írd ki: Csak 0 és 20 közötti szám adható meg.
//
// PÉLDA FUTÁS:
//   n = 5
//   5! = 120
//
// A megoldás a gondolatmenetet követő kommentekkel készült. Más helyes megoldás is lehet!
// Használat: új Console App projekt (.NET, "Do not use top-level statements"), ez a fájl a Program.cs.
// ======================================================================
namespace Feladat24
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int n;

            Console.Write("n = ");
            n = Convert.ToInt32(Console.ReadLine());

            if (n < 0 || n > 20) // 20!-nál nagyobb szám már a long-ba sem fér
            {
                Console.WriteLine("Csak 0 és 20 közötti szám adható meg");
            }
            else
            {
                long szorzat = 1; // a szorzás semleges eleme az 1 (a 0 mindent kinullázna)
                for (int i = 2; i <= n; i++)
                {
                    szorzat = szorzat * i; // minden körben beszorozzuk az aktuális számmal
                }
                Console.WriteLine($"{n}! = {szorzat}");
            }
        }
    }
}
