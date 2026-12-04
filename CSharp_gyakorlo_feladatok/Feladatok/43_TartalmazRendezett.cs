// ======================================================================
// 43. feladat – Függvények bool visszatéréssel
// Nehézség: ★★★☆ | Téma: bool függvény, korai return, ciklus függvényben
// ----------------------------------------------------------------------
// FELADAT:
//   Írj egy static bool Tartalmaz(int[] t, int x) függvényt, amely megmondja, hogy szerepel-e az x a tömbben.
//   Írj egy static bool Rendezett(int[] t) függvényt, amely megmondja, hogy a tömb növekvően rendezett-e (az egyenlő szomszédok megengedettek).
//   A Main-ben próbáld ki a { 2, 5, 5, 9, 14 } és a { 3, 1, 2 } tömbökkel.
//
// PÉLDA FUTÁS:
//   Szerepel az 5? Igen
//   Szerepel a 7? Nem
//   Rendezett a { 2, 5, 5, 9, 14 }? Igen
//   Rendezett a { 3, 1, 2 }? Nem
//
// TIPP:
//   - Ha a keresett elemet megtaláltad, azonnal return true; nem kell tovább keresni.
//   - Rendezettségnél elég egyetlen rossz szomszédpárt találni: t[i] > t[i + 1] esetén return false;
// Használat: új Console App projekt (.NET, "Do not use top-level statements"), ez a fájl a Program.cs.
// ======================================================================
namespace Feladat43
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // TODO: ide írd a megoldást
        }

        static bool Tartalmaz(int[] t, int x)
        {
            throw new NotImplementedException(); // TODO
        }

        static bool Rendezett(int[] t)
        {
            throw new NotImplementedException(); // TODO
        }
    }
}
