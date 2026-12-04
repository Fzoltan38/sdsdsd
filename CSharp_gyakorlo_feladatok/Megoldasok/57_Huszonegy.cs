// ======================================================================
// 57. feladat – Huszonegy magyar kártyával – MEGOLDÁS
// Nehézség: ★★★★ | Téma: List<string> pakli, keverés Random-mal, switch kártyaértékre, függvények listával, do – while
// ----------------------------------------------------------------------
// FELADAT:
//   Készíts egy 32 lapos magyar kártyapaklit egy List<string>-be a Szinek és Figurak tömbökből ("Piros Ász", "Tök VII", ...).
//   Keverd meg a paklit (cserés keverés Random-mal), majd játsszatok huszonegyet a géppel (bank):
//   - A lapok értéke (switch a figurára): VII = 7, VIII = 8, IX = 9, X = 10, Alsó = 2, Felső = 3, Király = 4, Ász = 11.
//   - A játékos 2 lapot kap, majd addig kérhet lapot (h = húz, m = megáll), amíg meg nem áll vagy 21 fölé nem megy.
//     Kivétel: két ász (22) azonnal nyer – „Ász-ász, nyertél!”.
//   - 21 fölött a játékos „besokallt”, és vesztett.
//   - Ezután a bank húz: addig kér lapot, amíg 17 alatt van. Ha 21 fölé megy, a játékos nyer.
//   - Egyébként a nagyobb pontszám nyer, egyenlőségnél a bank.
//   - Fogadj zsetonra: kezdetben 100 zseton, minden kör elején tét (1..zseton), nyerésnél +tét, vesztésnél –tét.
//     Új kör előtt mindig friss, megkevert pakli legyen. Játék vége: "n" válasz vagy elfogyott a zseton.
//
// KÖTELEZŐ FÜGGVÉNYEK:
//   static List<string> PakliKeszit()
//   static void Kever(List<string> pakli)
//   static string Huz(List<string> pakli)               – a pakli első lapját kiveszi és visszaadja
//   static int Ertek(string kartya)                     – switch a figura nevére
//   static int Osszeg(List<string> kez)
//   static void KezKiir(string nev, List<string> kez)
//
// PÉLDA FUTÁS:
//   Zseton: 100
//   Tét: 20
//   Te: Makk X, Zöld Felső  (13)
//   Húzol vagy megállsz? (h/m): h
//   Te: Makk X, Zöld Felső, Tök VII  (20)
//   Húzol vagy megállsz? (h/m): m
//   Bank: Piros Király, Tök Ász  (15)
//   Bank: Piros Király, Tök Ász, Zöld IX  (24)
//   A bank besokallt, nyertél!
//   Zseton: 120
//   Új kör? (i/n): n
//
// A megoldás a gondolatmenetet követő kommentekkel készült. Más helyes megoldás is lehet!
// Használat: új Console App projekt (.NET, "Do not use top-level statements"), ez a fájl a Program.cs.
// ======================================================================
namespace Feladat57
{
    internal class Program
    {
        static Random rnd = new Random();

        // ezeket a tömböket megkapod
        static string[] Szinek = { "Piros", "Tök", "Zöld", "Makk" };
        static string[] Figurak = { "VII", "VIII", "IX", "X", "Alsó", "Felső", "Király", "Ász" };

