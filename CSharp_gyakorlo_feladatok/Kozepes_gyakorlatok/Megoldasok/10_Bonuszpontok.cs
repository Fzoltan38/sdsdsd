// ======================================================================
// 10. feladat – Bónuszpontok – MEGOLDÁS
// Nehézség: ★★★ | Téma: érték és tömb átadása paraméterben
// ----------------------------------------------------------------------
// FELADAT:
//   Adott: nevek { "Anna", "Bence", "Csilla", "Dani" }, pontok { 62, 88, 45, 74 }.
//   Írd ki az eredményeket, kérj be egy bónuszpontszámot, add hozzá mindenkihez (legfeljebb 100 lehet),
//   írd ki újra, végül írd ki a legjobb versenyző nevét.
//
//   ELJÁRÁSOK ÉS FÜGGVÉNYEK:
//     static void Kiir(string[] nevek, int[] pontok)
//         eljárás | kapja: a nevek és a pontok | nem ad vissza semmit
//     static void Bonusz(int[] pontok, int plusz)
//         eljárás | kapja: a pontok és a bónusz | nem ad vissza semmit
//     static int LegjobbIndex(int[] pontok)
//         függvény | kapja: a pontok | visszaadja: a legjobb pontszám indexe
//
// PÉLDA FUTÁS:
//   Anna: 62
//   Bence: 88
//   Csilla: 45
//   Dani: 74
//   Bónusz: 15
//   Anna: 77
//   Bence: 100
//   Csilla: 60
//   Dani: 89
//   A legjobb: Bence
//
// Más helyes megoldás is lehet!
// Használat: új Console App projekt (.NET, "Do not use top-level statements"), ez a fájl a Program.cs.
// ======================================================================
namespace Kozep10
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] nevek = { "Anna", "Bence", "Csilla", "Dani" };
            int[] pontok = { 62, 88, 45, 74 };

            Kiir(nevek, pontok);

            Console.Write("Bónusz: ");
            int plusz = Convert.ToInt32(Console.ReadLine());

            Bonusz(pontok, plusz);
            Kiir(nevek, pontok);

            int legjobb = LegjobbIndex(pontok);
            Console.WriteLine($"A legjobb: {nevek[legjobb]}");
        }

        static void Kiir(string[] nevek, int[] pontok)
        {
            for (int i = 0; i < nevek.Length; i++)
            {
                Console.WriteLine($"{nevek[i]}: {pontok[i]}");
            }
        }

        static void Bonusz(int[] pontok, int plusz)
        {
            for (int i = 0; i < pontok.Length; i++)
            {
                pontok[i] += plusz;
                if (pontok[i] > 100)
                {
                    pontok[i] = 100;
                }
            }
        }

        static int LegjobbIndex(int[] pontok)
        {
            int max = 0;
            for (int i = 1; i < pontok.Length; i++)
            {
                if (pontok[i] > pontok[max])
                {
                    max = i;
                }
            }
            return max;
        }
    }
}
