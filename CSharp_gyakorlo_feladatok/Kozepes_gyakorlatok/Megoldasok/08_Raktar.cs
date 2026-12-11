// ======================================================================
// 8. feladat – Raktárkészlet – MEGOLDÁS
// Nehézség: ★★★ | Téma: tömb paraméterek, bool visszatérés
// ----------------------------------------------------------------------
// FELADAT:
//   Adott: termékek { "alma", "körte", "szilva" }, készlet { 10, 5, 8 }.
//   Írd ki a készletet, kérj be egy terméknevet és egy darabszámot, add el, majd írd ki újra a készletet.
//
//   ELJÁRÁSOK ÉS FÜGGVÉNYEK:
//     static void Listaz(string[] nevek, int[] keszlet)
//         eljárás | kapja: a nevek és a készlet | nem ad vissza semmit
//     static int Keres(string[] nevek, string nev)
//         függvény | kapja: a nevek és a keresett név | visszaadja: az index, vagy -1
//     static bool Elad(int[] keszlet, int index, int darab)
//         függvény | kapja: a készlet, a termék indexe, a darabszám | visszaadja: true, ha sikerült az eladás
//
// PÉLDA FUTÁS:
//   alma: 10 db
//   körte: 5 db
//   szilva: 8 db
//   Termék: körte
//   Darab: 3
//   Sikeres eladás.
//   alma: 10 db
//   körte: 2 db
//   szilva: 8 db
//
// Más helyes megoldás is lehet!
// Használat: új Console App projekt (.NET, "Do not use top-level statements"), ez a fájl a Program.cs.
// ======================================================================
namespace Kozep08
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] nevek = { "alma", "körte", "szilva" };
            int[] keszlet = { 10, 5, 8 };

            Listaz(nevek, keszlet);

            Console.Write("Termék: ");
            string nev = Console.ReadLine();
            Console.Write("Darab: ");
            int darab = Convert.ToInt32(Console.ReadLine());

            int index = Keres(nevek, nev);

            if (Elad(keszlet, index, darab))
            {
                Console.WriteLine("Sikeres eladás.");
            }
            else
            {
                Console.WriteLine("Nem sikerült az eladás.");
            }

            Listaz(nevek, keszlet);
        }

        static void Listaz(string[] nevek, int[] keszlet)
        {
            for (int i = 0; i < nevek.Length; i++)
            {
                Console.WriteLine($"{nevek[i]}: {keszlet[i]} db");
            }
        }

        static int Keres(string[] nevek, string nev)
        {
            for (int i = 0; i < nevek.Length; i++)
            {
                if (nevek[i] == nev)
                {
                    return i;
                }
            }
            return -1;
        }

        static bool Elad(int[] keszlet, int index, int darab)
        {
            if (index == -1 || darab <= 0 || darab > keszlet[index])
            {
                return false;
            }
            keszlet[index] -= darab;
            return true;
        }
    }
}
