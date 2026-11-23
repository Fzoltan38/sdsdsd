// ======================================================================
// 16. feladat – Jelszó ellenőrzés – MEGOLDÁS
// Nehézség: ★★☆☆ | Téma: string összehasonlítás ==, if – else
// ----------------------------------------------------------------------
// FELADAT:
//   A program jelszava legyen "OKTAV2026". Kérj be egy jelszót, és írd ki: Belépés sikeres, vagy Hibás jelszó.
//
// PÉLDA FUTÁS:
//   Jelszó: alma
//   Hibás jelszó
//
//   Jelszó: OKTAV2026
//   Belépés sikeres
//
// A megoldás a gondolatmenetet követő kommentekkel készült. Más helyes megoldás is lehet!
// Használat: új Console App projekt (.NET, "Do not use top-level statements"), ez a fájl a Program.cs.
// ======================================================================
namespace Feladat16
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string titok = "OKTAV2026"; // az elvárt jelszó
            string? beirt; // a felhasználó által beírt szöveg

            Console.Write("Jelszó: ");
            beirt = Console.ReadLine();

            if (beirt == titok) // a kis- és nagybetű különbözik: "oktav2026" nem egyezik
            {
                Console.WriteLine("Belépés sikeres");
            }
            else
            {
                Console.WriteLine("Hibás jelszó");
            }
        }
    }
}