        static void Main(string[] args)
        {
            int zseton = 100;
            string valasz = "i";

            while (zseton > 0 && valasz == "i")
            {
                Console.WriteLine($"Zseton: {zseton}");
                int tet = SzamBeker("Tét: ", 1, zseton);

                List<string> pakli = PakliKeszit(); // minden körben friss pakli
                Kever(pakli);

                List<string> jatekos = new List<string>();
                List<string> bank = new List<string>();
                jatekos.Add(Huz(pakli));
                jatekos.Add(Huz(pakli));

                // eredmény: 1 = a játékos nyert, -1 = a bank nyert
                int eredmeny;

                if (Osszeg(jatekos) == 22) // csak két ász adhat 22-t két lapból
                {
                    KezKiir("Te", jatekos);
                    Console.WriteLine("Ász-ász, nyertél!");
                    eredmeny = 1;
                }
                else
                {
                    // a játékos köre
                    string lepes;
                    do
                    {
                        KezKiir("Te", jatekos);
                        if (Osszeg(jatekos) >= 21)
                        {
                            break; // 21-nél nincs értelme húzni, fölötte pedig már vége
                        }
                        Console.Write("Húzol vagy megállsz? (h/m): ");
                        lepes = (Console.ReadLine() ?? "").ToLower();
                        if (lepes == "h")
                        {
                            jatekos.Add(Huz(pakli));
                        }
                    } while (lepes != "m");

                    int jatekosPont = Osszeg(jatekos);
                    if (jatekosPont > 21)
                    {
                        Console.WriteLine("Besokalltál, vesztettél!");
                        eredmeny = -1;
                    }
                    else
                    {
                        // a bank köre: 17 alatt mindig húz
                        bank.Add(Huz(pakli));
                        bank.Add(Huz(pakli));
                        KezKiir("Bank", bank);
                        while (Osszeg(bank) < 17)
                        {
                            bank.Add(Huz(pakli));
                            KezKiir("Bank", bank);
                        }

                        int bankPont = Osszeg(bank);
                        if (bankPont > 21)
                        {
                            Console.WriteLine("A bank besokallt, nyertél!");
                            eredmeny = 1;
                        }
                        else if (jatekosPont > bankPont)
                        {
                            Console.WriteLine($"{jatekosPont} – {bankPont}, nyertél!");
                            eredmeny = 1;
                        }
                        else
                        {
                            Console.WriteLine($"{jatekosPont} – {bankPont}, a bank nyert.");
                            eredmeny = -1;
                        }
                    }
                }

                zseton += eredmeny * tet; // nyerésnél +tét, vesztésnél –tét

                if (zseton > 0)
                {
                    Console.WriteLine($"Zseton: {zseton}");
                    Console.Write("Új kör? (i/n): ");
                    valasz = (Console.ReadLine() ?? "").ToLower();
                }
                else
                {
                    Console.WriteLine("Elfogyott a zsetonod.");
                }
                Console.WriteLine();
            }

            Console.WriteLine($"Játék vége, végső egyenleg: {zseton} zseton");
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

        // egymásba ágyazott ciklus: minden színhez minden figura
        static List<string> PakliKeszit()
        {
            List<string> pakli = new List<string>();
            foreach (string szin in Szinek)
            {
                foreach (string figura in Figurak)
                {
                    pakli.Add($"{szin} {figura}");
                }
            }
            return pakli;
        }

        // keverés: minden helyen álló lapot kicserélünk egy véletlen helyen állóval
        static void Kever(List<string> pakli)
        {
            for (int i = 0; i < pakli.Count; i++)
            {
                int j = rnd.Next(pakli.Count);
                string seged = pakli[i];
                pakli[i] = pakli[j];
                pakli[j] = seged;
            }
        }

        static string Huz(List<string> pakli)
        {
            string lap = pakli[0];
            pakli.RemoveAt(0); // a kihúzott lap kikerül a pakliból
            return lap;
        }

        static int Ertek(string kartya)
        {
            // "Piros Ász" → a szóköz utáni rész a figura
            string figura = kartya.Split(' ')[1];
            switch (figura)
            {
                case "VII": return 7;
                case "VIII": return 8;
                case "IX": return 9;
                case "X": return 10;
                case "Alsó": return 2;
                case "Felső": return 3;
                case "Király": return 4;
                case "Ász": return 11;
                default: return 0;
            }
        }

        static int Osszeg(List<string> kez)
        {
            int osszeg = 0;
            foreach (string lap in kez)
            {
                osszeg += Ertek(lap);
            }
            return osszeg;
        }

        static void KezKiir(string nev, List<string> kez)
        {
            Console.WriteLine($"{nev}: {string.Join(", ", kez)}  ({Osszeg(kez)})");
        }
    }
}
