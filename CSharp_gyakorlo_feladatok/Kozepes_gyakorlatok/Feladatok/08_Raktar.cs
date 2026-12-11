// ======================================================================
// 8. feladat – Raktárkészlet
// Nehézség: ★★★ | Téma: tömb paraméterek, bool visszatérés
// ----------------------------------------------------------------------
// FELADAT:
//   Adott: termékek { "alma", "körte", "szilva" }, készlet { 10, 5, 8 }.
//   Írd ki a készletet, kérj be egy terméknevet és egy darabszámot, add el, majd írd ki újra a készletet.
//
//   ELJÁRÁSOK ÉS FÜGGVÉNYEK:
//     static void Listaz(string[] nevek, int[] keszlet)
//         eljárás | kapja: a nevek és a készlet | nem ad vissza semmit
//     static int Keres(string[] nevek, string nev)
//         függvény | kapja: a nevek és a keresett név | visszaadja: az index, vagy -1
//     static bool Elad(int[] keszlet, int index, int darab)
//         függvény | kapja: a készlet, a termék indexe, a darabszám | visszaadja: true, ha sikerült az eladás
//
// PÉLDA FUTÁS:
//   alma: 10 db
//   körte: 5 db
//   szilva: 8 db
//   Termék: körte
//   Darab: 3
//   Sikeres eladás.
//   alma: 10 db
//   körte: 2 db
//   szilva: 8 db
//
// TIPP:
//   - Az Elad függvényben előbb vizsgáld a hibás eseteket, és ilyenkor return false.
//   - A tömbön végzett módosítás a Main-ben is látszik, ezért nem kell visszaadni a tömböt.
// Használat: új Console App projekt (.NET, "Do not use top-level statements"), ez a fájl a Program.cs.
// ======================================================================
namespace Kozep08
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // TODO: ide írd a megoldást
        }

        static void Listaz(string[] nevek, int[] keszlet)
        {
            // TODO
        }

        static int Keres(string[] nevek, string nev)
        {
            return -1; // TODO
        }

        static bool Elad(int[] keszlet, int index, int darab)
        {
            return false; // TODO
        }
    }
}
