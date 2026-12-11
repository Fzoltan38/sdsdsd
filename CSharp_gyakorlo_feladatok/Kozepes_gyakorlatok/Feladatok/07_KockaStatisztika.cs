// ======================================================================
// 7. feladat – Kockadobás-statisztika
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
// TIPP:
//   - Az 1-es dobás a 0. indexre kerül: gyakorisag[dobas - 1]++
//   - rnd.Next(1, 7) ad 1 és 6 közötti számot.
// Használat: új Console App projekt (.NET, "Do not use top-level statements"), ez a fájl a Program.cs.
// ======================================================================
namespace Kozep07
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // TODO: ide írd a megoldást
        }

        static int[] Dobasok(int darab)
        {
            return new int[6]; // TODO
        }

        static void Diagram(int[] gyakorisag)
        {
            // TODO
        }

        static int Leggyakoribb(int[] gyakorisag)
        {
            return 0; // TODO
        }
    }
}
