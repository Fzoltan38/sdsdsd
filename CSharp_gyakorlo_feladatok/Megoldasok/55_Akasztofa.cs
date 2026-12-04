// ======================================================================
// 55. feladat – Akasztófa – MEGOLDÁS
// Nehézség: ★★★★ | Téma: Random választás tömbből, char[] tömb, List<char>, switch rajzhoz, bool függvények, string kezelés
// ----------------------------------------------------------------------
// FELADAT:
//   A program a Szavak tömbből véletlenszerűen választ egy szót. A játékos betűket tippel, 6 hibázási lehetősége van.
//   - A kitalált állapotot egy char[] tömb tárolja: kezdetben minden betű helyén '_' áll.
//   - Csak egyetlen betűt fogadj el (string hossza 1, char.IsLetter). Kisbetűsítsd a tippet.
//   - Ha a betűt már tippelte (List<char> tippek), írd ki: "Ezt a betűt már próbáltad!" – ez nem számít hibának.
//   - Ha a betű benne van a szóban, fedd fel minden előfordulását; ha nincs, nőjön a hibák száma.
//   - Minden kör elején rajzold ki az akasztófát a hibák száma szerint (switch, 0..6 eset), az állapotot,
//     a már tippelt betűket és a hátralévő életeket.
//   - A játék véget ér, ha minden betű ki van találva (nyert), vagy elérte a 6 hibát (vesztett, írd ki a szót).
//
// KÖTELEZŐ FÜGGVÉNYEK:
//   static char BetuBeker(List<char> tippek)                       – érvényes, még nem tippelt betűt ad vissza
//   static int Felfed(string szo, char[] allapot, char betu)       – felfedi a betűt, visszaadja, hány helyen volt
//   static bool Kitalalta(char[] allapot)                          – van-e még '_'
//   static void Rajzol(int hibak)                                  – switch
//
// PÉLDA FUTÁS:
//     +---+
//     |   |
//         |
//         |
//         |
//   =======
//   Szó: _ _ _ _ _ _ _ _
//   Tippelt betűk:
//   Életek: 6
//   Betű: a
//   Van benne: 1 db.
//   ...
//   Gratulálok, kitaláltad: számítógép  (2 hibával)
//
// A megoldás a gondolatmenetet követő kommentekkel készült. Más helyes megoldás is lehet!
// Használat: új Console App projekt (.NET, "Do not use top-level statements"), ez a fájl a Program.cs.
// ======================================================================
namespace Feladat55
{
    internal class Program
    {
        // ezt a tömböt megkapod (bővítheted)
        static string[] Szavak = { "program", "változó", "ciklus", "függvény", "tömb", "elágazás", "lista", "véletlen", "számítógép", "billentyűzet" };
        const int MaxHiba = 6;

        static void Main(string[] args)
        {
            Random rnd = new Random();
            string szo = Szavak[rnd.Next(Szavak.Length)]; // véletlen index 0..Length-1

            char[] allapot = new char[szo.Length];
            for (int i = 0; i < allapot.Length; i++)
            {
                allapot[i] = '_';
            }

            List<char> tippek = new List<char>();
            int hibak = 0;

            while (hibak < MaxHiba && !Kitalalta(allapot))
            {
                Rajzol(hibak);
                Console.WriteLine($"Szó: {string.Join(" ", allapot)}");
                Console.WriteLine($"Tippelt betűk: {string.Join(", ", tippek)}");
                Console.WriteLine($"Életek: {MaxHiba - hibak}");

                char betu = BetuBeker(tippek);
                tippek.Add(betu);

                int talalat = Felfed(szo, allapot, betu);
                if (talalat > 0)
                {
                    Console.WriteLine($"Van benne: {talalat} db.");
                }
                else
                {
                    Console.WriteLine("Nincs benne.");
                    hibak++;
                }
                Console.WriteLine();
            }

            // a ciklus után eldöntjük, miért ért véget
            if (Kitalalta(allapot))
            {
                Console.WriteLine($"Gratulálok, kitaláltad: {szo}  ({hibak} hibával)");
            }
            else
            {
                Rajzol(hibak);
                Console.WriteLine($"Vesztettél! A szó ez volt: {szo}");
            }
        }

        static char BetuBeker(List<char> tippek)
        {
            while (true)
            {
                Console.Write("Betű: ");
                string be = (Console.ReadLine() ?? "").Trim().ToLower();

                if (be.Length != 1 || !char.IsLetter(be[0]))
                {
                    Console.WriteLine("Pontosan egy betűt adj meg!");
                }
                else if (tippek.Contains(be[0]))
                {
                    Console.WriteLine("Ezt a betűt már próbáltad!");
                }
                else
                {
                    return be[0];
                }
            }
        }

        // a betű minden előfordulását felfedi; a char[] tömb referencia szerint adódik át, így a változás látszik a Main-ben
        static int Felfed(string szo, char[] allapot, char betu)
        {
            int db = 0;
            for (int i = 0; i < szo.Length; i++)
            {
                if (szo[i] == betu)
                {
                    allapot[i] = betu;
                    db++;
                }
            }
            return db;
        }

        static bool Kitalalta(char[] allapot)
        {
            foreach (char c in allapot)
            {
                if (c == '_')
                {
                    return false;
                }
            }
            return true;
        }

        // minden hibaszámhoz más rajz tartozik
        static void Rajzol(int hibak)
        {
            // a fej, test, kezek, lábak sorai hibánként telnek meg
            string fej = "      ", test = "      ", lab = "      ";
            switch (hibak)
            {
                case 0: break; // üres akasztófa
                case 1: fej = "  O   "; break;
                case 2: fej = "  O   "; test = "  |   "; break;
                case 3: fej = "  O   "; test = " /|   "; break;
                case 4: fej = "  O   "; test = " /|\\  "; break;
                case 5: fej = "  O   "; test = " /|\\  "; lab = " /    "; break;
                default: fej = "  O   "; test = " /|\\  "; lab = " / \\  "; break; // 6 vagy több
            }
            Console.WriteLine("  +---+");
            Console.WriteLine("  |   |");
            Console.WriteLine(fej + "|");
            Console.WriteLine(test + "|");
            Console.WriteLine(lab + "|");
            Console.WriteLine("=======");
        }
    }
}
