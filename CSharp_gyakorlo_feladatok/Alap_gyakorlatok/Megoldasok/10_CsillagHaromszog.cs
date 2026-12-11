// ======================================================================
// 10. feladat – Csillag háromszög – MEGOLDÁS
// Nehézség: ★★☆ | Téma: eljárás paraméterrel, for ciklus
// ----------------------------------------------------------------------
// FELADAT:
//   Írj egy CsillagSor(int darab) eljárást, amely egy sorba annyi csillagot ír, amennyit megadsz.
//   A Main-ben kérj be egy magasságot, és az eljárás segítségével rajzolj háromszöget.
//
// PÉLDA FUTÁS:
//   Magasság: 4
//   *
//   **
//   ***
//   ****
//
// Más helyes megoldás is lehet!
// Használat: új Console App projekt (.NET, "Do not use top-level statements"), ez a fájl a Program.cs.
// ======================================================================
namespace Alap10
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Magasság: ");
            int magassag = Convert.ToInt32(Console.ReadLine());

            for (int i = 1; i <= magassag; i++)
            {
                CsillagSor(i); // az i. sorba i darab csillag kerül
            }
        }

        static void CsillagSor(int darab)
        {
            for (int i = 0; i < darab; i++)
            {
                Console.Write("*");
            }
            Console.WriteLine();
        }
    }
}
