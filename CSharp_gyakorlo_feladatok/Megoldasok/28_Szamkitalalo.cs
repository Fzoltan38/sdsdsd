// ======================================================================
// 28. feladat – Számkitaláló tippszámlálóval – MEGOLDÁS
// Nehézség: ★★★★ | Téma: Random, do – while, if – else if, számláló
// ----------------------------------------------------------------------
// FELADAT:
//   A gép gondoljon egy véletlen számot 1 és 100 között. A felhasználó tippeljen, a program pedig írja ki,
//   hogy a gondolt szám kisebb vagy nagyobb-e. Találat után írd ki, hány tippből sikerült.
//
// PÉLDA FUTÁS:
//   Tipp: 50
//   A gondolt szám nagyobb
//   Tipp: 75
//   A gondolt szám kisebb
//   Tipp: 63
//   Eltaláltad! 3 tippből sikerült.
//
// A megoldás a gondolatmenetet követő kommentekkel készült. Más helyes megoldás is lehet!
// Használat: új Console App projekt (.NET, "Do not use top-level statements"), ez a fájl a Program.cs.
// ======================================================================
namespace Feladat28
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Random rnd = new Random(); // véletlenszám-generátor
            int veletlen = rnd.Next(1, 101); // 1 és 100 közötti (a 101 már nem szerepel)
            int tipp;
            int tippekSzama = 0; // számláló

            do
            {
                Console.Write("Tipp: ");
                tipp = Convert.ToInt32(Console.ReadLine());
                tippekSzama++; // minden tipp után növeljük

                if (tipp < veletlen) // a tipp kisebb: a gondolt szám nagyobb
                {
                    Console.WriteLine("A gondolt szám nagyobb");
                }
                else if (tipp > veletlen) // else if kell: találatnál egyik üzenet se jelenjen meg
                {
                    Console.WriteLine("A gondolt szám kisebb");
                }
            } while (tipp != veletlen); // addig ismétlünk, amíg el nem találtuk

            Console.WriteLine($"Eltaláltad! {tippekSzama} tippből sikerült.");
        }
    }
}
