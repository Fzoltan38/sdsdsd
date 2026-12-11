// ======================================================================
// 14. feladat – Ki ment át? – MEGOLDÁS
// Nehézség: ★★★ | Téma: List<int>, függvény listával, eljárás
// ----------------------------------------------------------------------
// FELADAT:
//   Adottak a pontszámok: 34, 78, 51, 90, 45, 66.
//   Írj egy Atmentek(List<int> pontok) függvényt, amely új listában adja vissza az 50 vagy több pontot elérőket.
//   Írj egy Kiir(List<int> lista) eljárást, amely egy sorban kiírja a lista elemeit.
//
// PÉLDA FUTÁS:
//   Átment pontszámok:
//   78 51 90 66
//   Létszám: 4
//
// Más helyes megoldás is lehet!
// Használat: új Console App projekt (.NET, "Do not use top-level statements"), ez a fájl a Program.cs.
// ======================================================================
namespace Alap14
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<int> pontok = new List<int> { 34, 78, 51, 90, 45, 66 };

            List<int> jok = Atmentek(pontok);

            Console.WriteLine("Átment pontszámok:");
            Kiir(jok);
            Console.WriteLine($"Létszám: {jok.Count}");
        }

        static List<int> Atmentek(List<int> pontok)
        {
            List<int> eredmeny = new List<int>();

            foreach (int pont in pontok)
            {
                if (pont >= 50)
                {
                    eredmeny.Add(pont);
                }
            }

            return eredmeny;
        }

        static void Kiir(List<int> lista)
        {
            foreach (int elem in lista)
            {
                Console.Write(elem + " ");
            }
            Console.WriteLine();
        }
    }
}
