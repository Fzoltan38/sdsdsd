// ======================================================================
// 18. feladat – Egyszerű kalkulátor – MEGOLDÁS
// Nehézség: ★★★☆ | Téma: switch szöveggel, try – catch, osztás nullával
// ----------------------------------------------------------------------
// FELADAT:
//   Kérj be két egész számot és egy műveleti jelet (+, -, *, /), majd írd ki az eredményt switch szerkezettel.
//   Nullával osztásra írd ki: Nullával nem osztunk. Ismeretlen műveleti jelre: Ismeretlen művelet.
//   Hibás szám beírásakor a catch ág írja ki a hibaüzenetet.
//
// PÉLDA FUTÁS:
//   Első szám: 9
//   Második szám: 4
//   Művelet (+ - * /): /
//   9 / 4 = 2,25
//
// A megoldás a gondolatmenetet követő kommentekkel készült. Más helyes megoldás is lehet!
// Használat: új Console App projekt (.NET, "Do not use top-level statements"), ez a fájl a Program.cs.
// ======================================================================
namespace Feladat18
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                int a;
                int b;
                string? muvelet;

                Console.Write("Első szám: ");
                a = Convert.ToInt32(Console.ReadLine());
                Console.Write("Második szám: ");
                b = Convert.ToInt32(Console.ReadLine());
                Console.Write("Művelet (+ - * /): ");
                muvelet = Console.ReadLine();

                switch (muvelet) // a switch szöveggel is működik
                {
                    case "+": { Console.WriteLine($"{a} + {b} = {a + b}"); break; }
                    case "-": { Console.WriteLine($"{a} - {b} = {a - b}"); break; }
                    case "*": { Console.WriteLine($"{a} * {b} = {a * b}"); break; }
                    case "/":
                        {
                            if (b == 0) // nullával nem lehet osztani, ezt előre kiszűrjük
                            {
                                Console.WriteLine("Nullával nem osztunk");
                            }
                            else
                            {
                                Console.WriteLine($"{a} / {b} = {(double)a / b}");
                            }
                            break;
                        }
                    default: { Console.WriteLine("Ismeretlen művelet"); break; }
                }
            }
            catch (Exception kivetel) // pl. ha számnak betűt írtak
            {
                Console.WriteLine(kivetel.Message); // a kivétel hibaüzenete
            }
        }
    }
}
