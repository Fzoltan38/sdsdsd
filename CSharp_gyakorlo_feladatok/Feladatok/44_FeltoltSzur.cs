// ======================================================================
// 44. feladat – Függvények, amelyek tömböt adnak vissza
// Nehézség: ★★★☆ | Téma: tömb visszaadása függvényből, szűrés új tömbbe
// ----------------------------------------------------------------------
// FELADAT:
//   Írj egy static int[] Feltolt(int n, int min, int max) függvényt, amely n elemű, véletlen számokkal (min és max között, mindkettőt beleértve) feltöltött tömböt ad vissza.
//   Írj egy static int[] Szur(int[] t) függvényt, amely egy új tömbben csak a páros elemeket adja vissza.
//   A TombKiir eljárást megkapod. A Main-ben hozz létre egy 8 elemű tömböt (1 és 30 között), írd ki, majd írd ki a szűrt tömböt is.
//
// PÉLDA FUTÁS:
//   12, 7, 18, 3, 22, 9, 30, 5
//   12, 18, 22, 30
//
// TIPP:
//   - Az új tömb méretét előre tudnod kell: előbb számold meg a páros elemeket, aztán hozd létre a tömböt.
//   - Az új tömb feltöltéséhez külön index kell (nem ugyanaz, mint az eredeti tömb indexe).
// Használat: új Console App projekt (.NET, "Do not use top-level statements"), ez a fájl a Program.cs.
// ======================================================================
namespace Feladat44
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

        static int[] Feltolt(int n, int min, int max)
        {
            throw new NotImplementedException(); // TODO
        }

        static int[] Szur(int[] t)
        {
            throw new NotImplementedException(); // TODO
        }
    }
}
