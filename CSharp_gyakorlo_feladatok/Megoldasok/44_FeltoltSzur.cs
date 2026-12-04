// ======================================================================
// 44. feladat – Függvények, amelyek tömböt adnak vissza – MEGOLDÁS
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
// A megoldás a gondolatmenetet követő kommentekkel készült. Más helyes megoldás is lehet!
// Használat: új Console App projekt (.NET, "Do not use top-level statements"), ez a fájl a Program.cs.
// ======================================================================
namespace Feladat44
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] tomb = Feltolt(8, 1, 30); // a függvény egy kész tömböt ad vissza, ezt eltároljuk
            TombKiir(tomb);

            int[] parosak = Szur(tomb); // a szűrt tömb egy másik, új tömb
            TombKiir(parosak);
        }

        // ezt az eljárást megkaptuk
        static void TombKiir(int[] t)
        {
            Console.WriteLine(string.Join(", ", t));
        }

        // n elemű, min és max közötti véletlen számokkal feltöltött tömböt ad vissza
        static int[] Feltolt(int n, int min, int max)
        {
            Random rnd = new Random();
            int[] t = new int[n]; // a függvényen belül hozzuk létre a tömböt
            for (int i = 0; i < n; i++)
            {
                t[i] = rnd.Next(min, max + 1);
            }
            return t; // a tömbre mutató hivatkozás kerül vissza a hívóhoz
        }

        // csak a páros elemekből álló új tömböt ad vissza
        static int[] Szur(int[] t)
        {
            int db = 0; // 1. lépés: megszámoljuk, mekkora lesz az új tömb
            for (int i = 0; i < t.Length; i++)
            {
                if (t[i] % 2 == 0)
                {
                    db++;
                }
            }

            int[] uj = new int[db]; // 2. lépés: pontosan akkora tömb, amennyi páros elem van
            int ujIndex = 0; // az új tömb saját indexe
            for (int i = 0; i < t.Length; i++)
            {
                if (t[i] % 2 == 0)
                {
                    uj[ujIndex] = t[i];
                    ujIndex++; // csak beíráskor lépünk tovább az új tömbben
                }
            }
            return uj;
        }
    }
}
