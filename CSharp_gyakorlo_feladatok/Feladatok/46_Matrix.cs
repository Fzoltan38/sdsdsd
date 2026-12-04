// ======================================================================
// 46. feladat – Kétdimenziós tömb (mátrix)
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
// TIPP:
//   - Létrehozás: int[,] m = new int[4, 4]; elem: m[sor, oszlop]
//   - Méretek: m.GetLength(0) a sorok, m.GetLength(1) az oszlopok száma.
//   - A főátló elemei: m[0, 0], m[1, 1], m[2, 2], ... azaz m[i, i].
//   - Egyforma szélességű kiíráshoz: $"{m[i, j],3}"
// Használat: új Console App projekt (.NET, "Do not use top-level statements"), ez a fájl a Program.cs.
// ======================================================================
namespace Feladat46
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // TODO: ide írd a megoldást
        }

        static void MatrixKiir(int[,] m)
        {
            // TODO
        }

        static int FoatloOsszeg(int[,] m)
        {
            throw new NotImplementedException(); // TODO
        }

        static int SorOsszeg(int[,] m, int sor)
        {
            throw new NotImplementedException(); // TODO
        }
    }
}
