// ======================================================================
// 5. feladat – Névsor – MEGOLDÁS
// Nehézség: ★☆☆ | Téma: string[] tömb, for ciklus
// ----------------------------------------------------------------------
// FELADAT:
//   Hozz létre egy tömböt 5 névvel (Anna, Bence, Csilla, Dani, Emma).
//   Írd ki a neveket sorszámozva, egymás alá.
//
// PÉLDA FUTÁS:
//   1. Anna
//   2. Bence
//   3. Csilla
//   4. Dani
//   5. Emma
//
// Más helyes megoldás is lehet!
// Használat: új Console App projekt (.NET, "Do not use top-level statements"), ez a fájl a Program.cs.
// ======================================================================
namespace Alap05
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] nevek = { "Anna", "Bence", "Csilla", "Dani", "Emma" };

            for (int i = 0; i < nevek.Length; i++)
            {
                Console.WriteLine($"{i + 1}. {nevek[i]}");
            }
        }
    }
}
