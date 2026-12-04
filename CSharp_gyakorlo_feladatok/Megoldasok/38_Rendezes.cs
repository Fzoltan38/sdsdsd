// ======================================================================
// 38. feladat – Rendezés buborékrendezéssel – MEGOLDÁS
// Nehézség: ★★★★ | Téma: egymásba ágyazott for, elemcsere, tömb másolása, Array.Sort
// ----------------------------------------------------------------------
// FELADAT:
//   Töltsd fel véletlen számokkal (1 és 99 között) egy 8 elemű tömböt.
//   Rendezd növekvő sorrendbe saját kézzel megírt buborékrendezéssel.
//   Ellenőrzésként készíts másolatot a rendezés előtt, rendezd az Array.Sort-tal, és hasonlítsd össze a két tömböt.
//
// PÉLDA FUTÁS:
//   Rendezés előtt: 5, 2, 9, 1, 7, 3, 8, 4
//   Rendezés után: 1, 2, 3, 4, 5, 7, 8, 9
//   Ellenőrzés az Array.Sort-tal: egyezik
//
// A megoldás a gondolatmenetet követő kommentekkel készült. Más helyes megoldás is lehet!
// Használat: új Console App projekt (.NET, "Do not use top-level statements"), ez a fájl a Program.cs.
// ======================================================================
namespace Feladat38
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Random rnd = new Random();
            int[] tomb = new int[8];
            for (int i = 0; i < tomb.Length; i++)
            {
                tomb[i] = rnd.Next(1, 100);
            }
            int[] masolat = (int[])tomb.Clone(); // valódi másolat, a rendezés előtt készítjük
            Console.WriteLine("Rendezés előtt: " + string.Join(", ", tomb));

            for (int i = 0; i < tomb.Length - 1; i++) // minden körben a legnagyobb elem "felbuborékol" a végére
            {
                for (int j = 0; j < tomb.Length - 1 - i; j++) // a vége felé már rendezett rész van, azt nem nézzük
                {
                    if (tomb[j] > tomb[j + 1]) // rossz sorrendű szomszédok: csere
                    {
                        int seged = tomb[j];
                        tomb[j] = tomb[j + 1];
                        tomb[j + 1] = seged;
                    }
                }
            }
            Console.WriteLine("Rendezés után: " + string.Join(", ", tomb));

            Array.Sort(masolat); // a beépített rendezés a másolaton

            bool egyezik = true; // addig igaz, amíg nem találunk eltérést
            for (int i = 0; i < tomb.Length; i++)
            {
                if (tomb[i] != masolat[i])
                {
                    egyezik = false;
                }
            }
            Console.WriteLine("Ellenőrzés az Array.Sort-tal: " + (egyezik ? "egyezik" : "nem egyezik"));
        }
    }
}
