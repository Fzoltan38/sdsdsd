// ======================================================================
// 51. feladat – Lottósorsolás (ötös és hatos lottó) – MEGOLDÁS
// Nehézség: ★★★★ | Téma: switch, Random, tömb, ismétlés nélküli sorsolás, függvények, try – catch
// ----------------------------------------------------------------------
// FELADAT:
//   A program először megkérdezi, melyik játékot választja a felhasználó:
//     5 – ötöslottó (5 szám 1..90 közül),  6 – hatoslottó (6 szám 1..45 közül).
//   A választás alapján (switch) állítsd be a húzott számok darabszámát és a legnagyobb számot.
//   Kérd be a felhasználó tippjeit: csak a megengedett tartományba eső, egymástól különböző számot fogadj el
//   (hibás vagy ismétlődő számnál írj hibaüzenetet és kérd újra). A betűket try – catch kezelje.
//   Sorsold ki a nyerőszámokat ismétlés nélkül, rendezd őket növekvő sorrendbe, és írd ki.
//   Számold meg a találatokat, írd ki az eltalált számokat, majd switch-csel értékeld az eredményt:
//     ötöslottó: 2–5 találat nyer;  hatoslottó: 3–6 találat nyer; különben „Sajnos nem nyert.”
//
// KÖTELEZŐ FÜGGVÉNYEK:
//   static int SzamBeker(string szoveg, int min, int max)        – hibatűrő számbekérés tartományra
//   static bool Tartalmaz(int[] tomb, int db, int szam)         – benne van-e a szám a tömb első db elemében
//   static int[] Sorsol(int db, int max)                         – db darab különböző szám 1..max között
//   static int Talalatok(int[] tipp, int[] nyero)               – hány közös szám van
//   static void Kiir(string cim, int[] tomb)                     – tömb kiírása egy sorba
//
// PÉLDA FUTÁS:
//   Melyik játék? (5 = ötöslottó, 6 = hatoslottó): 5
//   Ötöslottó: 5 szám 1 és 90 között.
//   1. tipp: 7
//   2. tipp: 7
//   Ezt a számot már megadtad!
//   2. tipp: 95
//   1 és 90 közötti számot adj meg!
//   2. tipp: 13
//   ...
//   Tippjeid:    7 13 22 45 81
//   Nyerőszámok: 3 13 45 60 88
//   Találatok száma: 2 (13 45)
//   Kettes találat – kis nyeremény!
//
// A megoldás a gondolatmenetet követő kommentekkel készült. Más helyes megoldás is lehet!
// Használat: új Console App projekt (.NET, "Do not use top-level statements"), ez a fájl a Program.cs.
// ======================================================================
namespace Feladat51
{
    internal class Program
    {
        static Random rnd = new Random(); // egyetlen Random objektum az egész programnak

        static void Main(string[] args)
        {
            // a SzamBeker addig kérdez, amíg 5-öt vagy 6-ot nem kapunk
            int jatek = SzamBeker("Melyik játék? (5 = ötöslottó, 6 = hatoslottó): ", 5, 6);

            int db = 0;  // hány számot húznak
            int max = 0; // mi a legnagyobb húzható szám
            switch (jatek)
            {
                case 5:
                    db = 5;
                    max = 90;
                    Console.WriteLine("Ötöslottó: 5 szám 1 és 90 között.");
                    break;
                case 6:
                    db = 6;
                    max = 45;
                    Console.WriteLine("Hatoslottó: 6 szám 1 és 45 között.");
                    break;
            }

            // tippek bekérése: csak különböző számokat fogadunk el
            int[] tipp = new int[db];
            int i = 0;
            while (i < db)
            {
                int szam = SzamBeker($"{i + 1}. tipp: ", 1, max);
                if (Tartalmaz(tipp, i, szam)) // csak az eddig kitöltött i darab elemet nézzük
                {
                    Console.WriteLine("Ezt a számot már megadtad!");
                }
                else
                {
                    tipp[i] = szam;
                    i++; // csak sikeres tipp után lépünk tovább
                }
            }

            int[] nyero = Sorsol(db, max);
            Array.Sort(tipp);
            Array.Sort(nyero);

            Kiir("Tippjeid:   ", tipp);
            Kiir("Nyerőszámok:", nyero);

            int talalat = Talalatok(tipp, nyero);
            Console.Write($"Találatok száma: {talalat}");
            if (talalat > 0)
            {
                Console.Write(" (");
                bool elso = true;
                foreach (int t in tipp)
                {
                    if (Tartalmaz(nyero, nyero.Length, t))
                    {
                        Console.Write(elso ? $"{t}" : $" {t}");
                        elso = false;
                    }
                }
                Console.Write(")");
            }
            Console.WriteLine();

            // értékelés: a játék típusától függően más a nyerő találatszám
            if (jatek == 5)
            {
                switch (talalat)
                {
                    case 5: Console.WriteLine("TELITALÁLAT! Főnyeremény!"); break;
                    case 4: Console.WriteLine("Négyes találat – szép nyeremény!"); break;
                    case 3: Console.WriteLine("Hármas találat – közepes nyeremény!"); break;
                    case 2: Console.WriteLine("Kettes találat – kis nyeremény!"); break;
                    default: Console.WriteLine("Sajnos nem nyert."); break;
                }
            }
            else
            {
                switch (talalat)
                {
                    case 6: Console.WriteLine("TELITALÁLAT! Főnyeremény!"); break;
                    case 5: Console.WriteLine("Ötös találat – szép nyeremény!"); break;
                    case 4: Console.WriteLine("Négyes találat – közepes nyeremény!"); break;
                    case 3: Console.WriteLine("Hármas találat – kis nyeremény!"); break;
                    default: Console.WriteLine("Sajnos nem nyert."); break;
                }
            }
        }

        // hibatűrő számbekérés: addig kérdez, amíg min és max közötti egész számot nem kap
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
                        return szam; // jó szám: kilépünk a függvényből
                    }
                    Console.WriteLine($"{min} és {max} közötti számot adj meg!");
                }
                catch (FormatException)
                {
                    Console.WriteLine("Ez nem szám!");
                }
                catch (OverflowException)
                {
                    Console.WriteLine("Túl nagy szám!");
                }
            }
        }

        // eldöntés tétele: benne van-e a szám a tömb első db elemében
        static bool Tartalmaz(int[] tomb, int db, int szam)
        {
            for (int i = 0; i < db; i++)
            {
                if (tomb[i] == szam)
                {
                    return true;
                }
            }
            return false;
        }

        // ismétlés nélküli sorsolás: újrahúzunk, ha a szám már szerepel
        static int[] Sorsol(int db, int max)
        {
            int[] szamok = new int[db];
            int i = 0;
            while (i < db)
            {
                int uj = rnd.Next(1, max + 1); // Next felső határa kizárt, ezért max + 1
                if (!Tartalmaz(szamok, i, uj))
                {
                    szamok[i] = uj;
                    i++;
                }
            }
            return szamok;
        }

        // megszámlálás: a tipp hány eleme szerepel a nyerőszámok között
        static int Talalatok(int[] tipp, int[] nyero)
        {
            int db = 0;
            foreach (int t in tipp)
            {
                if (Tartalmaz(nyero, nyero.Length, t))
                {
                    db++;
                }
            }
            return db;
        }

        static void Kiir(string cim, int[] tomb)
        {
            Console.Write(cim);
            foreach (int szam in tomb)
            {
                Console.Write($" {szam}");
            }
            Console.WriteLine();
        }
    }
}
