// ======================================================================
// 54. feladat – Rulett – MEGOLDÁS
// Nehézség: ★★★★ | Téma: menü (do – while, switch), Random, tömb (piros számok), List<int> (előzmények), függvények
// ----------------------------------------------------------------------
// FELADAT:
//   A játékos 1000 zsetonnal indul. A rulettkerék 0..36 közötti számot pörget. A 0 zöld,
//   a piros számokat a PirosSzamok tömb tartalmazza, a többi (1..36) fekete.
//   Menü (switch):
//     1 – Tét egy számra (0..36)                 nyeremény: tét × 36
//     2 – Piros vagy fekete (p/f)                nyeremény: tét × 2
//     3 – Páros vagy páratlan (1/2)              nyeremény: tét × 2   (a 0 se nem páros, se nem páratlan: veszít!)
//     4 – Tucat (1 = 1..12, 2 = 13..24, 3 = 25..36) nyeremény: tét × 3
//     0 – Kilépés
//   A tét 1 és a játékos zsetonja között legyen. Minden pörgetésnél írd ki a számot és a színét,
//   azt, hogy nyert-e, és az új egyenleget. A program akkor is álljon le, ha elfogyott a zseton.
//   A pörgetett számokat gyűjtsd egy List<int>-be; kilépéskor írd ki őket, és hogy hány piros,
//   fekete és zöld volt közöttük.
//
// KÖTELEZŐ FÜGGVÉNYEK:
//   static int SzamBeker(string szoveg, int min, int max)
//   static bool Piros(int szam)                  – eldöntés a PirosSzamok tömbben
//   static string Szin(int szam)                 – "zöld", "piros" vagy "fekete"
//   static int Porget()                          – 0..36
//   static int Tucat(int szam)                   – 0 → 0, 1..12 → 1, 13..24 → 2, 25..36 → 3
//
// PÉLDA FUTÁS:
//   Zseton: 1000
//   1 – Szám  2 – Piros/fekete  3 – Páros/páratlan  4 – Tucat  0 – Kilépés
//   Választás: 2
//   Tét: 100
//   Piros vagy fekete? (p/f): p
//   A golyó megállt: 23 (piros)
//   Nyertél! Kifizetés: 200 zseton (a téttel együtt).
//   Zseton: 1100
//   ...
//   Választás: 0
//   Pörgetések: 23 0 8 15
//   Piros: 1, fekete: 2, zöld: 1
//   Végső egyenleg: 1250 zseton
//
// A megoldás a gondolatmenetet követő kommentekkel készült. Más helyes megoldás is lehet!
// Használat: új Console App projekt (.NET, "Do not use top-level statements"), ez a fájl a Program.cs.
// ======================================================================
namespace Feladat54
{
    internal class Program
    {
        static Random rnd = new Random();

        // ezt a tömböt megkapod: az európai rulett piros számai
        static int[] PirosSzamok = { 1, 3, 5, 7, 9, 12, 14, 16, 18, 19, 21, 23, 25, 27, 30, 32, 34, 36 };

        static void Main(string[] args)
        {
            int zseton = 1000;
            List<int> elozmenyek = new List<int>();
            int valasztas;

            do
            {
                Console.WriteLine($"Zseton: {zseton}");
                Console.WriteLine("1 – Szám  2 – Piros/fekete  3 – Páros/páratlan  4 – Tucat  0 – Kilépés");
                valasztas = SzamBeker("Választás: ", 0, 4);
                if (valasztas == 0)
                {
                    break; // kilépés a ciklusból, tétet már nem kérünk
                }

                int tet = SzamBeker("Tét: ", 1, zseton); // többet nem tehet fel, mint amennyi van
                int szorzo = 0;   // ha nyer, ennyiszeresét kapja vissza a tétnek
                bool nyert = false;

                // először a fogadás részleteit kérjük be, csak utána pörgetünk
                int tipp = 0;
                string szinTipp = "";
                switch (valasztas)
                {
                    case 1:
                        tipp = SzamBeker("Melyik számra? (0-36): ", 0, 36);
                        szorzo = 36;
                        break;
                    case 2:
                        do
                        {
                            Console.Write("Piros vagy fekete? (p/f): ");
                            szinTipp = (Console.ReadLine() ?? "").ToLower();
                        } while (szinTipp != "p" && szinTipp != "f");
                        szorzo = 2;
                        break;
                    case 3:
                        tipp = SzamBeker("Páros (1) vagy páratlan (2)? ", 1, 2);
                        szorzo = 2;
                        break;
                    case 4:
                        tipp = SzamBeker("Melyik tucat? (1, 2, 3): ", 1, 3);
                        szorzo = 3;
                        break;
                }

                int szam = Porget();
                elozmenyek.Add(szam);
                Console.WriteLine($"A golyó megállt: {szam} ({Szin(szam)})");

                // kiértékelés: ugyanaz a switch-szerkezet, mint a fogadásnál
                switch (valasztas)
                {
                    case 1:
                        nyert = szam == tipp;
                        break;
                    case 2:
                        nyert = (szinTipp == "p" && Szin(szam) == "piros") || (szinTipp == "f" && Szin(szam) == "fekete");
                        break;
                    case 3:
                        // a 0 mindig veszít; páros: maradék 0, páratlan: maradék 1
                        nyert = szam != 0 && ((tipp == 1 && szam % 2 == 0) || (tipp == 2 && szam % 2 == 1));
                        break;
                    case 4:
                        nyert = Tucat(szam) == tipp;
                        break;
                }

                if (nyert)
                {
                    int nyeremeny = tet * szorzo;
                    zseton = zseton - tet + nyeremeny; // a tétet levonjuk, a nyereményt (benne a tétet) jóváírjuk
                    Console.WriteLine($"Nyertél! Kifizetés: {nyeremeny} zseton (a téttel együtt).");
                }
                else
                {
                    zseton -= tet;
                    Console.WriteLine("Sajnos vesztettél.");
                }

                if (zseton == 0)
                {
                    Console.WriteLine("Elfogyott a zsetonod, a játéknak vége.");
                }
            } while (zseton > 0);

            // statisztika az előzményekből
            int piros = 0, fekete = 0, zold = 0;
            foreach (int sz in elozmenyek)
            {
                switch (Szin(sz))
                {
                    case "piros": piros++; break;
                    case "fekete": fekete++; break;
                    default: zold++; break;
                }
            }
            Console.WriteLine($"Pörgetések: {string.Join(" ", elozmenyek)}");
            Console.WriteLine($"Piros: {piros}, fekete: {fekete}, zöld: {zold}");
            Console.WriteLine($"Végső egyenleg: {zseton} zseton");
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

        static bool Piros(int szam)
        {
            foreach (int p in PirosSzamok)
            {
                if (p == szam)
                {
                    return true;
                }
            }
            return false;
        }

        static string Szin(int szam)
        {
            if (szam == 0)
            {
                return "zöld";
            }
            else if (Piros(szam))
            {
                return "piros";
            }
            else
            {
                return "fekete";
            }
        }

        static int Porget()
        {
            return rnd.Next(0, 37); // 0..36
        }

        static int Tucat(int szam)
        {
            if (szam == 0) return 0;
            return (szam - 1) / 12 + 1; // 1..12 → 1, 13..24 → 2, 25..36 → 3 (egész osztás)
        }
    }
}
