// ======================================================================
// 45. feladat – ref és out paraméterek – MEGOLDÁS
// Nehézség: ★★★★ | Téma: ref, out, érték szerinti és referencia szerinti átadás
// ----------------------------------------------------------------------
// FELADAT:
//   Írj egy static void Csere(ref int a, ref int b) eljárást, amely felcseréli a két kapott változó értékét.
//   Írj egy static void Rendez(int[] t) eljárást, amely buborékrendezéssel rendezi a tömböt, és a cseréhez a Csere eljárást használja.
//   Írj egy static void MinMax(int[] t, out int min, out int max) eljárást, amely out paraméterekben adja vissza a legkisebb és legnagyobb elemet.
//   A TombKiir eljárást megkapod. A Main-ben próbáld ki az x = 3, y = 8 változókkal és a { 9, 4, 7, 1, 6 } tömbbel.
//
// PÉLDA FUTÁS:
//   Csere előtt: x = 3, y = 8
//   Csere után: x = 8, y = 3
//   Rendezés előtt: 9, 4, 7, 1, 6
//   Rendezés után: 1, 4, 6, 7, 9
//   Legkisebb: 1, legnagyobb: 9
//
// A megoldás a gondolatmenetet követő kommentekkel készült. Más helyes megoldás is lehet!
// Használat: új Console App projekt (.NET, "Do not use top-level statements"), ez a fájl a Program.cs.
// ======================================================================
namespace Feladat45
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int x = 3;
            int y = 8;
            Console.WriteLine($"Csere előtt: x = {x}, y = {y}");
            Csere(ref x, ref y); // ref: nem a másolatot, hanem magukat a változókat kapja meg az eljárás
            Console.WriteLine($"Csere után: x = {x}, y = {y}");

            int[] tomb = { 9, 4, 7, 1, 6 };
            Console.Write("Rendezés előtt: ");
            TombKiir(tomb);
            Rendez(tomb);
            Console.Write("Rendezés után: ");
            TombKiir(tomb);

            int legkisebb;
            int legnagyobb;
            MinMax(tomb, out legkisebb, out legnagyobb); // az eljárás két értéket ad vissza az out paramétereken keresztül
            Console.WriteLine($"Legkisebb: {legkisebb}, legnagyobb: {legnagyobb}");
        }

        // ezt az eljárást megkaptuk
        static void TombKiir(int[] t)
        {
            Console.WriteLine(string.Join(", ", t));
        }

        // két változó értékének cseréje: a ref miatt az eredeti változók változnak meg
        static void Csere(ref int a, ref int b)
        {
            int seged = a;
            a = b;
            b = seged;
        }

        // buborékrendezés, a cseréhez a Csere eljárást használja
        static void Rendez(int[] t)
        {
            for (int i = 0; i < t.Length - 1; i++)
            {
                for (int j = 0; j < t.Length - 1 - i; j++)
                {
                    if (t[j] > t[j + 1])
                    {
                        Csere(ref t[j], ref t[j + 1]); // a tömb elemei is átadhatók ref-fel
                    }
                }
            }
        }

        // két értéket ad vissza out paraméterekben
        static void MinMax(int[] t, out int min, out int max)
        {
            min = t[0]; // az out paramétereknek értéket kell adni, mielőtt az eljárás véget ér
            max = t[0];
            for (int i = 1; i < t.Length; i++)
            {
                if (t[i] < min)
                {
                    min = t[i];
                }
                if (t[i] > max)
                {
                    max = t[i];
                }
            }
        }
    }
}
