// ======================================================================
// 34. feladat – Páros elemek – MEGOLDÁS
// Nehézség: ★★☆☆ | Téma: szűrés tömbben, számlálás, % (osztási maradék)
// ----------------------------------------------------------------------
// FELADAT:
//   Töltsd fel véletlen számokkal (1 és 50 között) egy 10 elemű tömböt.
//   Írd ki a páros elemeket egy sorban, majd azt, hogy hány páros elem van.
//
// PÉLDA FUTÁS:
//   Elemek: 14, 7, 22, 9, 31, 40, 5, 18, 27, 2
//   Páros elemek: 14 22 40 18 2
//   Számuk: 5
//
// A megoldás a gondolatmenetet követő kommentekkel készült. Más helyes megoldás is lehet!
// Használat: új Console App projekt (.NET, "Do not use top-level statements"), ez a fájl a Program.cs.
// ======================================================================
namespace Feladat34
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Random rnd = new Random();
            int[] tomb = new int[10];
            for (int i = 0; i < tomb.Length; i++)
            {
                tomb[i] = rnd.Next(1, 51);
            }
            Console.WriteLine("Elemek: " + string.Join(", ", tomb));

            int darab = 0; // számláló a páros elemekhez
            Console.Write("Páros elemek:");
            for (int i = 0; i < tomb.Length; i++)
            {
                if (tomb[i] % 2 == 0) // a páros számok maradéka 2-vel osztva 0
                {
                    darab++; // találtunk egyet, számoljuk
                    Console.Write($" {tomb[i]}"); // közben ki is írjuk
                }
            }
            Console.WriteLine(); // sortörés a felsorolás után
            Console.WriteLine($"Számuk: {darab}");
        }
    }
}
