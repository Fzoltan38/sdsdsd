// ======================================================================
// 9. feladat – Üdvözlő eljárás – MEGOLDÁS
// Nehézség: ★☆☆ | Téma: static void eljárás, paraméter
// ----------------------------------------------------------------------
// FELADAT:
//   Írj egy Vonal() eljárást, amely kiír egy 20 kötőjelből álló vonalat.
//   Írj egy Udvozol(string nev) eljárást, amely kiírja: "Szia, <név>!".
//   A Main-ben kérj be egy nevet, és írd ki az üdvözlést két vonal között.
//
// PÉLDA FUTÁS:
//   Neved: Peti
//   --------------------
//   Szia, Peti!
//   --------------------
//
// Más helyes megoldás is lehet!
// Használat: új Console App projekt (.NET, "Do not use top-level statements"), ez a fájl a Program.cs.
// ======================================================================
namespace Alap09
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Neved: ");
            string nev = Console.ReadLine();

            Vonal();
            Udvozol(nev);
            Vonal();
        }

        static void Vonal()
        {
            Console.WriteLine("--------------------");
        }

        static void Udvozol(string nev)
        {
            Console.WriteLine($"Szia, {nev}!");
        }
    }
}
