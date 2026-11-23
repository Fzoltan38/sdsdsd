// ======================================================================
// 6. feladat – Átlag három jegyből – MEGOLDÁS
// Nehézség: ★☆☆☆ | Téma: double, osztás tizedes törttel, Math.Round
// ----------------------------------------------------------------------
// FELADAT:
//   Kérj be három jegyet (1–5), és írd ki az átlagukat két tizedesre kerekítve.
//
// PÉLDA FUTÁS:
//   1. jegy: 5
//   2. jegy: 4
//   3. jegy: 4
//   Az átlag: 4,33
//
// A megoldás a gondolatmenetet követő kommentekkel készült. Más helyes megoldás is lehet!
// Használat: új Console App projekt (.NET, "Do not use top-level statements"), ez a fájl a Program.cs.
// ======================================================================
namespace Feladat06
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int j1; // első jegy
            int j2;
            int j3;

            Console.Write("1. jegy: ");
            j1 = Convert.ToInt32(Console.ReadLine());
            Console.Write("2. jegy: ");
            j2 = Convert.ToInt32(Console.ReadLine());
            Console.Write("3. jegy: ");
            j3 = Convert.ToInt32(Console.ReadLine());

            double atlag = (j1 + j2 + j3) / 3.0; // a 3.0 miatt tizedes tört az eredmény (3-mal egész osztás lenne)
            Console.WriteLine($"Az átlag: {Math.Round(atlag, 2)}"); // két tizedesre kerekítve
        }
    }
}
