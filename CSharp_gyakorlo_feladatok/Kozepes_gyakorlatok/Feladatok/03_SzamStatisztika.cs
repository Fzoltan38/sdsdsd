// ======================================================================
// 3. feladat – Számstatisztika
// Nehézség: ★★☆ | Téma: List<int>, while, függvények listával
// ----------------------------------------------------------------------
// FELADAT:
//   Kérj be egész számokat 0 végjelig, és tedd őket listába.
//   Írd ki az összegüket, a legkisebbet, és külön a páros számokat.
//   Ha egy számot sem adtak meg, írd ki: "Nincs adat."
//
//   ELJÁRÁSOK ÉS FÜGGVÉNYEK:
//     static int Osszeg(List<int> lista)
//         függvény | kapja: a számok listája | visszaadja: a számok összege
//     static int Legkisebb(List<int> lista)
//         függvény | kapja: a számok listája | visszaadja: a legkisebb szám
//     static List<int> Parosak(List<int> lista)
//         függvény | kapja: a számok listája | visszaadja: új lista a páros számokkal
//     static void Kiir(List<int> lista)
//         eljárás | kapja: egy lista | nem ad vissza semmit
//
// PÉLDA FUTÁS:
//   Szám (0 = vége): 7
//   Szám (0 = vége): 4
//   Szám (0 = vége): 10
//   Szám (0 = vége): 3
//   Szám (0 = vége): 0
//   Összeg: 24
//   Legkisebb: 3
//   Páros számok: 4 10
//
// TIPP:
//   - A 0-t már ne tedd a listába.
//   - Üres listának nincs legkisebb eleme: előbb ellenőrizd a Count értékét.
// Használat: új Console App projekt (.NET, "Do not use top-level statements"), ez a fájl a Program.cs.
// ======================================================================
namespace Kozep03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // TODO: ide írd a megoldást
        }

        static int Osszeg(List<int> lista)
        {
            return 0; // TODO
        }

        static int Legkisebb(List<int> lista)
        {
            return 0; // TODO
        }

        static List<int> Parosak(List<int> lista)
        {
            return new List<int>(); // TODO
        }

        static void Kiir(List<int> lista)
        {
            // TODO
        }
    }
}
