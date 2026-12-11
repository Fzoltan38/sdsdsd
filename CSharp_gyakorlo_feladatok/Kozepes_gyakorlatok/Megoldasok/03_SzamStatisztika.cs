// ======================================================================
// 3. feladat – Számstatisztika – MEGOLDÁS
// Nehézség: ★★☆ | Téma: List<int>, while, függvények listával
// ----------------------------------------------------------------------
// FELADAT:
//   Kérj be egész számokat 0 végjelig, és tedd őket listába.
//   Írd ki az összegüket, a legkisebbet, és külön a páros számokat.
//   Ha egy számot sem adtak meg, írd ki: "Nincs adat."
//
//   ELJÁRÁSOK ÉS FÜGGVÉNYEK:
//     static int Osszeg(List<int> lista)
//         függvény | kapja: a számok listája | visszaadja: a számok összege
//     static int Legkisebb(List<int> lista)
//         függvény | kapja: a számok listája | visszaadja: a legkisebb szám
//     static List<int> Parosak(List<int> lista)
//         függvény | kapja: a számok listája | visszaadja: új lista a páros számokkal
//     static void Kiir(List<int> lista)
//         eljárás | kapja: egy lista | nem ad vissza semmit
//
// PÉLDA FUTÁS:
//   Szám (0 = vége): 7
//   Szám (0 = vége): 4
//   Szám (0 = vége): 10
//   Szám (0 = vége): 3
//   Szám (0 = vége): 0
//   Összeg: 24
//   Legkisebb: 3
//   Páros számok: 4 10
//
// Más helyes megoldás is lehet!
// Használat: új Console App projekt (.NET, "Do not use top-level statements"), ez a fájl a Program.cs.
// ======================================================================
namespace Kozep03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<int> szamok = new List<int>();
            int szam;

            do
            {
                Console.Write("Szám (0 = vége): ");
                szam = Convert.ToInt32(Console.ReadLine());

                if (szam != 0)
                {
                    szamok.Add(szam);
                }
            } while (szam != 0);

            if (szamok.Count == 0)
            {
                Console.WriteLine("Nincs adat.");
            }
            else
            {
                Console.WriteLine($"Összeg: {Osszeg(szamok)}");
                Console.WriteLine($"Legkisebb: {Legkisebb(szamok)}");
                Console.Write("Páros számok: ");
                Kiir(Parosak(szamok));
            }
        }

        static int Osszeg(List<int> lista)
        {
            int osszeg = 0;
            foreach (int elem in lista)
            {
                osszeg += elem;
            }
            return osszeg;
        }

        static int Legkisebb(List<int> lista)
        {
            int min = lista[0];
            foreach (int elem in lista)
            {
                if (elem < min)
                {
                    min = elem;
                }
            }
            return min;
        }

        static List<int> Parosak(List<int> lista)
        {
            List<int> eredmeny = new List<int>();
            foreach (int elem in lista)
            {
                if (elem % 2 == 0)
                {
                    eredmeny.Add(elem);
                }
            }
            return eredmeny;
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
