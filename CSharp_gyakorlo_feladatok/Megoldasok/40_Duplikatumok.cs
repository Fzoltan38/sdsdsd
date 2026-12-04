// ======================================================================
// 40. feladat – Többször szereplő elemek – MEGOLDÁS
// Nehézség: ★★★★ | Téma: egymásba ágyazott ciklusok, számlálás, első előfordulás vizsgálata
// ----------------------------------------------------------------------
// FELADAT:
//   Adott a tömb: { 4, 7, 4, 1, 7, 4, 9, 1 }.
//   Írd ki azokat az értékeket, amelyek legalább kétszer szerepelnek, mindegyiket csak egyszer, és azt is, hogy hányszor szerepel.
//
// PÉLDA FUTÁS:
//   4 – 3-szor szerepel
//   7 – 2-szer szerepel
//   1 – 2-szer szerepel
//
// A megoldás a gondolatmenetet követő kommentekkel készült. Más helyes megoldás is lehet!
// Használat: új Console App projekt (.NET, "Do not use top-level statements"), ez a fájl a Program.cs.
// ======================================================================
namespace Feladat40
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] tomb = { 4, 7, 4, 1, 7, 4, 9, 1 };

            for (int i = 0; i < tomb.Length; i++)
            {
                // 1) volt-e már ilyen érték előttem? Ha igen, ezt az értéket már feldolgoztuk
                bool mar = false;
                for (int k = 0; k < i; k++)
                {
                    if (tomb[k] == tomb[i])
                    {
                        mar = true;
                    }
                }

                if (!mar) // csak az első előfordulásnál foglalkozunk az értékkel
                {
                    // 2) megszámoljuk, hányszor szerepel az egész tömbben
                    int db = 0;
                    for (int j = 0; j < tomb.Length; j++)
                    {
                        if (tomb[j] == tomb[i])
                        {
                            db++;
                        }
                    }

                    if (db >= 2) // csak a legalább kétszer szereplők érdekelnek
                    {
                        Console.WriteLine($"{tomb[i]} – {db}-szor szerepel");
                    }
                }
            }
        }
    }
}
