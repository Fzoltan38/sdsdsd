// ======================================================================
// 52. feladat – Lottó szimuláció és statisztika – MEGOLDÁS
// Nehézség: ★★★★ | Téma: Random, tömb mint számláló (gyakoriság), switch függvényben, long, max/min keresés
// ----------------------------------------------------------------------
// FELADAT:
//   Valaki évekig ugyanazzal az ötöslottó-szelvénnyel játszik. Szimuláld, mi történne!
//   - Kérd be az 5 tippet (1..90, különbözők) és a hetek számát (1..100000).
//   - Minden héten sorsolj 5 különböző számot 1..90 között.
//   - Tárold egy int[] talalatEloszlas = new int[6] tömbben, hányszor volt 0, 1, 2, 3, 4, 5 találat.
//   - Tárold egy int[] gyakorisag = new int[91] tömbben, melyik számot hányszor húzták ki (az index maga a szám).
//   - Egy szelvény ára 400 Ft. A nyereményt egy switch-es függvény adja meg (2 → 1 500, 3 → 25 000,
//     4 → 1 500 000, 5 → 2 000 000 000 Ft, különben 0). Számold ki az összes befizetést, a nyereményt és a mérleget.
//   - Írd ki a találatok eloszlását, a leggyakrabban és a legritkábban húzott számot.
//
// KÖTELEZŐ FÜGGVÉNYEK:
//   static int[] Sorsol(int db, int max)
//   static int Talalatok(int[] tipp, int[] nyero)
//   static long Nyeremeny(int talalat)                     – switch-csel
//   static int LegnagyobbIndex(int[] tomb, int kezdo)      – a legnagyobb elem indexe a kezdo indextől
//   static int LegkisebbIndex(int[] tomb, int kezdo)
//
// PÉLDA FUTÁS:
//   1. tipp: 7
//   ...
//   Hány hétig játszol? 5200
//   --- 5200 hét (100 év) eredménye ---
//   0 találat: 3920 alkalom
//   1 találat: 1167 alkalom
//   2 találat: 110 alkalom
//   3 találat: 3 alkalom
//   4 találat: 0 alkalom
//   5 találat: 0 alkalom
//   Befizetés: 2080000 Ft, nyeremény: 240000 Ft, mérleg: -1840000 Ft
//   Leggyakoribb szám: 41 (312-szer), legritkább: 77 (251-szer)
//
// A megoldás a gondolatmenetet követő kommentekkel készült. Más helyes megoldás is lehet!
// Használat: új Console App projekt (.NET, "Do not use top-level statements"), ez a fájl a Program.cs.
// ======================================================================
namespace Feladat52
{
    internal class Program
    {
        static Random rnd = new Random();
        const int SzelvenyAr = 400;

        static void Main(string[] args)
        {
            // a tippek bekérése (különböző számok)
            int[] tipp = new int[5];
            int i = 0;
            while (i < 5)
            {
                int szam = SzamBeker($"{i + 1}. tipp: ", 1, 90);
                if (Array.IndexOf(tipp, szam) >= 0) // IndexOf: -1, ha nincs benne
                {
                    Console.WriteLine("Ezt a számot már megadtad!");
                }
                else
                {
                    tipp[i] = szam;
                    i++;
                }
            }

            int hetek = SzamBeker("Hány hétig játszol? ", 1, 100000);

            int[] talalatEloszlas = new int[6]; // index = találatok száma (0..5)
            int[] gyakorisag = new int[91];     // index = kihúzott szám (a 0. elemet nem használjuk)
            long osszNyeremeny = 0;             // long, mert a főnyeremény nem fér el int-ben többször

            for (int het = 0; het < hetek; het++)
            {
                int[] nyero = Sorsol(5, 90);
                foreach (int szam in nyero)
                {
                    gyakorisag[szam]++; // a szám maga az index
                }

                int talalat = Talalatok(tipp, nyero);
                talalatEloszlas[talalat]++;
                osszNyeremeny += Nyeremeny(talalat);
            }

            Console.WriteLine($"--- {hetek} hét ({hetek / 52} év) eredménye ---");
            for (int t = 0; t <= 5; t++)
            {
                Console.WriteLine($"{t} találat: {talalatEloszlas[t]} alkalom");
            }

            long befizetes = (long)hetek * SzelvenyAr;
            long merleg = osszNyeremeny - befizetes;
            Console.WriteLine($"Befizetés: {befizetes} Ft, nyeremény: {osszNyeremeny} Ft, mérleg: {merleg} Ft");
            if (merleg > 0)
            {
                Console.WriteLine("Megérte játszani!");
            }
            else
            {
                Console.WriteLine("A lottó hosszú távon veszteséges...");
            }

            int maxSzam = LegnagyobbIndex(gyakorisag, 1); // 1-től keresünk, a 0. elem nem szám
            int minSzam = LegkisebbIndex(gyakorisag, 1);
            Console.WriteLine($"Leggyakoribb szám: {maxSzam} ({gyakorisag[maxSzam]}-szer), legritkább: {minSzam} ({gyakorisag[minSzam]}-szer)");
        }

        static int SzamBeker(string szoveg, int min, int max)
        {
            while (true)
            {
                Console.Write(szoveg);
                try
                {
                    int szam = Convert.ToInt32(Console.ReadLine());
                    if (szam >= min && szam <= max)
                    {
                        return szam;
                    }
                    Console.WriteLine($"{min} és {max} közötti számot adj meg!");
                }
                catch (Exception)
                {
                    Console.WriteLine("Hibás szám!");
                }
            }
        }

        // ismétlés nélküli sorsolás listával: a lista.Contains megmondja, volt-e már
        static int[] Sorsol(int db, int max)
        {
            List<int> szamok = new List<int>();
            while (szamok.Count < db)
            {
                int uj = rnd.Next(1, max + 1);
                if (!szamok.Contains(uj))
                {
                    szamok.Add(uj);
                }
            }
            return szamok.ToArray();
        }

        static int Talalatok(int[] tipp, int[] nyero)
        {
            int db = 0;
            foreach (int t in tipp)
            {
                if (Array.IndexOf(nyero, t) >= 0)
                {
                    db++;
                }
            }
            return db;
        }

        // a nyeremény a találatok számától függ: tipikus switch-feladat
        static long Nyeremeny(int talalat)
        {
            switch (talalat)
            {
                case 2: return 1500;
                case 3: return 25000;
                case 4: return 1500000;
                case 5: return 2000000000;
                default: return 0; // 0 vagy 1 találat
            }
        }

        // maximumkiválasztás: indexet adunk vissza, mert az index maga a lottószám
        static int LegnagyobbIndex(int[] tomb, int kezdo)
        {
            int maxIndex = kezdo;
            for (int i = kezdo + 1; i < tomb.Length; i++)
            {
                if (tomb[i] > tomb[maxIndex])
                {
                    maxIndex = i;
                }
            }
            return maxIndex;
        }

        static int LegkisebbIndex(int[] tomb, int kezdo)
        {
            int minIndex = kezdo;
            for (int i = kezdo + 1; i < tomb.Length; i++)
            {
                if (tomb[i] < tomb[minIndex])
                {
                    minIndex = i;
                }
            }
            return minIndex;
        }
    }
}
