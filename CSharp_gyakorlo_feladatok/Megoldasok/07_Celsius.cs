// ======================================================================
// 7. feladat – Celsius → Fahrenheit – MEGOLDÁS
// Nehézség: ★☆☆☆ | Téma: int, double, képlet
// ----------------------------------------------------------------------
// FELADAT:
//   Kérj be egy hőmérsékletet Celsius-fokban (egész szám), és írd ki Fahrenheit-fokban.
//   Képlet: F = C * 9 / 5 + 32.
//
// PÉLDA FUTÁS:
//   Celsius: 100
//   Fahrenheit: 212
//
// A megoldás a gondolatmenetet követő kommentekkel készült. Más helyes megoldás is lehet!
// Használat: új Console App projekt (.NET, "Do not use top-level statements"), ez a fájl a Program.cs.
// ======================================================================
namespace Feladat07
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int celsius;

            Console.Write("Celsius: ");
            celsius = Convert.ToInt32(Console.ReadLine());

            double fahrenheit = celsius * 9.0 / 5 + 32; // a 9.0 miatt nem egész osztás történik
            Console.WriteLine($"Fahrenheit: {fahrenheit}");
        }
    }
}
