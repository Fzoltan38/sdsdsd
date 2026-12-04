// ======================================================================
// 42. feladat – Függvény: összeg és átlag – MEGOLDÁS
// Nehézség: ★★★☆ | Téma: static függvény, return, függvény hívása függvényből
// ----------------------------------------------------------------------
// FELADAT:
//   Írj egy static int Osszeg(int[] t) és egy static double Atlag(int[] t) függvényt.
//   Az Atlag az Osszeg függvényt használja. Üres tömbre az átlag legyen 0.
//   A Main-ben csak hívd őket az { 5, 12, 7, 20, 2 } tömbre, és írd ki az eredményt.
//
// PÉLDA FUTÁS:
//   Összeg: 46
//   Átlag: 9,2
//
// A megoldás a gondolatmenetet követő kommentekkel készült. Más helyes megoldás is lehet!
// Használat: új Console App projekt (.NET, "Do not use top-level statements"), ez a fájl a Program.cs.
// ======================================================================
namespace Feladat42
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] tomb = { 5, 12, 7, 20, 2 };

            Console.WriteLine($"Összeg: {Osszeg(tomb)}"); // a függvény értéke közvetlenül a kiírásba kerül
            Console.WriteLine($"Átlag: {Math.Round(Atlag(tomb), 2)}");
        }

        // függvény: visszaadja a tömb elemeinek összegét
        static int Osszeg(int[] t)
        {
            int osszeg = 0; // összegző változó
            for (int i = 0; i < t.Length; i++)
            {
                osszeg += t[i];
            }
            return osszeg; // a return adja vissza az eredményt a hívónak
        }

        // függvény: visszaadja az átlagot; üres tömbre 0-t
        static double Atlag(int[] t)
        {
            if (t.Length == 0) // nullával osztás helyett inkább előre kezeljük az üres tömböt
            {
                return 0;
            }
            return (double)Osszeg(t) / t.Length; // függvény hívja a másik függvényt; (double): tizedes osztás
        }
    }
}
