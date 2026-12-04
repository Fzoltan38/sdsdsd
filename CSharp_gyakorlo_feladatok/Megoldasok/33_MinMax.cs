// ======================================================================
// 33. feladat – Legkisebb és legnagyobb elem – MEGOLDÁS
// Nehézség: ★★★☆ | Téma: kereséstétel tömbben, min/max kiválasztás, index tárolása
// ----------------------------------------------------------------------
// FELADAT:
//   Töltsd fel véletlen számokkal (1 és 99 között) egy 8 elemű tömböt.
//   Keresd meg a legkisebb és a legnagyobb elemet, és írd ki az értéküket és az indexüket is.
//   Ne használd a Math.Min / Math.Max / Array.Min megoldásait, a ciklust írd meg magad.
//
// PÉLDA FUTÁS:
//   Elemek: 27, 64, 9, 81, 45, 3, 72, 36
//   Legkisebb: 3 (index: 5)
//   Legnagyobb: 81 (index: 3)
//
// A megoldás a gondolatmenetet követő kommentekkel készült. Más helyes megoldás is lehet!
// Használat: új Console App projekt (.NET, "Do not use top-level statements"), ez a fájl a Program.cs.
// ======================================================================
namespace Feladat33
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Random rnd = new Random();
            int[] tomb = new int[8];
            for (int i = 0; i < tomb.Length; i++)
            {
                tomb[i] = rnd.Next(1, 100); // 1 és 99 közötti számok
            }
            Console.WriteLine("Elemek: " + string.Join(", ", tomb));

            int min = tomb[0]; // kiindulásnak az első elem: így nem kell találgatni a kezdőértéket
            int max = tomb[0];
            int minIndex = 0; // az eddigi legkisebb helye
            int maxIndex = 0; // az eddigi legnagyobb helye

            for (int i = 1; i < tomb.Length; i++) // az első elemet már "ismerjük", ezért 1-ről indulunk
            {
                if (tomb[i] < min) // kisebbet találtunk: frissítjük az értéket és a helyét is
                {
                    min = tomb[i];
                    minIndex = i;
                }
                if (tomb[i] > max) // külön if, mert ugyanaz az elem nem lehet egyszerre kisebb és nagyobb
                {
                    max = tomb[i];
                    maxIndex = i;
                }
            }

            Console.WriteLine($"Legkisebb: {min} (index: {minIndex})");
            Console.WriteLine($"Legnagyobb: {max} (index: {maxIndex})");
        }
    }
}
