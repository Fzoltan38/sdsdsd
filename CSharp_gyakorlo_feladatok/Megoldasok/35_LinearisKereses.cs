// ======================================================================
// 35. feladat – Keresés a tömbben – MEGOLDÁS
// Nehézség: ★★★☆ | Téma: lineáris keresés, break, -1 mint „nincs találat” jelzés
// ----------------------------------------------------------------------
// FELADAT:
//   Töltsd fel véletlen számokkal (1 és 20 között) egy 10 elemű tömböt, majd kérj be egy keresett számot.
//   Írd ki, hogy szerepel-e a tömbben, és ha igen, melyik indexen található az első előfordulása.
//
// PÉLDA FUTÁS:
//   Elemek: 6, 13, 2, 19, 8, 13, 5, 17, 10, 1
//   Keresett szám: 13
//   A(z) 13 első előfordulása: 1. index
//
//   Keresett szám: 4
//   A(z) 4 nincs a tömbben.
//
// A megoldás a gondolatmenetet követő kommentekkel készült. Más helyes megoldás is lehet!
// Használat: új Console App projekt (.NET, "Do not use top-level statements"), ez a fájl a Program.cs.
// ======================================================================
namespace Feladat35
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Random rnd = new Random();
            int[] tomb = new int[10];
            for (int i = 0; i < tomb.Length; i++)
            {
                tomb[i] = rnd.Next(1, 21); // 1 és 20 közötti számok
            }
            Console.WriteLine("Elemek: " + string.Join(", ", tomb));

            Console.Write("Keresett szám: ");
            int keresett = Convert.ToInt32(Console.ReadLine());

            int index = -1; // -1 = még nincs találat (érvényes index sosem lehet negatív)
            for (int i = 0; i < tomb.Length; i++)
            {
                if (tomb[i] == keresett) // egyezés: megvan az első előfordulás
                {
                    index = i; // megjegyezzük a helyét
                    break; // nem keresünk tovább, hiszen csak az első találat kell
                }
            }

            if (index == -1) // a ciklus végigfutott, de nem találtunk semmit
            {
                Console.WriteLine($"A(z) {keresett} nincs a tömbben.");
            }
            else
            {
                Console.WriteLine($"A(z) {keresett} első előfordulása: {index}. index");
            }
        }
    }
}
