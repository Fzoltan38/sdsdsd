// ======================================================================
// 9. feladat – Vásárlói kosár – MEGOLDÁS
// Nehézség: ★★☆ | Téma: List<int> paraméterként, több paraméter
// ----------------------------------------------------------------------
// FELADAT:
//   Kérj be árakat 0 végjelig, és tedd őket listába. Írd ki a tételeket, a végösszeget,
//   majd kérj be egy határárat, és mondd meg, hány tétel drágább nála.
//
//   ELJÁRÁSOK ÉS FÜGGVÉNYEK:
//     static void Kiir(List<int> arak)
//         eljárás | kapja: az árak listája | nem ad vissza semmit
//     static int Osszeg(List<int> arak)
//         függvény | kapja: az árak listája | visszaadja: a végösszeg
//     static int DragabbDb(List<int> arak, int hatar)
//         függvény | kapja: az árak listája és a határár | visszaadja: a drágább tételek száma
//
// PÉLDA FUTÁS:
//   Ár (0 = vége): 450
//   Ár (0 = vége): 1200
//   Ár (0 = vége): 800
//   Ár (0 = vége): 0
//   Tételek: 450 1200 800
//   Végösszeg: 2450 Ft
//   Határár: 500
//   Ennél drágább tételek száma: 2
//
// Más helyes megoldás is lehet!
// Használat: új Console App projekt (.NET, "Do not use top-level statements"), ez a fájl a Program.cs.
// ======================================================================
namespace Kozep09
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<int> arak = new List<int>();

            Console.Write("Ár (0 = vége): ");
            int ar = Convert.ToInt32(Console.ReadLine());

            while (ar != 0)
            {
                arak.Add(ar);
                Console.Write("Ár (0 = vége): ");
                ar = Convert.ToInt32(Console.ReadLine());
            }

            Kiir(arak);
            Console.WriteLine($"Végösszeg: {Osszeg(arak)} Ft");

            Console.Write("Határár: ");
            int hatar = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine($"Ennél drágább tételek száma: {DragabbDb(arak, hatar)}");
        }

        static void Kiir(List<int> arak)
        {
            Console.Write("Tételek: ");
            foreach (int ar in arak)
            {
                Console.Write(ar + " ");
            }
            Console.WriteLine();
        }

        static int Osszeg(List<int> arak)
        {
            int osszeg = 0;
            foreach (int ar in arak)
            {
                osszeg += ar;
            }
            return osszeg;
        }

        static int DragabbDb(List<int> arak, int hatar)
        {
            int db = 0;
            foreach (int ar in arak)
            {
                if (ar > hatar)
                {
                    db++;
                }
            }
            return db;
        }
    }
}
