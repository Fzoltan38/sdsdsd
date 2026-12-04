// ======================================================================
// 37. feladat – Lista építése és törlés
// Nehézség: ★★★☆ | Téma: List<int>, Add, Count, RemoveAt, törlés visszafelé haladó ciklussal
// ----------------------------------------------------------------------
// FELADAT:
//   Kérj be egész számokat egy List<int> listába 0-ig (a 0 már nem kerül bele a listába).
//   Írd ki a lista elemeit és az elemek számát, majd töröld belőle a negatív számokat, és írd ki újra.
//
// PÉLDA FUTÁS:
//   Szám (0 = vége): 5
//   Szám (0 = vége): -2
//   Szám (0 = vége): 8
//   Szám (0 = vége): -7
//   Szám (0 = vége): 3
//   Szám (0 = vége): 0
//   Elemek száma: 5
//   Lista: 5, -2, 8, -7, 3
//   Negatívok törlése után: 5, 8, 3
//   Elemek száma: 3
//
// TIPP:
//   - Hozzáadás: lista.Add(szam); törlés index alapján: lista.RemoveAt(i); elemek száma: lista.Count.
//   - Törlésnél haladj hátulról előre (i--), különben a törlés után az elemek eltolódnak, és kihagysz egyet.
//   - Alternatíva a végén: lista.RemoveAll(x => x < 0);
// Használat: új Console App projekt (.NET, "Do not use top-level statements"), ez a fájl a Program.cs.
// ======================================================================
namespace Feladat37
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // TODO: ide írd a megoldást
        }
    }
}
