// ======================================================================
// 55. feladat – Akasztófa
// Nehézség: ★★★★ | Téma: Random választás tömbből, char[] tömb, List<char>, switch rajzhoz, bool függvények, string kezelés
// ----------------------------------------------------------------------
// FELADAT:
//   A program a Szavak tömbből véletlenszerűen választ egy szót. A játékos betűket tippel, 6 hibázási lehetősége van.
//   - A kitalált állapotot egy char[] tömb tárolja: kezdetben minden betű helyén '_' áll.
//   - Csak egyetlen betűt fogadj el (string hossza 1, char.IsLetter). Kisbetűsítsd a tippet.
//   - Ha a betűt már tippelte (List<char> tippek), írd ki: "Ezt a betűt már próbáltad!" – ez nem számít hibának.
//   - Ha a betű benne van a szóban, fedd fel minden előfordulását; ha nincs, nőjön a hibák száma.
//   - Minden kör elején rajzold ki az akasztófát a hibák száma szerint (switch, 0..6 eset), az állapotot,
//     a már tippelt betűket és a hátralévő életeket.
//   - A játék véget ér, ha minden betű ki van találva (nyert), vagy elérte a 6 hibát (vesztett, írd ki a szót).
//
// KÖTELEZŐ FÜGGVÉNYEK:
//   static char BetuBeker(List<char> tippek)                       – érvényes, még nem tippelt betűt ad vissza
//   static int Felfed(string szo, char[] allapot, char betu)       – felfedi a betűt, visszaadja, hány helyen volt
//   static bool Kitalalta(char[] allapot)                          – van-e még '_'
//   static void Rajzol(int hibak)                                  – switch
//
// PÉLDA FUTÁS:
//     +---+
//     |   |
//         |
//         |
//         |
//   =======
//   Szó: _ _ _ _ _ _ _ _
//   Tippelt betűk:
//   Életek: 6
//   Betű: a
//   Van benne: 1 db.
//   ...
//   Gratulálok, kitaláltad: számítógép  (2 hibával)
//
// TIPP:
//   - Véletlen szó: Szavak[rnd.Next(Szavak.Length)].
//   - A char[] tömb referencia szerint adódik át a függvénynek, ezért a Felfed változtatásai a Main-ben is látszanak.
//   - A játék ciklusa: while (hibak < MaxHiba && !Kitalalta(allapot)); a ciklus után egy if dönti el, miért ért véget.
//   - Kiírás szóközökkel: string.Join(" ", allapot).
// Használat: új Console App projekt (.NET, "Do not use top-level statements"), ez a fájl a Program.cs.
// ======================================================================
namespace Feladat55
{
    internal class Program
    {
        // ezt a tömböt megkapod (bővítheted)
        static string[] Szavak = { "program", "változó", "ciklus", "függvény", "tömb", "elágazás", "lista", "véletlen", "számítógép", "billentyűzet" };
        const int MaxHiba = 6;

        static void Main(string[] args)
        {
            // TODO: ide írd a megoldást
        }

        static char BetuBeker(List<char> tippek)
        {
            throw new NotImplementedException(); // TODO
        }

        static int Felfed(string szo, char[] allapot, char betu)
        {
            throw new NotImplementedException(); // TODO
        }

        static bool Kitalalta(char[] allapot)
        {
            throw new NotImplementedException(); // TODO
        }

        static void Rajzol(int hibak)
        {
            // TODO
        }
    }
}
