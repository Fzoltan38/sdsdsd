// ======================================================================
// 23. feladat – Összeg 1-től n-ig – MEGOLDÁS
// Nehézség: ★★★☆ | Téma: for ciklus, összegző (akkumulátor) változó
// ----------------------------------------------------------------------
// FELADAT:
//   Kérj be egy pozitív egész számot (n), és számold ki az 1 + 2 + … + n összeget.
//
// PÉLDA FUTÁS:
//   n = 10
//   Az összeg: 55
//
// A megoldás a gondolatmenetet követő kommentekkel készült. Más helyes megoldás is lehet!
// Használat: új Console App projekt (.NET, "Do not use top-level statements"), ez a fájl a Program.cs.
// ======================================================================
namespace Feladat23
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int n;

            Console.Write("n = ");
            n = Convert.ToInt32(Console.ReadLine());

            int osszeg = 0; // az összegző változó 0-ról indul
            for (int i = 1; i <= n; i++)
            {
                osszeg = osszeg + i; // minden körben hozzáadjuk az aktuális számot
            }

            Console.WriteLine($"Az összeg: {osszeg}");
        }
    }
}
