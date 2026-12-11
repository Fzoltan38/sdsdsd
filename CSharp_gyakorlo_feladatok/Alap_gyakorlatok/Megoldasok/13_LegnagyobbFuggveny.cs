// ======================================================================
// 13. feladat – A tömb legnagyobb eleme – MEGOLDÁS
// Nehézség: ★★★ | Téma: függvény tömb paraméterrel, maximumkeresés
// ----------------------------------------------------------------------
// FELADAT:
//   Írj egy Legnagyobb(int[] t) függvényt, amely visszaadja a tömb legnagyobb elemét.
//   A Main-ben próbáld ki ezzel a tömbbel: { 12, 45, 7, 38, 20 }.
//
// PÉLDA FUTÁS:
//   A legnagyobb elem: 45
//
// Más helyes megoldás is lehet!
// Használat: új Console App projekt (.NET, "Do not use top-level statements"), ez a fájl a Program.cs.
// ======================================================================
namespace Alap13
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] szamok = { 12, 45, 7, 38, 20 };

            Console.WriteLine($"A legnagyobb elem: {Legnagyobb(szamok)}");
        }

        static int Legnagyobb(int[] t)
        {
            int max = t[0]; // az első elemmel indulunk

            for (int i = 1; i < t.Length; i++)
            {
                if (t[i] > max)
                {
                    max = t[i];
                }
            }

            return max;
        }
    }
}
