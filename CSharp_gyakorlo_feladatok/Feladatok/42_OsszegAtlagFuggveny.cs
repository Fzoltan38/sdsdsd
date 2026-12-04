// ======================================================================
// 42. feladat – Függvény: összeg és átlag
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
// TIPP:
//   - A függvény a return-nel ad vissza értéket, a visszatérési típus a neve előtt áll (int, double).
//   - Átlagnál az osztás előtt alakítsd double-re az összeget: (double)Osszeg(t) / t.Length.
// Használat: új Console App projekt (.NET, "Do not use top-level statements"), ez a fájl a Program.cs.
// ======================================================================
namespace Feladat42
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // TODO: ide írd a megoldást
        }

        static int Osszeg(int[] t)
        {
            throw new NotImplementedException(); // TODO
        }

        static double Atlag(int[] t)
        {
            throw new NotImplementedException(); // TODO
        }
    }
}
