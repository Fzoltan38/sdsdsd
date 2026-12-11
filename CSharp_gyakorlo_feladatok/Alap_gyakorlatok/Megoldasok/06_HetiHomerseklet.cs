// ======================================================================
// 6. feladat – Heti hőmérsékletek – MEGOLDÁS
// Nehézség: ★★☆ | Téma: int[] tömb, bekérés ciklussal, megszámlálás
// ----------------------------------------------------------------------
// FELADAT:
//   Kérj be 7 napi hőmérsékletet egy tömbbe.
//   Számold meg és írd ki, hány napon volt 20 foknál melegebb.
//
// PÉLDA FUTÁS:
//   1. nap: 18
//   2. nap: 22
//   3. nap: 25
//   4. nap: 19
//   5. nap: 21
//   6. nap: 15
//   7. nap: 20
//   20 foknál melegebb napok száma: 3
//
// Más helyes megoldás is lehet!
// Használat: új Console App projekt (.NET, "Do not use top-level statements"), ez a fájl a Program.cs.
// ======================================================================
namespace Alap06
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] fokok = new int[7];

            // feltöltés
            for (int i = 0; i < fokok.Length; i++)
            {
                Console.Write($"{i + 1}. nap: ");
                fokok[i] = Convert.ToInt32(Console.ReadLine());
            }

            // megszámlálás
            int db = 0;
            foreach (int fok in fokok)
            {
                if (fok > 20)
                {
                    db++;
                }
            }

            Console.WriteLine($"20 foknál melegebb napok száma: {db}");
        }
    }
}
