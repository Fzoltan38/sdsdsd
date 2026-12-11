// ======================================================================
// 1. feladat – Dolgozatjegyek
// Nehézség: ★★☆ | Téma: tömb, ellenőrzött bekérés, függvény, eljárás
// ----------------------------------------------------------------------
// FELADAT:
//   Kérj be 5 dolgozatpontszámot (0–100) egy tömbbe. Hibás pontszám esetén kérd be újra.
//   Pontból jegy: 0–39: 1, 40–54: 2, 55–69: 3, 70–84: 4, 85–100: 5.
//   Írd ki minden pontszám mellé a jegyet, végül a jegyek átlagát.
//
//   ELJÁRÁSOK ÉS FÜGGVÉNYEK:
//     static int Jegy(int pont)
//         függvény | kapja: egy pontszám | visszaadja: a hozzá tartozó jegy (1–5)
//     static double JegyAtlag(int[] pontok)
//         függvény | kapja: a pontok tömbje | visszaadja: a jegyek átlaga
//     static void Kiir(int[] pontok)
//         eljárás | kapja: a pontok tömbje | nem ad vissza semmit
//
// PÉLDA FUTÁS:
//   1. pontszám: 90
//   2. pontszám: 120
//   Hibás érték, 0 és 100 között add meg!
//   2. pontszám: 35
//   3. pontszám: 60
//   4. pontszám: 72
//   5. pontszám: 50
//   90 pont -> 5
//   35 pont -> 1
//   60 pont -> 3
//   72 pont -> 4
//   50 pont -> 2
//   Jegyek átlaga: 3
//
// TIPP:
//   - A bekérést tedd do – while ciklusba: addig ismételd, amíg a szám 0-nál kisebb vagy 100-nál nagyobb.
//   - A JegyAtlag a Jegy függvényt hívja minden pontszámra.
// Használat: új Console App projekt (.NET, "Do not use top-level statements"), ez a fájl a Program.cs.
// ======================================================================
namespace Kozep01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // TODO: ide írd a megoldást
        }

        static int Jegy(int pont)
        {
            return 0; // TODO
        }

        static double JegyAtlag(int[] pontok)
        {
            return 0; // TODO
        }

        static void Kiir(int[] pontok)
        {
            // TODO
        }
    }
}
