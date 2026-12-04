// ======================================================================
// 39. feladat – Szétválogatás páros és páratlan listába – MEGOLDÁS
// Nehézség: ★★★☆ | Téma: List<int>, foreach, több lista kezelése
// ----------------------------------------------------------------------
// FELADAT:
//   Töltsd fel véletlen számokkal (1 és 50 között) egy 12 elemű List<int> listát.
//   Készíts belőle két új listát: az egyikbe a páros, a másikba a páratlan elemek kerüljenek.
//   Írd ki mindhárom listát, és a két új lista elemszámát.
//
// PÉLDA FUTÁS:
//   Számok: 17, 4, 30, 25, 8, 11, 42, 3, 36, 9, 14, 21
//   Párosak (6 db): 4, 30, 8, 42, 36, 14
//   Páratlanok (6 db): 17, 25, 11, 3, 9, 21
//
// A megoldás a gondolatmenetet követő kommentekkel készült. Más helyes megoldás is lehet!
// Használat: új Console App projekt (.NET, "Do not use top-level statements"), ez a fájl a Program.cs.
// ======================================================================
namespace Feladat39
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Random rnd = new Random();
            List<int> szamok = new List<int>();
            List<int> parosak = new List<int>(); // ide gyűjtjük a páros elemeket
            List<int> paratlanok = new List<int>(); // ide a páratlanokat

            for (int i = 0; i < 12; i++)
            {
                szamok.Add(rnd.Next(1, 51)); // a lista nő, nem kell előre megadni a méretét
            }

            foreach (int szam in szamok) // minden elemet pontosan egyszer vizsgálunk
            {
                if (szam % 2 == 0)
                {
                    parosak.Add(szam);
                }
                else
                {
                    paratlanok.Add(szam);
                }
            }

            Console.WriteLine("Számok: " + string.Join(", ", szamok));
            Console.WriteLine("Párosak (" + parosak.Count + " db): " + string.Join(", ", parosak));
            Console.WriteLine("Páratlanok (" + paratlanok.Count + " db): " + string.Join(", ", paratlanok));
        }
    }
}
