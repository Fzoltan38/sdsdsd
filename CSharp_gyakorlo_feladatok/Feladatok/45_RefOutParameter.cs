// ======================================================================
// 45. feladat – ref és out paraméterek
// Nehézség: ★★★★ | Téma: ref, out, érték szerinti és referencia szerinti átadás
// ----------------------------------------------------------------------
// FELADAT:
//   Írj egy static void Csere(ref int a, ref int b) eljárást, amely felcseréli a két kapott változó értékét.
//   Írj egy static void Rendez(int[] t) eljárást, amely buborékrendezéssel rendezi a tömböt, és a cseréhez a Csere eljárást használja.
//   Írj egy static void MinMax(int[] t, out int min, out int max) eljárást, amely out paraméterekben adja vissza a legkisebb és legnagyobb elemet.
//   A TombKiir eljárást megkapod. A Main-ben próbáld ki az x = 3, y = 8 változókkal és a { 9, 4, 7, 1, 6 } tömbbel.
//
// PÉLDA FUTÁS:
//   Csere előtt: x = 3, y = 8
//   Csere után: x = 8, y = 3
//   Rendezés előtt: 9, 4, 7, 1, 6
//   Rendezés után: 1, 4, 6, 7, 9
//   Legkisebb: 1, legnagyobb: 9
//
// TIPP:
//   - Híváskor is ki kell írni a kulcsszót: Csere(ref x, ref y);  MinMax(tomb, out int kicsi, out int nagy);
//   - A tömb egy eleme is átadható ref-fel: Csere(ref t[j], ref t[j + 1]);
//   - Az out paramétereknek az eljárás végéig értéket kell adni.
// Használat: új Console App projekt (.NET, "Do not use top-level statements"), ez a fájl a Program.cs.
// ======================================================================
namespace Feladat45
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // TODO: ide írd a megoldást
        }

        // ezt az eljárást megkapod
        static void TombKiir(int[] t)
        {
            Console.WriteLine(string.Join(", ", t));
        }

        static void Csere(ref int a, ref int b)
        {
            // TODO
        }

        static void Rendez(int[] t)
        {
            // TODO
        }

        static void MinMax(int[] t, out int min, out int max)
        {
            throw new NotImplementedException(); // TODO
        }
    }
}
