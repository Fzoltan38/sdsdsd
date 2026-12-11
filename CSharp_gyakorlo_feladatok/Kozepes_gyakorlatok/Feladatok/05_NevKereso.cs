// ======================================================================
// 5. feladat – Névkereső
// Nehézség: ★★☆ | Téma: tömb, lineáris keresés, while
// ----------------------------------------------------------------------
// FELADAT:
//   Adott: { "Anna", "Bence", "Csilla", "Dani", "Emma" }.
//   Kérj be neveket, amíg üres sort nem kapsz. Mindegyiknél írd ki, hányadik a névsorban,
//   vagy hogy nincs benne. A kis- és nagybetű ne számítson.
//   A végén írd ki, hány sikeres keresés volt.
//
//   ELJÁRÁSOK ÉS FÜGGVÉNYEK:
//     static int Keres(string[] nevek, string nev)
//         függvény | kapja: a névsor és a keresett név | visszaadja: az index, vagy -1
//     static void Eredmeny(int index)
//         eljárás | kapja: a keresés eredménye | nem ad vissza semmit
//
// PÉLDA FUTÁS:
//   Keresett név: csilla
//   A 3. helyen van.
//   Keresett név: Zoé
//   Nincs a listában.
//   Keresett név:
//   Sikeres keresések: 1
//
// TIPP:
//   - Kis-nagybetű: nevek[i].ToLower() == nev.ToLower()
//   - A -1 jelzi, hogy nincs találat.
// Használat: új Console App projekt (.NET, "Do not use top-level statements"), ez a fájl a Program.cs.
// ======================================================================
namespace Kozep05
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // TODO: ide írd a megoldást
        }

        static int Keres(string[] nevek, string nev)
        {
            return -1; // TODO
        }

        static void Eredmeny(int index)
        {
            // TODO
        }
    }
}
