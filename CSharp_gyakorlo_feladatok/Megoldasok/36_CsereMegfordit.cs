// ======================================================================
// 36. feladat – Elemek cseréje és a tömb megfordítása – MEGOLDÁS
// Nehézség: ★★★☆ | Téma: két elem cseréje segédváltozóval, tömb megfordítása helyben
// ----------------------------------------------------------------------
// FELADAT:
//   Adott a tömb: { 3, 8, 1, 9, 4, 7 }.
//   1) Cseréld meg az első és az utolsó elemet.
//   2) Fordítsd meg az egész tömböt helyben (új tömb létrehozása nélkül).
//   Mindhárom állapotot írd ki.
//
// PÉLDA FUTÁS:
//   Eredeti: 3, 8, 1, 9, 4, 7
//   Csere után: 7, 8, 1, 9, 4, 3
//   Megfordítva: 3, 4, 9, 1, 8, 7
//
// A megoldás a gondolatmenetet követő kommentekkel készült. Más helyes megoldás is lehet!
// Használat: új Console App projekt (.NET, "Do not use top-level statements"), ez a fájl a Program.cs.
// ======================================================================
namespace Feladat36
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] tomb = { 3, 8, 1, 9, 4, 7 }; // tömb megadása kezdőértékekkel
            Console.WriteLine("Eredeti: " + string.Join(", ", tomb));

            // 1) első és utolsó elem cseréje
            int seged = tomb[0]; // az első elemet elmentjük, különben felülírnánk
            tomb[0] = tomb[tomb.Length - 1]; // az első helyre az utolsó kerül
            tomb[tomb.Length - 1] = seged; // az utolsó helyre az elmentett első érték
            Console.WriteLine("Csere után: " + string.Join(", ", tomb));

            // 2) az egész tömb megfordítása helyben
            for (int i = 0; i < tomb.Length / 2; i++) // csak a feléig: a második fele már a cserével kész lett
            {
                int masik = tomb.Length - 1 - i; // az i. elem "tükörpárja" hátulról
                seged = tomb[i];
                tomb[i] = tomb[masik];
                tomb[masik] = seged;
            }
            Console.WriteLine("Megfordítva: " + string.Join(", ", tomb));
        }
    }
}
