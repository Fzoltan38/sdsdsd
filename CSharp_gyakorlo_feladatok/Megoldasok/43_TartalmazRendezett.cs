// ======================================================================
// 43. feladat – Függvények bool visszatéréssel – MEGOLDÁS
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
// A megoldás a gondolatmenetet követő kommentekkel készült. Más helyes megoldás is lehet!
// Használat: új Console App projekt (.NET, "Do not use top-level statements"), ez a fájl a Program.cs.
// ======================================================================
namespace Feladat43
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] a = { 2, 5, 5, 9, 14 };
            int[] b = { 3, 1, 2 };

            Console.WriteLine("Szerepel az 5? " + (Tartalmaz(a, 5) ? "Igen" : "Nem")); // ?: rövid if-else
            Console.WriteLine("Szerepel a 7? " + (Tartalmaz(a, 7) ? "Igen" : "Nem"));
            Console.WriteLine("Rendezett a { 2, 5, 5, 9, 14 }? " + (Rendezett(a) ? "Igen" : "Nem"));
            Console.WriteLine("Rendezett a { 3, 1, 2 }? " + (Rendezett(b) ? "Igen" : "Nem"));
        }

        // igaz, ha az x szerepel a tömbben
        static bool Tartalmaz(int[] t, int x)
        {
            for (int i = 0; i < t.Length; i++)
            {
                if (t[i] == x)
                {
                    return true; // megvan, a függvény itt azonnal befejeződik
                }
            }
            return false; // a ciklus végigfutott, nem volt találat
        }

        // igaz, ha a tömb növekvően rendezett
        static bool Rendezett(int[] t)
        {
            for (int i = 0; i < t.Length - 1; i++) // az utolsó elemnek már nincs jobb oldali szomszédja
            {
                if (t[i] > t[i + 1]) // egy rossz szomszédpár elég a "nem rendezett" válaszhoz
                {
                    return false;
                }
            }
            return true; // nem találtunk hibát
        }
    }
}
