// ======================================================================
// 5. feladat – Típushatárok – MEGOLDÁS
// Nehézség: ★☆☆☆ | Téma: byte, sbyte, short, int, MinValue, MaxValue
// ----------------------------------------------------------------------
// FELADAT:
//   Írd ki a byte, sbyte, short és int típusok legkisebb és legnagyobb értékét (az órai táblázat alapján).
//   Utána kérj be egy számot, és próbáld Convert.ToByte-tal átalakítani: mit történik 300-nál?
//
// PÉLDA FUTÁS:
//   byte: 0 .. 255
//   sbyte: -128 .. 127
//   short: -32768 .. 32767
//   int: -2147483648 .. 2147483647
//
// A megoldás a gondolatmenetet követő kommentekkel készült. Más helyes megoldás is lehet!
// Használat: új Console App projekt (.NET, "Do not use top-level statements"), ez a fájl a Program.cs.
// ======================================================================
namespace Feladat05
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // minden számtípusnak van MinValue (legkisebb) és MaxValue (legnagyobb) értéke
            Console.WriteLine($"byte: {byte.MinValue} .. {byte.MaxValue}");
            Console.WriteLine($"sbyte: {sbyte.MinValue} .. {sbyte.MaxValue}");
            Console.WriteLine($"short: {short.MinValue} .. {short.MaxValue}");
            Console.WriteLine($"int: {int.MinValue} .. {int.MaxValue}");

            Console.Write("Írj be egy számot (próbáld a 300-at is): ");
            byte szam = Convert.ToByte(Console.ReadLine()); // 255 fölött vagy negatívnál System.OverflowException
            Console.WriteLine($"A beírt szám byte-ként: {szam}");
        }
    }
}
