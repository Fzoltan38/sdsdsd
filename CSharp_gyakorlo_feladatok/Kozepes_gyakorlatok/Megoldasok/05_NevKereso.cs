// ======================================================================
// 5. feladat – Névkereső – MEGOLDÁS
// Nehézség: ★★☆ | Téma: tömb, lineáris keresés, while
// ----------------------------------------------------------------------
// FELADAT:
//   Adott: { "Anna", "Bence", "Csilla", "Dani", "Emma" }.
//   Kérj be neveket, amíg üres sort nem kapsz. Mindegyiknél írd ki, hányadik a névsorban,
//   vagy hogy nincs benne. A kis- és nagybetű ne számítson.
//   A végén írd ki, hány sikeres keresés volt.
//
//   ELJÁRÁSOK ÉS FÜGGVÉNYEK:
//     static int Keres(string[] nevek, string nev)
//         függvény | kapja: a névsor és a keresett név | visszaadja: az index, vagy -1
//     static void Eredmeny(int index)
//         eljárás | kapja: a keresés eredménye | nem ad vissza semmit
//
// PÉLDA FUTÁS:
//   Keresett név: csilla
//   A 3. helyen van.
//   Keresett név: Zoé
//   Nincs a listában.
//   Keresett név:
//   Sikeres keresések: 1
//
// Más helyes megoldás is lehet!
// Használat: új Console App projekt (.NET, "Do not use top-level statements"), ez a fájl a Program.cs.
// ======================================================================
namespace Kozep05
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] nevek = { "Anna", "Bence", "Csilla", "Dani", "Emma" };
            int talalatok = 0;

            Console.Write("Keresett név: ");
            string nev = Console.ReadLine();

            while (nev != "")
            {
                int index = Keres(nevek, nev);
                Eredmeny(index);

                if (index != -1)
                {
                    talalatok++;
                }

                Console.Write("Keresett név: ");
                nev = Console.ReadLine();
            }

            Console.WriteLine($"Sikeres keresések: {talalatok}");
        }

        static int Keres(string[] nevek, string nev)
        {
            for (int i = 0; i < nevek.Length; i++)
            {
                if (nevek[i].ToLower() == nev.ToLower())
                {
                    return i;
                }
            }
            return -1;
        }

        static void Eredmeny(int index)
        {
            if (index == -1)
            {
                Console.WriteLine("Nincs a listában.");
            }
            else
            {
                Console.WriteLine($"A {index + 1}. helyen van.");
            }
        }
    }
}
