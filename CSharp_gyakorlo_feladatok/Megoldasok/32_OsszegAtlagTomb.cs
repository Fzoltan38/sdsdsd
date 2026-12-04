// ======================================================================
// 32. feladat – Összeg és átlag – MEGOLDÁS
// Nehézség: ★★☆☆ | Téma: Random, tömb feltöltése, összegző változó, átlag
// ----------------------------------------------------------------------
// FELADAT:
//   Hozz létre egy 10 elemű int[] tömböt, és töltsd fel véletlen számokkal (1 és 50 között).
//   Írd ki az elemeket, az összegüket és az átlagukat (két tizedesre kerekítve).
//
// PÉLDA FUTÁS:
//   (a számok véletlenek, ezért a te futásod eltérhet)
//   Elemek: 12, 7, 41, 33, 18, 5, 29, 44, 20, 11
//   Összeg: 220
//   Átlag: 22
//
// A megoldás a gondolatmenetet követő kommentekkel készült. Más helyes megoldás is lehet!
// Használat: új Console App projekt (.NET, "Do not use top-level statements"), ez a fájl a Program.cs.
// ======================================================================
namespace Feladat32
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Random rnd = new Random(); // véletlenszám-generátor
            int[] tomb = new int[10];
            int osszeg = 0; // összegző változó, 0-ról indul

            for (int i = 0; i < tomb.Length; i++)
            {
                tomb[i] = rnd.Next(1, 51); // 1 és 50 közötti szám (az 51 már nem szerepel)
                osszeg += tomb[i]; // feltöltés közben azonnal hozzáadjuk az összeghez
            }

            Console.WriteLine("Elemek: " + string.Join(", ", tomb)); // a teljes tömb egy sorban
            Console.WriteLine($"Összeg: {osszeg}");

            double atlag = (double)osszeg / tomb.Length; // a (double) miatt tizedes törtet kapunk, nem egész osztást
            Console.WriteLine($"Átlag: {Math.Round(atlag, 2)}"); // két tizedesre kerekítünk
        }
    }
}
