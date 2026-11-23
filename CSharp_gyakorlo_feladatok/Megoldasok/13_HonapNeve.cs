// ======================================================================
// 13. feladat – A hónap neve – MEGOLDÁS
// Nehézség: ★★☆☆ | Téma: switch, case, break, default
// ----------------------------------------------------------------------
// FELADAT:
//   Kérj be egy egész számot 1 és 12 között, és írd ki a hónap nevét switch szerkezettel.
//   Más számra írd ki: Nincs ilyen hónap.
//
// PÉLDA FUTÁS:
//   Hanyadik hónap? 3
//   Március
//
// A megoldás a gondolatmenetet követő kommentekkel készült. Más helyes megoldás is lehet!
// Használat: új Console App projekt (.NET, "Do not use top-level statements"), ez a fájl a Program.cs.
// ======================================================================
namespace Feladat13
{
    internal class Program
    {
        static void Main(string[] args)
        {
            byte honap; // 0 … 255 elég

            Console.Write("Hanyadik hónap? ");
            honap = Convert.ToByte(Console.ReadLine());

            switch (honap) // a honap értéke dönti el, melyik ág fut le
            {
                case 1: { Console.WriteLine("Január"); break; }
                case 2: { Console.WriteLine("Február"); break; }
                case 3: { Console.WriteLine("Március"); break; }
                case 4: { Console.WriteLine("Április"); break; }
                case 5: { Console.WriteLine("Május"); break; }
                case 6: { Console.WriteLine("Június"); break; }
                case 7: { Console.WriteLine("Július"); break; }
                case 8: { Console.WriteLine("Augusztus"); break; }
                case 9: { Console.WriteLine("Szeptember"); break; }
                case 10: { Console.WriteLine("Október"); break; }
                case 11: { Console.WriteLine("November"); break; }
                case 12: { Console.WriteLine("December"); break; }
                default: { Console.WriteLine("Nincs ilyen hónap"); break; } // minden más szám
            }
        }
    }
}
