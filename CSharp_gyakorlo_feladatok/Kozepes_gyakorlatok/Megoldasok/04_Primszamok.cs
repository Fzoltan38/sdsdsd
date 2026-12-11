// ======================================================================
// 4. feladat – Prímszámok – MEGOLDÁS
// Nehézség: ★★★ | Téma: bool függvény, egymásba hívás, lista
// ----------------------------------------------------------------------
// FELADAT:
//   Kérj be egy N számot, és gyűjtsd listába a prímszámokat 2-től N-ig.
//   Írd ki a prímeket és a darabszámukat.
//   (Prím: pontosan két osztója van, 1 és önmaga.)
//
//   ELJÁRÁSOK ÉS FÜGGVÉNYEK:
//     static bool PrimE(int szam)
//         függvény | kapja: egy szám | visszaadja: true, ha prím
//     static List<int> Primek(int n)
//         függvény | kapja: a felső határ | visszaadja: a prímek listája
//     static void Kiir(List<int> lista)
//         eljárás | kapja: a prímek listája | nem ad vissza semmit
//
// PÉLDA FUTÁS:
//   N: 30
//   2 3 5 7 11 13 17 19 23 29
//   Darabszám: 10
//
// Más helyes megoldás is lehet!
// Használat: új Console App projekt (.NET, "Do not use top-level statements"), ez a fájl a Program.cs.
// ======================================================================
namespace Kozep04
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("N: ");
            int n = Convert.ToInt32(Console.ReadLine());

            List<int> primek = Primek(n);
            Kiir(primek);
            Console.WriteLine($"Darabszám: {primek.Count}");
        }

        static bool PrimE(int szam)
        {
            if (szam < 2) return false;

            for (int oszto = 2; oszto < szam; oszto++)
            {
                if (szam % oszto == 0)
                {
                    return false; // találtunk osztót, nem prím
                }
            }
            return true;
        }

        static List<int> Primek(int n)
        {
            List<int> lista = new List<int>();
            for (int i = 2; i <= n; i++)
            {
                if (PrimE(i))
                {
                    lista.Add(i);
                }
            }
            return lista;
        }

        static void Kiir(List<int> lista)
        {
            foreach (int elem in lista)
            {
                Console.Write(elem + " ");
            }
            Console.WriteLine();
        }
    }
}
