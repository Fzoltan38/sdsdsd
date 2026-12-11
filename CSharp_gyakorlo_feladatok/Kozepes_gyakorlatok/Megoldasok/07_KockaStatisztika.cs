// ======================================================================
// 7. feladat – Kockadobás-statisztika – MEGOLDÁS
// Nehézség: ★★★ | Téma: Random, gyakoriság-tömb, oszlopdiagram
// ----------------------------------------------------------------------
// FELADAT:
//   Dobj egy dobókockával 60-szor. Számold meg egy tömbben, melyik szám hányszor jött ki,
//   rajzold ki csillagokkal, és írd ki a leggyakoribb számot.
//
//   ELJÁRÁSOK ÉS FÜGGVÉNYEK:
//     static int[] Dobasok(int darab)
//         függvény | kapja: a dobások száma | visszaadja: 6 elemű tömb: melyik szám hányszor jött ki
//     static void Diagram(int[] gyakorisag)
//         eljárás | kapja: a gyakoriság-tömb | nem ad vissza semmit
//     static int Leggyakoribb(int[] gyakorisag)
//         függvény | kapja: a gyakoriság-tömb | visszaadja: a leggyakoribb dobás (1–6)
//
// PÉLDA FUTÁS:
//   (véletlen, a te futásod eltérhet)
//   1: ********* (9)
//   2: *********** (11)
//   3: ******** (8)
//   4: ************* (13)
//   5: ********** (10)
//   6: ********* (9)
//   Leggyakoribb: 4
//
// Más helyes megoldás is lehet!
// Használat: új Console App projekt (.NET, "Do not use top-level statements"), ez a fájl a Program.cs.
// ======================================================================
namespace Kozep07
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] gyakorisag = Dobasok(60);

            Diagram(gyakorisag);
            Console.WriteLine($"Leggyakoribb: {Leggyakoribb(gyakorisag)}");
        }

        static int[] Dobasok(int darab)
        {
            Random rnd = new Random();
            int[] gyakorisag = new int[6];

            for (int i = 0; i < darab; i++)
            {
                int dobas = rnd.Next(1, 7);
                gyakorisag[dobas - 1]++;
            }
            return gyakorisag;
        }

        static void Diagram(int[] gyakorisag)
        {
            for (int i = 0; i < gyakorisag.Length; i++)
            {
                Console.Write($"{i + 1}: ");
                for (int j = 0; j < gyakorisag[i]; j++)
                {
                    Console.Write("*");
                }
                Console.WriteLine($" ({gyakorisag[i]})");
            }
        }

        static int Leggyakoribb(int[] gyakorisag)
        {
            int max = 0;
            for (int i = 1; i < gyakorisag.Length; i++)
            {
                if (gyakorisag[i] > gyakorisag[max])
                {
                    max = i;
                }
            }
            return max + 1; // index -> kocka száma
        }
    }
}
