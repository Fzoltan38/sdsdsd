// ======================================================================
// 56. feladat – Torpedó (egyszemélyes)
// Nehézség: ★★★★ | Téma: kétdimenziós tömb, Random elhelyezés ütközés nélkül, switch, függvények, koordináta feldolgozása
// ----------------------------------------------------------------------
// FELADAT:
//   A gép egy 5×5-ös táblára (int[,]) véletlenszerűen elrejt 4 darab egymezős hajót (két hajó nem lehet ugyanazon a mezőn).
//   A mezők értéke: 0 = víz, 1 = hajó, 2 = talált hajó, 3 = célt tévesztett lövés.
//   A játékosnak 12 lövése van. Lövés megadása: sorbetű + oszlopszám, pl. "B3" (A..E, 1..5, kis betű is jó).
//   - A betűt switch alakítsa sorindexszé (A → 0, ... E → 4). Hibás koordinátánál kérd újra.
//   - Ha oda már lőtt (2 vagy 3), írd ki, és ne vonj le lövést.
//   - Találatnál írd ki: "Talált, süllyedt!". Mellé lövésnél segíts: írd ki, hány hajó van összesen
//     a lövés sorában és oszlopában.
//   - Minden lövés előtt rajzold ki a táblát: '~' = ismeretlen, 'X' = találat, 'o' = mellé. (A hajókat ne mutasd!)
//   - Ha minden hajó elsüllyedt: nyert; ha elfogytak a lövések: vesztett, és rajzold ki a táblát a hajókkal ('H').
//
// KÖTELEZŐ FÜGGVÉNYEK:
//   static void HajokElhelyez(int[,] tabla, int db)
//   static void Rajzol(int[,] tabla, bool hajokLatszanak)
//   static bool Koordinata(string be, out int sor, out int oszlop)   – true, ha érvényes
//   static int HajokSorbanOszlopban(int[,] tabla, int sor, int oszlop)
//
// PÉLDA FUTÁS:
//     1 2 3 4 5
//   A ~ ~ ~ ~ ~
//   B ~ ~ ~ ~ ~
//   C ~ ~ ~ ~ ~
//   D ~ ~ ~ ~ ~
//   E ~ ~ ~ ~ ~
//   Lövések: 12, hátralévő hajók: 4
//   Lövés: B3
//   Mellé! Ebben a sorban és oszlopban 2 hajó van.
//   ...
//   Lövés: C4
//   Talált, süllyedt!
//
// TIPP:
//   - int[,] tabla = new int[5, 5]; a sorok száma tabla.GetLength(0), az oszlopoké tabla.GetLength(1).
//   - Hajó elhelyezése: véletlen sor és oszlop; csak akkor rakd le, ha a mező még 0 – különben húzz újat (while ciklus számlálóval).
//   - Koordináta: be.Trim().ToUpper(), hossza 2; az első karakterre switch ('A' → 0 ...), a második karakterből: be[1] - '1'.
//   - Az out paramétereket a függvény minden ágán értékül kell adni (pl. az elején -1-re).
// Használat: új Console App projekt (.NET, "Do not use top-level statements"), ez a fájl a Program.cs.
// ======================================================================
namespace Feladat56
{
    internal class Program
    {
        static Random rnd = new Random();
        const int Meret = 5;
        const int HajoDb = 4;

        static void Main(string[] args)
        {
            // TODO: ide írd a megoldást
        }

        static void HajokElhelyez(int[,] tabla, int db)
        {
            // TODO
        }

        static void Rajzol(int[,] tabla, bool hajokLatszanak)
        {
            // TODO
        }

        static bool Koordinata(string be, out int sor, out int oszlop)
        {
            sor = -1; // az out paramétereknek értéket kell adni
            oszlop = -1;
            throw new NotImplementedException(); // TODO
        }

        static int HajokSorbanOszlopban(int[,] tabla, int sor, int oszlop)
        {
            throw new NotImplementedException(); // TODO
        }
    }
}
