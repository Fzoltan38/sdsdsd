// ======================================================================
// 7. feladat – Bevásárlólista – MEGOLDÁS
// Nehézség: ★★☆ | Téma: List<string>, Add, Count, foreach
// ----------------------------------------------------------------------
// FELADAT:
//   Kérj be termékneveket addig, amíg a felhasználó üres sort nem ad meg.
//   A neveket tedd egy listába. Végül írd ki a listát és az elemek számát.
//
// PÉLDA FUTÁS:
//   Termék: kenyér
//   Termék: tej
//   Termék: alma
//   Termék:
//   A listád:
//   - kenyér
//   - tej
//   - alma
//   Összesen: 3 termék
//
// Más helyes megoldás is lehet!
// Használat: új Console App projekt (.NET, "Do not use top-level statements"), ez a fájl a Program.cs.
// ======================================================================
namespace Alap07
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<string> lista = new List<string>();

            Console.Write("Termék: ");
            string termek = Console.ReadLine();

            while (termek != "")
            {
                lista.Add(termek);

                Console.Write("Termék: ");
                termek = Console.ReadLine();
            }

            Console.WriteLine("A listád:");
            foreach (string elem in lista)
            {
                Console.WriteLine($"- {elem}");
            }
            Console.WriteLine($"Összesen: {lista.Count} termék");
        }
    }
}
