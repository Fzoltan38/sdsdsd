// ======================================================================
// 53. feladat – Kockapóker a gép ellen – MEGOLDÁS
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
// A megoldás a gondolatmenetet követő kommentekkel készült. Más helyes megoldás is lehet!
// Használat: új Console App projekt (.NET, "Do not use top-level statements"), ez a fájl a Program.cs.
// ======================================================================
namespace Feladat53
{
    internal class Program
    {
        static Random rnd = new Random();

        static void Main(string[] args)
        {
            int jatekosGyozelem = 0, gepGyozelem = 0, dontetlen = 0;
            string valasz;

            do
            {
                int[] jatekos = new int[5];
                int[] gep = new int[5];

                Dob(jatekos);
                Kiir("Te dobtál:   ", jatekos);
                Console.Write("Mely kockákat dobod újra? (pl. 2 4, Enter = egyiket sem): ");
                string valasztas = Console.ReadLine() ?? "";
                if (valasztas.Trim() != "")
                {
                    Ujradob(jatekos, valasztas);
                    Kiir("Te dobtál:   ", jatekos);
                }

                Dob(gep);
                Kiir("A gép dobott:", gep);

                int jatekosRang = Ertekel(jatekos);
                int gepRang = Ertekel(gep);
                Console.WriteLine($"Te: {KombinacioNev(jatekosRang)}, gép: {KombinacioNev(gepRang)}");

                // döntés: előbb a rang, egyenlőségnél az összeg
                if (jatekosRang > gepRang || (jatekosRang == gepRang && Osszeg(jatekos) > Osszeg(gep)))
                {
                    Console.WriteLine("Te nyertél!");
                    jatekosGyozelem++;
                }
                else if (jatekosRang < gepRang || Osszeg(jatekos) < Osszeg(gep))
                {
                    // ide már csak akkor jutunk, ha a játékos nem nyert: vagy kisebb a rang, vagy egyenlő és kisebb az összeg
                    Console.WriteLine("A gép nyert!");
                    gepGyozelem++;
                }
                else
                {
                    Console.WriteLine("Döntetlen!");
                    dontetlen++;
                }

                Console.Write("Új játék? (i/n): ");
                valasz = (Console.ReadLine() ?? "").ToLower();
            } while (valasz == "i");

            Console.WriteLine($"Állás: Te {jatekosGyozelem} – Gép {gepGyozelem} (döntetlen: {dontetlen})");
        }

        static void Dob(int[] kockak)
        {
            for (int i = 0; i < kockak.Length; i++)
            {
                kockak[i] = rnd.Next(1, 7); // 1..6
            }
        }

        // a szöveget szóközök mentén darabolja, és minden érvényes sorszámú kockát újradob
        static void Ujradob(int[] kockak, string valasztas)
        {
            string[] darabok = valasztas.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            foreach (string d in darabok)
            {
                try
                {
                    int sorszam = Convert.ToInt32(d);
                    if (sorszam >= 1 && sorszam <= 5)
                    {
                        kockak[sorszam - 1] = rnd.Next(1, 7); // sorszám 1-től, index 0-tól
                    }
                    else
                    {
                        Console.WriteLine($"Nincs {sorszam}. kocka, kihagyom.");
                    }
                }
                catch (FormatException)
                {
                    Console.WriteLine($"\"{d}\" nem sorszám, kihagyom.");
                }
            }
        }

        // gyakoriság: db[3] = hány darab hármas van a dobásban
        static int[] Megszamol(int[] kockak)
        {
            int[] db = new int[7]; // 0. elem nem használt
            foreach (int k in kockak)
            {
                db[k]++;
            }
            return db;
        }

        static int Ertekel(int[] kockak)
        {
            int[] db = Megszamol(kockak);

            // megszámoljuk, hány hármas-, kettes-, stb. csoport van
            int otos = 0, negyes = 0, harmas = 0, parok = 0;
            for (int ertek = 1; ertek <= 6; ertek++)
            {
                switch (db[ertek])
                {
                    case 5: otos++; break;
                    case 4: negyes++; break;
                    case 3: harmas++; break;
                    case 2: parok++; break;
                }
            }

            // a sorok: minden érték pontosan egyszer szerepel, és hiányzik az 1-es vagy a 6-os
            bool mindEgyszer = otos == 0 && negyes == 0 && harmas == 0 && parok == 0;

            // a vizsgálat sorrendje a legerősebbtől a leggyengébbig halad
            if (otos == 1) return 7;
            else if (negyes == 1) return 6;
            else if (harmas == 1 && parok == 1) return 5;
            else if (mindEgyszer && db[1] == 0) return 4; // 2-3-4-5-6
            else if (mindEgyszer && db[6] == 0) return 3; // 1-2-3-4-5
            else if (harmas == 1) return 2;
            else if (parok == 2) return 1;
            else return 0;
        }

        static string KombinacioNev(int rang)
        {
            switch (rang)
            {
                case 7: return "Nagypóker";
                case 6: return "Póker";
                case 5: return "Full";
                case 4: return "Nagysor";
                case 3: return "Kissor";
                case 2: return "Drill";
                case 1: return "Két pár";
                default: return "Pár vagy semmi";
            }
        }

        static int Osszeg(int[] kockak)
        {
            int osszeg = 0;
            foreach (int k in kockak)
            {
                osszeg += k;
            }
            return osszeg;
        }

        static void Kiir(string nev, int[] kockak)
        {
            Console.WriteLine($"{nev} {string.Join(" ", kockak)}");
        }
    }
}
