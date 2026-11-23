// ======================================================================
// 27. feladat – Érvényes szám bekérése – MEGOLDÁS
// Nehézség: ★★★☆ | Téma: do – while, || feltétel, számláló
// ----------------------------------------------------------------------
// FELADAT:
//   Kérj be egy számot 1 és 100 között. Amíg a beírt szám nem esik ebbe a tartományba, kérdezz újra.
//   A végén írd ki a számot és azt, hányadik próbálkozásra sikerült.
//
// PÉLDA FUTÁS:
//   Kérek egy számot 1-100 között: 250
//   Kérek egy számot 1-100 között: -3
//   Kérek egy számot 1-100 között: 42
//   A szám: 42, a 3. próbálkozásra sikerült.
//
// A megoldás a gondolatmenetet követő kommentekkel készült. Más helyes megoldás is lehet!
// Használat: új Console App projekt (.NET, "Do not use top-level statements"), ez a fájl a Program.cs.
// ======================================================================
namespace Feladat27
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int szam;
            int probalkozas = 0; // számláló: hányszor kérdeztünk

            do // a ciklusmag legalább egyszer lefut
            {
                Console.Write("Kérek egy számot 1-100 között: ");
                szam = Convert.ToInt32(Console.ReadLine());
                probalkozas++; // eggyel növeljük a próbálkozások számát
            }
            while (szam < 1 || szam > 100); // ismétlés, amíg a szám a tartományon kívül van

            Console.WriteLine($"A szám: {szam}, a {probalkozas}. próbálkozásra sikerült.");
        }
    }
}
