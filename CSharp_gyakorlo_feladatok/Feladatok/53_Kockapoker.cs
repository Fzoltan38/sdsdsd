// ======================================================================
// 53. feladat – Kockapóker a gép ellen
// Nehézség: ★★★★ | Téma: Random, tömb, gyakoriság-tömb, if – else if lánc, switch, függvények, Split
// ----------------------------------------------------------------------
// FELADAT:
//   A játékos és a gép is 5 dobókockával dob. A játékos egyszer újradobhatja a kiválasztott kockáit:
//   adja meg a kockák sorszámát szóközzel elválasztva (pl. "1 3 4"), vagy nyomjon Entert, ha nem dob újra.
//   A gép nem dob újra. Mindkét dobást értékeld, és hirdess győztest (a nagyobb rangú kombináció nyer,
//   egyenlő rangnál a kockák összege dönt, ha az is egyenlő: döntetlen).
//   Rangsor (rang szám → név, a nevet switch adja):
//     7 – Nagypóker (5 egyforma)    6 – Póker (4 egyforma)    5 – Full (3 + 2 egyforma)
//     4 – Nagysor (2-3-4-5-6)       3 – Kissor (1-2-3-4-5)    2 – Drill (3 egyforma)
//     1 – Két pár                   0 – Egy pár / semmi (ezt "Pár vagy semmi" néven írd ki)
//   Ügyelj a sorrendre: a Full vizsgálatánál nézni kell, hogy van-e 3-as és 2-es csoport is!
//   A végén kérdezd meg: "Új játék? (i/n)". Számold a győzelmeket, és a program végén írd ki az állást.
//
// KÖTELEZŐ FÜGGVÉNYEK:
//   static void Dob(int[] kockak)                          – mind az 5 kocka értéke 1..6
//   static void Ujradob(int[] kockak, string valasztas)    – a megadott sorszámú kockák újradobása
//   static int[] Megszamol(int[] kockak)                   – int[7]: melyik értékből hány darab van
//   static int Ertekel(int[] kockak)                       – a rang (0..7)
//   static string KombinacioNev(int rang)                  – switch
//   static int Osszeg(int[] kockak)
//   static void Kiir(string nev, int[] kockak)
//
// PÉLDA FUTÁS:
//   Te dobtál:  3 5 3 1 3
//   Mely kockákat dobod újra? (pl. 2 4, Enter = egyiket sem): 2 4
//   Te dobtál:  3 3 3 1 3
//   A gép dobott: 2 2 6 6 4
//   Te: Póker, gép: Két pár
//   Te nyertél!
//   Új játék? (i/n): n
//   Állás: Te 1 – Gép 0 (döntetlen: 0)
//
// TIPP:
//   - Megszamol: int[] db = new int[7]; foreach (int k in kockak) db[k]++;  → pl. db[3] == 3 jelentése: három hármas.
//   - Az Ertekel-ben számold meg, hány 5-ös, 4-es, 3-as és 2-es csoport van (switch a db[ertek]-re), majd if – else if lánccal a legerősebbtől haladj lefelé.
//   - Sor: egyik érték sem szerepel többször, és nincs benne 1-es (nagysor) vagy 6-os (kissor).
//   - Újradobás: valasztas.Split(' ', StringSplitOptions.RemoveEmptyEntries), a sorszám 1-től, az index 0-tól indul.
// Használat: új Console App projekt (.NET, "Do not use top-level statements"), ez a fájl a Program.cs.
// ======================================================================
namespace Feladat53
{
    internal class Program
    {
        static Random rnd = new Random();

        static void Main(string[] args)
        {
            // TODO: ide írd a megoldást
        }

        static void Dob(int[] kockak)
        {
            // TODO
        }

        static void Ujradob(int[] kockak, string valasztas)
        {
            // TODO
        }

        static int[] Megszamol(int[] kockak)
        {
            throw new NotImplementedException(); // TODO
        }

        static int Ertekel(int[] kockak)
        {
            throw new NotImplementedException(); // TODO
        }

        static string KombinacioNev(int rang)
        {
            throw new NotImplementedException(); // TODO
        }

        static int Osszeg(int[] kockak)
        {
            throw new NotImplementedException(); // TODO
        }

        static void Kiir(string nev, int[] kockak)
        {
            // TODO
        }
    }
}
