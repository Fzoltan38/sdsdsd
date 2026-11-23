// ======================================================================
// 30. feladat – Menüs program – MEGOLDÁS
// Nehézség: ★★★★ | Téma: do – while, switch, try – catch együtt
// ----------------------------------------------------------------------
// FELADAT:
//   Készíts menüs programot, ami addig fut, amíg a felhasználó a 0-t nem választja:
//   1 – két szám összeadása, 2 – két szám szorzása, 3 – páros/páratlan vizsgálat, 0 – kilépés.
//   Ismeretlen menüpontra írd ki: Ismeretlen menüpont. A hibás számbevitelt try – catch kezelje (a program ne álljon le).
//
// PÉLDA FUTÁS:
//   1 – Összeadás  2 – Szorzás  3 – Páros/páratlan  0 – Kilépés
//   Választás: 2
//   Első szám: 6
//   Második szám: 7
//   Szorzat: 42
//   (a menü újra megjelenik, 0-ra a program véget ér)
//
// A megoldás a gondolatmenetet követő kommentekkel készült. Más helyes megoldás is lehet!
// Használat: új Console App projekt (.NET, "Do not use top-level statements"), ez a fájl a Program.cs.
// ======================================================================
namespace Feladat30
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int valasztas = -1; // kezdőérték, ami nem 0, így a ciklus biztosan elindul

            do
            {
                Console.WriteLine("1 – Összeadás  2 – Szorzás  3 – Páros/páratlan  0 – Kilépés");
                try // a hibás bevitel itt ne állítsa le az egész programot
                {
                    Console.Write("Választás: ");
                    valasztas = Convert.ToInt32(Console.ReadLine());

                    switch (valasztas)
                    {
                        case 1:
                            {
                                Console.Write("Első szám: ");
                                int a = Convert.ToInt32(Console.ReadLine());
                                Console.Write("Második szám: ");
                                int b = Convert.ToInt32(Console.ReadLine());
                                Console.WriteLine($"Összeg: {a + b}");
                                break;
                            }
                        case 2:
                            {
                                Console.Write("Első szám: ");
                                int c = Convert.ToInt32(Console.ReadLine());
                                Console.Write("Második szám: ");
                                int d = Convert.ToInt32(Console.ReadLine());
                                Console.WriteLine($"Szorzat: {c * d}");
                                break;
                            }
                        case 3:
                            {
                                Console.Write("Szám: ");
                                int e = Convert.ToInt32(Console.ReadLine());
                                if (e % 2 == 0) { Console.WriteLine("Páros szám"); }
                                else { Console.WriteLine("Páratlan szám"); }
                                break;
                            }
                        case 0: { Console.WriteLine("Viszlát!"); break; }
                        default: { Console.WriteLine("Ismeretlen menüpont"); break; }
                    }
                }
                catch (Exception kivetel) // pl. betűt írtak számként: kiírjuk a hibát, és a menü újra jön
                {
                    Console.WriteLine(kivetel.Message);
                    valasztas = -1; // hiba után ne lépjen ki véletlenül a ciklusból
                }
            } while (valasztas != 0); // csak a 0-s választás lépteti ki a programot
        }
    }
}
