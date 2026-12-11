// ======================================================================
// 9. feladat – Vásárlói kosár
// Nehézség: ★★☆ | Téma: List<int> paraméterként, több paraméter
// ----------------------------------------------------------------------
// FELADAT:
//   Kérj be árakat 0 végjelig, és tedd őket listába. Írd ki a tételeket, a végösszeget,
//   majd kérj be egy határárat, és mondd meg, hány tétel drágább nála.
//
//   ELJÁRÁSOK ÉS FÜGGVÉNYEK:
//     static void Kiir(List<int> arak)
//         eljárás | kapja: az árak listája | nem ad vissza semmit
//     static int Osszeg(List<int> arak)
//         függvény | kapja: az árak listája | visszaadja: a végösszeg
//     static int DragabbDb(List<int> arak, int hatar)
//         függvény | kapja: az árak listája és a határár | visszaadja: a drágább tételek száma
//
// PÉLDA FUTÁS:
//   Ár (0 = vége): 450
//   Ár (0 = vége): 1200
//   Ár (0 = vége): 800
//   Ár (0 = vége): 0
//   Tételek: 450 1200 800
//   Végösszeg: 2450 Ft
//   Határár: 500
//   Ennél drágább tételek száma: 2
//
// TIPP:
//   - A listát és a határárat is paraméterként add át: DragabbDb(arak, hatar).
// Használat: új Console App projekt (.NET, "Do not use top-level statements"), ez a fájl a Program.cs.
// ======================================================================
namespace Kozep09
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // TODO: ide írd a megoldást
        }

        static void Kiir(List<int> arak)
        {
            // TODO
        }

        static int Osszeg(List<int> arak)
        {
            return 0; // TODO
        }

        static int DragabbDb(List<int> arak, int hatar)
        {
            return 0; // TODO
        }
    }
}
