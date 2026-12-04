// ======================================================================
// 49. feladat – Szógyakoriság Dictionary-vel
// Nehézség: ★★★★ | Téma: Dictionary<string, int>, Split, ContainsKey, foreach KeyValuePair
// ----------------------------------------------------------------------
// FELADAT:
//   Kérj be egy mondatot, és számold meg, melyik szó hányszor szerepel benne (kis- és nagybetűt ne különböztess meg, a mondatvégi írásjeleket hagyd figyelmen kívül: . , ! ?).
//   Írd ki a szavakat a gyakoriságukkal.
//   Írj egy static string LeggyakoribbSzo(Dictionary<string, int> gyak) függvényt, amely a leggyakoribb szót adja vissza, és írd ki vele együtt a gyakoriságát.
//
// PÉLDA FUTÁS:
//   Mondat: A kutya és a macska és a madár
//   a: 3
//   kutya: 1
//   és: 2
//   macska: 1
//   madár: 1
//   Leggyakoribb szó: a (3 előfordulás)
//
// TIPP:
//   - Szavakra bontás: mondat.Split(' ', StringSplitOptions.RemoveEmptyEntries)
//   - Tisztítás: szo.ToLower().Trim('.', ',', '!', '?')
//   - Ha a szó már benne van: szamok[szo]++; különben szamok[szo] = 1; (ContainsKey-jel ellenőrizd).
// Használat: új Console App projekt (.NET, "Do not use top-level statements"), ez a fájl a Program.cs.
// ======================================================================
namespace Feladat49
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // TODO: ide írd a megoldást
        }

        static string LeggyakoribbSzo(Dictionary<string, int> gyak)
        {
            throw new NotImplementedException(); // TODO
        }
    }
}
