// ======================================================================
// 37. feladat – Lista építése és törlés – MEGOLDÁS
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
// A megoldás a gondolatmenetet követő kommentekkel készült. Más helyes megoldás is lehet!
// Használat: új Console App projekt (.NET, "Do not use top-level statements"), ez a fájl a Program.cs.
// ======================================================================
namespace Feladat37
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<int> lista = new List<int>(); // üres lista, a mérete szabadon nő
            int szam;

            do
            {
                Console.Write("Szám (0 = vége): ");
                szam = Convert.ToInt32(Console.ReadLine());
                if (szam != 0) // a 0 csak jelzés a végére, nem kerül bele a listába
                {
                    lista.Add(szam);
                }
            } while (szam != 0);

            Console.WriteLine($"Elemek száma: {lista.Count}"); // listánál a Count, tömbnél a Length
            Console.WriteLine("Lista: " + string.Join(", ", lista));

            for (int i = lista.Count - 1; i >= 0; i--) // hátulról előre: a törlés a még nem vizsgált elemeket nem tolja el
            {
                if (lista[i] < 0)
                {
                    lista.RemoveAt(i); // az i. elem törlése
                }
            }
            // ugyanez egy sorban: lista.RemoveAll(x => x < 0);

            Console.WriteLine("Negatívok törlése után: " + string.Join(", ", lista));
            Console.WriteLine($"Elemek száma: {lista.Count}");
        }
    }
}
