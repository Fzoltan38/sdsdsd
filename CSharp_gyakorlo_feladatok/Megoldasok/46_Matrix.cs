// ======================================================================
// 46. feladat – Kétdimenziós tömb (mátrix) – MEGOLDÁS
// Nehézség: ★★★★ | Téma: int[,], GetLength, egymásba ágyazott for, eljárás és függvények mátrixszal
// ----------------------------------------------------------------------
// FELADAT:
//   Töltsd fel véletlen számokkal (1 és 9 között) egy 4×4-es int[,] mátrixot.
//   Írj egy static void MatrixKiir(int[,] m) eljárást, amely táblázatosan kiírja a mátrixot.
//   Írj egy static int FoatloOsszeg(int[,] m) és egy static int SorOsszeg(int[,] m, int sor) függvényt.
//   A Main-ben írd ki a mátrixot, a főátló összegét és minden sor összegét.
//
// PÉLDA FUTÁS:
//   (véletlen számok, a te futásod eltérhet)
//     3  7  1  9
//     2  5  8  4
//     6  1  3  7
//     9  2  4  5
//   Főátló összege: 16
//   1. sor összege: 20
//   2. sor összege: 19
//   3. sor összege: 17
//   4. sor összege: 20
//
// A megoldás a gondolatmenetet követő kommentekkel készült. Más helyes megoldás is lehet!
// Használat: új Console App projekt (.NET, "Do not use top-level statements"), ez a fájl a Program.cs.
// ======================================================================
namespace Feladat46
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Random rnd = new Random();
            int[,] m = new int[4, 4]; // 4 sor, 4 oszlop

            for (int i = 0; i < m.GetLength(0); i++) // külső ciklus: sorok
            {
                for (int j = 0; j < m.GetLength(1); j++) // belső ciklus: oszlopok
                {
                    m[i, j] = rnd.Next(1, 10); // 1 és 9 közötti szám
                }
            }

            MatrixKiir(m);
            Console.WriteLine($"Főátló összege: {FoatloOsszeg(m)}");
            for (int i = 0; i < m.GetLength(0); i++)
            {
                Console.WriteLine($"{i + 1}. sor összege: {SorOsszeg(m, i)}");
            }
        }

        // táblázatos kiírás: minden szám 3 karakter széles, így az oszlopok egymás alá kerülnek
        static void MatrixKiir(int[,] m)
        {
            for (int i = 0; i < m.GetLength(0); i++)
            {
                for (int j = 0; j < m.GetLength(1); j++)
                {
                    Console.Write($"{m[i, j],3}"); // a ,3 a szélesség
                }
                Console.WriteLine(); // egy sor végén sortörés
            }
        }

        // a főátló (bal felső sarokból a jobb alsóig) elemeinek összege, négyzetes mátrixra
        static int FoatloOsszeg(int[,] m)
        {
            int osszeg = 0;
            for (int i = 0; i < m.GetLength(0); i++)
            {
                osszeg += m[i, i]; // a főátlón a sor és az oszlop indexe megegyezik
            }
            return osszeg;
        }

        // a megadott sor elemeinek összege
        static int SorOsszeg(int[,] m, int sor)
        {
            int osszeg = 0;
            for (int j = 0; j < m.GetLength(1); j++) // a sor minden oszlopán végigmegyünk
            {
                osszeg += m[sor, j];
            }
            return osszeg;
        }
    }
}
