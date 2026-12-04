// ======================================================================
// 49. feladat – Szógyakoriság Dictionary-vel – MEGOLDÁS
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
// A megoldás a gondolatmenetet követő kommentekkel készült. Más helyes megoldás is lehet!
// Használat: új Console App projekt (.NET, "Do not use top-level statements"), ez a fájl a Program.cs.
// ======================================================================
namespace Feladat49
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Mondat: ");
            string mondat = Console.ReadLine() ?? "";

            Dictionary<string, int> gyakorisag = new Dictionary<string, int>(); // kulcs: a szó, érték: hányszor szerepel
            string[] szavak = mondat.Split(' ', StringSplitOptions.RemoveEmptyEntries); // szóközöknél vágunk, az üres darabokat eldobjuk

            foreach (string szo in szavak)
            {
                string tiszta = szo.ToLower().Trim('.', ',', '!', '?'); // kisbetű, és a szélső írásjelek levágása
                if (tiszta != "")
                {
                    if (gyakorisag.ContainsKey(tiszta))
                    {
                        gyakorisag[tiszta]++; // már volt ilyen szó: növeljük a számlálóját
                    }
                    else
                    {
                        gyakorisag[tiszta] = 1; // első előfordulás
                    }
                }
            }

            foreach (KeyValuePair<string, int> par in gyakorisag) // minden kulcs-érték párra egyszer
            {
                Console.WriteLine($"{par.Key}: {par.Value}");
            }

            if (gyakorisag.Count > 0) // üres mondatnál nincs leggyakoribb szó
            {
                string leggyakoribb = LeggyakoribbSzo(gyakorisag);
                Console.WriteLine($"Leggyakoribb szó: {leggyakoribb} ({gyakorisag[leggyakoribb]} előfordulás)");
            }
        }

        // a legtöbbször szereplő szót adja vissza (holtversenynél az, amelyik előbb került a szótárba)
        static string LeggyakoribbSzo(Dictionary<string, int> gyak)
        {
            string legjobb = "";
            int max = 0; // az eddigi legnagyobb gyakoriság
            foreach (KeyValuePair<string, int> par in gyak)
            {
                if (par.Value > max)
                {
                    max = par.Value;
                    legjobb = par.Key;
                }
            }
            return legjobb;
        }
    }
}
