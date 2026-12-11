// ======================================================================
// 2. feladat – Hőmérséklet-napló
// Nehézség: ★★☆ | Téma: tömbök, átlag, maximum indexe
// ----------------------------------------------------------------------
// FELADAT:
//   Adott a heti hőmérsékletek tömbje: { 18, 22, 25, 19, 21, 15, 20 }, és a napnevek tömbje.
//   Írd ki az átlagot, a legmelegebb nap nevét, és az átlagnál melegebb napokat.
//
//   ELJÁRÁSOK ÉS FÜGGVÉNYEK:
//     static double Atlag(int[] t)
//         függvény | kapja: a hőmérsékletek tömbje | visszaadja: az átlag
//     static int MaxIndex(int[] t)
//         függvény | kapja: a hőmérsékletek tömbje | visszaadja: a legnagyobb elem indexe
//     static void AtlagFelett(string[] napok, int[] t)
//         eljárás | kapja: a napnevek és a hőmérsékletek | nem ad vissza semmit
//
// PÉLDA FUTÁS:
//   Átlag: 20
//   Legmelegebb nap: Szerda (25 fok)
//   Átlag feletti napok:
//   Kedd: 22
//   Szerda: 25
//   Péntek: 21
//
// TIPP:
//   - A két tömb ugyanazon indexű eleme összetartozik.
//   - A MaxIndex ne az értéket, hanem a legnagyobb elem sorszámát (indexét) adja vissza.
// Használat: új Console App projekt (.NET, "Do not use top-level statements"), ez a fájl a Program.cs.
// ======================================================================
namespace Kozep02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // TODO: ide írd a megoldást
        }

        static double Atlag(int[] t)
        {
            return 0; // TODO
        }

        static int MaxIndex(int[] t)
        {
            return 0; // TODO
        }

        static void AtlagFelett(string[] napok, int[] t)
        {
            // TODO
        }
    }
}
