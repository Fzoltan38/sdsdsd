// ======================================================================
// 17. feladat – Biztonságos számbekérés – MEGOLDÁS
// Nehézség: ★★★☆ | Téma: try – catch, FormatException, OverflowException, Exception.Message
// ----------------------------------------------------------------------
// FELADAT:
//   Kérj be egy számot 0 és 255 között (byte), és írd ki a kétszeresét.
//   A program ne álljon le hibával: betű beírására írd ki, hogy ez nem szám, 300-ra pedig azt, hogy nem fér a tartományba.
//
// PÉLDA FUTÁS:
//   Kérek egy számot (0-255): 21
//   A kétszerese: 42
//
//   Kérek egy számot (0-255): ö
//   Ez nem szám!
//
//   Kérek egy számot (0-255): 300
//   A szám nem fér a 0-255 tartományba!
//
// A megoldás a gondolatmenetet követő kommentekkel készült. Más helyes megoldás is lehet!
// Használat: új Console App projekt (.NET, "Do not use top-level statements"), ez a fájl a Program.cs.
// ======================================================================
namespace Feladat17
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try // a hibára képes kódot a try blokkba tesszük
            {
                byte szam;
                Console.Write("Kérek egy számot (0-255): ");
                szam = Convert.ToByte(Console.ReadLine()); // itt keletkezhet kivétel
                Console.WriteLine($"A kétszerese: {szam * 2}");
            }
            catch (FormatException) // a beírt szöveg nem szám (pl. "ö")
            {
                Console.WriteLine("Ez nem szám!");
            }
            catch (OverflowException) // a szám nem fér a byte tartományába (pl. 300 vagy -5)
            {
                Console.WriteLine("A szám nem fér a 0-255 tartományba!");
            }
            // Rövidebb, általános változat: catch (Exception kivetel) { Console.WriteLine(kivetel.Message); }
        }
    }
}
