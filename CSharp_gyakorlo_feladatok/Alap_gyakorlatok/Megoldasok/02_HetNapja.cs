// ======================================================================
// 2. feladat – A hét napja – MEGOLDÁS
// Nehézség: ★☆☆ | Téma: switch
// ----------------------------------------------------------------------
// FELADAT:
//   Kérj be egy számot 1 és 7 között, és írd ki a hét megfelelő napját.
//   Más szám esetén írd ki: "Nincs ilyen nap!".
//
// PÉLDA FUTÁS:
//   Add meg a nap sorszámát (1-7): 3
//   Szerda
//
// Más helyes megoldás is lehet!
// Használat: új Console App projekt (.NET, "Do not use top-level statements"), ez a fájl a Program.cs.
// ======================================================================
namespace Alap02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Add meg a nap sorszámát (1-7): ");
            int nap = Convert.ToInt32(Console.ReadLine());

            switch (nap)
            {
                case 1: Console.WriteLine("Hétfő"); break;
                case 2: Console.WriteLine("Kedd"); break;
                case 3: Console.WriteLine("Szerda"); break;
                case 4: Console.WriteLine("Csütörtök"); break;
                case 5: Console.WriteLine("Péntek"); break;
                case 6: Console.WriteLine("Szombat"); break;
                case 7: Console.WriteLine("Vasárnap"); break;
                default: Console.WriteLine("Nincs ilyen nap!"); break;
            }
        }
    }
}
