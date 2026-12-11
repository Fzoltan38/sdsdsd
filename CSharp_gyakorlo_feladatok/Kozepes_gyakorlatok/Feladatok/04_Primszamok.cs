// ======================================================================
// 4. feladat – Prímszámok
// Nehézség: ★★★ | Téma: bool függvény, egymásba hívás, lista
// ----------------------------------------------------------------------
// FELADAT:
//   Kérj be egy N számot, és gyűjtsd listába a prímszámokat 2-től N-ig.
//   Írd ki a prímeket és a darabszámukat.
//   (Prím: pontosan két osztója van, 1 és önmaga.)
//
//   ELJÁRÁSOK ÉS FÜGGVÉNYEK:
//     static bool PrimE(int szam)
//         függvény | kapja: egy szám | visszaadja: true, ha prím
//     static List<int> Primek(int n)
//         függvény | kapja: a felső határ | visszaadja: a prímek listája
//     static void Kiir(List<int> lista)
//         eljárás | kapja: a prímek listája | nem ad vissza semmit
//
// PÉLDA FUTÁS:
//   N: 30
//   2 3 5 7 11 13 17 19 23 29
//   Darabszám: 10
//
// TIPP:
//   - A PrimE-ben próbáld ki az osztókat 2-től szam - 1-ig: ha bármelyik osztja, return false.
// Használat: új Console App projekt (.NET, "Do not use top-level statements"), ez a fájl a Program.cs.
// ======================================================================
namespace Kozep04
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // TODO: ide írd a megoldást
        }

        static bool PrimE(int szam)
        {
            return false; // TODO
        }

        static List<int> Primek(int n)
        {
            return new List<int>(); // TODO
        }

        static void Kiir(List<int> lista)
        {
            // TODO
        }
    }
}
