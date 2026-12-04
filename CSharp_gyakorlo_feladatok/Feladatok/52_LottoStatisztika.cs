// ======================================================================
// 52. feladat – Lottó szimuláció és statisztika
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
// TIPP:
//   - A gyakorisag tömbben az index maga a lottószám: gyakorisag[szam]++. A 0. elemet nem használjuk.
//   - A talalatEloszlas[talalat]++ egy sorban elvégzi a megszámlálást mind a 6 esetre.
//   - Az összegek long típusúak legyenek: egy főnyeremény már 2 milliárd, ez nem fér el sokszor int-ben.
//   - A legnagyobb/legkisebb elem INDEXÉT keresd (1-től indulva), mert az index a keresett szám.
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
            // TODO: ide írd a megoldást
        }

        static int SzamBeker(string szoveg, int min, int max)
        {
            throw new NotImplementedException(); // TODO
        }

        static int[] Sorsol(int db, int max)
        {
            throw new NotImplementedException(); // TODO
        }

        static int Talalatok(int[] tipp, int[] nyero)
        {
            throw new NotImplementedException(); // TODO
        }

        static long Nyeremeny(int talalat)
        {
            throw new NotImplementedException(); // TODO
        }

        static int LegnagyobbIndex(int[] tomb, int kezdo)
        {
            throw new NotImplementedException(); // TODO
        }

        static int LegkisebbIndex(int[] tomb, int kezdo)
        {
            throw new NotImplementedException(); // TODO
        }
    }
}
