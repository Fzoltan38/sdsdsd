// ======================================================================
// 17. feladat – Biztonságos számbekérés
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
// TIPP:
//   - Két catch ág is lehet egymás után: catch (FormatException) és catch (OverflowException).
//   - Az órán látott általános forma: catch (Exception kivetel) { Console.WriteLine(kivetel.Message); }
// Használat: új Console App projekt (.NET, "Do not use top-level statements"), ez a fájl a Program.cs.
// ======================================================================
namespace Feladat17
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // TODO: ide írd a megoldást
        }
    }
}
