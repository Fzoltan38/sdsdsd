// ======================================================================
// 1. feladat – Dolgozatjegyek – MEGOLDÁS
// Nehézség: ★★☆ | Téma: tömb, ellenőrzött bekérés, függvény, eljárás
// ----------------------------------------------------------------------
// FELADAT:
//   Kérj be 5 dolgozatpontszámot (0–100) egy tömbbe. Hibás pontszám esetén kérd be újra.
//   Pontból jegy: 0–39: 1, 40–54: 2, 55–69: 3, 70–84: 4, 85–100: 5.
//   Írd ki minden pontszám mellé a jegyet, végül a jegyek átlagát.
//
//   ELJÁRÁSOK ÉS FÜGGVÉNYEK:
//     static int Jegy(int pont)
//         függvény | kapja: egy pontszám | visszaadja: a hozzá tartozó jegy (1–5)
//     static double JegyAtlag(int[] pontok)
//         függvény | kapja: a pontok tömbje | visszaadja: a jegyek átlaga
//     static void Kiir(int[] pontok)
//         eljárás | kapja: a pontok tömbje | nem ad vissza semmit
//
// PÉLDA FUTÁS:
//   1. pontszám: 90
//   2. pontszám: 120
//   Hibás érték, 0 és 100 között add meg!
//   2. pontszám: 35
//   3. pontszám: 60
//   4. pontszám: 72
//   5. pontszám: 50
//   90 pont -> 5
//   35 pont -> 1
//   60 pont -> 3
//   72 pont -> 4
//   50 pont -> 2
//   Jegyek átlaga: 3
//
// Más helyes megoldás is lehet!
// Használat: új Console App projekt (.NET, "Do not use top-level statements"), ez a fájl a Program.cs.
// ======================================================================
namespace Kozep01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] pontok = new int[5];

            for (int i = 0; i < pontok.Length; i++)
            {
                do
                {
                    Console.Write($"{i + 1}. pontszám: ");
                    pontok[i] = Convert.ToInt32(Console.ReadLine());

                    if (pontok[i] < 0 || pontok[i] > 100)
                    {
                        Console.WriteLine("Hibás érték, 0 és 100 között add meg!");
                    }
                } while (pontok[i] < 0 || pontok[i] > 100);
            }

            Kiir(pontok);
            Console.WriteLine($"Jegyek átlaga: {Math.Round(JegyAtlag(pontok), 2)}");
        }

        static int Jegy(int pont)
        {
            if (pont < 40) return 1;
            if (pont < 55) return 2;
            if (pont < 70) return 3;
            if (pont < 85) return 4;
            return 5;
        }

        static double JegyAtlag(int[] pontok)
        {
            int osszeg = 0;
            foreach (int pont in pontok)
            {
                osszeg += Jegy(pont);
            }
            return (double)osszeg / pontok.Length;
        }

        static void Kiir(int[] pontok)
        {
            foreach (int pont in pontok)
            {
                Console.WriteLine($"{pont} pont -> {Jegy(pont)}");
            }
        }
    }
}
