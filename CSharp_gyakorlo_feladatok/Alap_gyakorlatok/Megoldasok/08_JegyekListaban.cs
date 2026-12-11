// ======================================================================
// 8. feladat – Jegyek listában – MEGOLDÁS
// Nehézség: ★★☆ | Téma: List<int>, foreach, összegzés, átlag
// ----------------------------------------------------------------------
// FELADAT:
//   Adott a jegyek listája: 5, 3, 4, 5, 2, 5.
//   Írd ki, hány darab ötös van benne, és mennyi a jegyek átlaga.
//
// PÉLDA FUTÁS:
//   Ötösök száma: 3
//   Átlag: 4
//
// Más helyes megoldás is lehet!
// Használat: új Console App projekt (.NET, "Do not use top-level statements"), ez a fájl a Program.cs.
// ======================================================================
namespace Alap08
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<int> jegyek = new List<int> { 5, 3, 4, 5, 2, 5 };

            int otosok = 0;
            int osszeg = 0;

            foreach (int jegy in jegyek)
            {
                osszeg += jegy;
                if (jegy == 5)
                {
                    otosok++;
                }
            }

            double atlag = (double)osszeg / jegyek.Count;

            Console.WriteLine($"Ötösök száma: {otosok}");
            Console.WriteLine($"Átlag: {Math.Round(atlag, 2)}");
        }
    }
}
