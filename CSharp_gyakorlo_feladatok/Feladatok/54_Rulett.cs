// ======================================================================
// 54. feladat – Rulett
// Nehézség: ★★★★ | Téma: menü (do – while, switch), Random, tömb (piros számok), List<int> (előzmények), függvények
// ----------------------------------------------------------------------
// FELADAT:
//   A játékos 1000 zsetonnal indul. A rulettkerék 0..36 közötti számot pörget. A 0 zöld,
//   a piros számokat a PirosSzamok tömb tartalmazza, a többi (1..36) fekete.
//   Menü (switch):
//     1 – Tét egy számra (0..36)                 nyeremény: tét × 36
//     2 – Piros vagy fekete (p/f)                nyeremény: tét × 2
//     3 – Páros vagy páratlan (1/2)              nyeremény: tét × 2   (a 0 se nem páros, se nem páratlan: veszít!)
//     4 – Tucat (1 = 1..12, 2 = 13..24, 3 = 25..36) nyeremény: tét × 3
//     0 – Kilépés
//   A tét 1 és a játékos zsetonja között legyen. Minden pörgetésnél írd ki a számot és a színét,
//   azt, hogy nyert-e, és az új egyenleget. A program akkor is álljon le, ha elfogyott a zseton.
//   A pörgetett számokat gyűjtsd egy List<int>-be; kilépéskor írd ki őket, és hogy hány piros,
//   fekete és zöld volt közöttük.
//
// KÖTELEZŐ FÜGGVÉNYEK:
//   static int SzamBeker(string szoveg, int min, int max)
//   static bool Piros(int szam)                  – eldöntés a PirosSzamok tömbben
//   static string Szin(int szam)                 – "zöld", "piros" vagy "fekete"
//   static int Porget()                          – 0..36
//   static int Tucat(int szam)                   – 0 → 0, 1..12 → 1, 13..24 → 2, 25..36 → 3
//
// PÉLDA FUTÁS:
//   Zseton: 1000
//   1 – Szám  2 – Piros/fekete  3 – Páros/páratlan  4 – Tucat  0 – Kilépés
//   Választás: 2
//   Tét: 100
//   Piros vagy fekete? (p/f): p
//   A golyó megállt: 23 (piros)
//   Nyertél! Kifizetés: 200 zseton (a téttel együtt).
//   Zseton: 1100
//   ...
//   Választás: 0
//   Pörgetések: 23 0 8 15
//   Piros: 1, fekete: 2, zöld: 1
//   Végső egyenleg: 1250 zseton
//
// TIPP:
//   - Először a fogadás részleteit kérd be (switch), utána pörgess, és egy második switch döntse el, nyert-e.
//   - A 0 se nem páros, se nem páratlan: a páros/páratlan fogadásnál a szam != 0 feltétel is kell.
//   - Tucat egész osztással: (szam - 1) / 12 + 1.
//   - Nyerésnél az egyenleg: zseton - tet + tet * szorzo. A pörgetett számokat elozmenyek.Add(szam).
// Használat: új Console App projekt (.NET, "Do not use top-level statements"), ez a fájl a Program.cs.
// ======================================================================
namespace Feladat54
{
    internal class Program
    {
        static Random rnd = new Random();
        // ezt a tömböt megkapod: az európai rulett piros számai
        static int[] PirosSzamok = { 1, 3, 5, 7, 9, 12, 14, 16, 18, 19, 21, 23, 25, 27, 30, 32, 34, 36 };

        static void Main(string[] args)
        {
            // TODO: ide írd a megoldást
        }

        static int SzamBeker(string szoveg, int min, int max)
        {
            throw new NotImplementedException(); // TODO
        }

        static bool Piros(int szam)
        {
            throw new NotImplementedException(); // TODO
        }

        static string Szin(int szam)
        {
            throw new NotImplementedException(); // TODO
        }

        static int Porget()
        {
            throw new NotImplementedException(); // TODO
        }

        static int Tucat(int szam)
        {
            throw new NotImplementedException(); // TODO
        }
    }
}
