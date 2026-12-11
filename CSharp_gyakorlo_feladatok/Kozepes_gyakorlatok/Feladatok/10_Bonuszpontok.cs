// ======================================================================
// 10. feladat – Bónuszpontok
// Nehézség: ★★★ | Téma: érték és tömb átadása paraméterben
// ----------------------------------------------------------------------
// FELADAT:
//   Adott: nevek { "Anna", "Bence", "Csilla", "Dani" }, pontok { 62, 88, 45, 74 }.
//   Írd ki az eredményeket, kérj be egy bónuszpontszámot, add hozzá mindenkihez (legfeljebb 100 lehet),
//   írd ki újra, végül írd ki a legjobb versenyző nevét.
//
//   ELJÁRÁSOK ÉS FÜGGVÉNYEK:
//     static void Kiir(string[] nevek, int[] pontok)
//         eljárás | kapja: a nevek és a pontok | nem ad vissza semmit
//     static void Bonusz(int[] pontok, int plusz)
//         eljárás | kapja: a pontok és a bónusz | nem ad vissza semmit
//     static int LegjobbIndex(int[] pontok)
//         függvény | kapja: a pontok | visszaadja: a legjobb pontszám indexe
//
// PÉLDA FUTÁS:
//   Anna: 62
//   Bence: 88
//   Csilla: 45
//   Dani: 74
//   Bónusz: 15
//   Anna: 77
//   Bence: 100
//   Csilla: 60
//   Dani: 89
//   A legjobb: Bence
//
// TIPP:
//   - A Bonusz eljárás magát a tömböt módosítja, ezért a Main-ben is az új pontok látszanak.
//   - A plusz paraméter csak egy szám: azt az eljárás másolatként kapja meg.
// Használat: új Console App projekt (.NET, "Do not use top-level statements"), ez a fájl a Program.cs.
// ======================================================================
namespace Kozep10
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // TODO: ide írd a megoldást
        }

        static void Kiir(string[] nevek, int[] pontok)
        {
            // TODO
        }

        static void Bonusz(int[] pontok, int plusz)
        {
            // TODO
        }

        static int LegjobbIndex(int[] pontok)
        {
            return 0; // TODO
        }
    }
}
