// ======================================================================
// 56. feladat – Torpedó (egyszemélyes) – MEGOLDÁS
// Nehézség: ★★★★ | Téma: kétdimenziós tömb, Random elhelyezés ütközés nélkül, switch, függvények, koordináta feldolgozása
// ----------------------------------------------------------------------
// FELADAT:
//   A gép egy 5×5-ös táblára (int[,]) véletlenszerűen elrejt 4 darab egymezős hajót (két hajó nem lehet ugyanazon a mezőn).
//   A mezők értéke: 0 = víz, 1 = hajó, 2 = talált hajó, 3 = célt tévesztett lövés.
//   A játékosnak 12 lövése van. Lövés megadása: sorbetű + oszlopszám, pl. "B3" (A..E, 1..5, kis betű is jó).
//   - A betűt switch alakítsa sorindexszé (A → 0, ... E → 4). Hibás koordinátánál kérd újra.
//   - Ha oda már lőtt (2 vagy 3), írd ki, és ne vonj le lövést.
//   - Találatnál írd ki: "Talált, süllyedt!". Mellé lövésnél segíts: írd ki, hány hajó van összesen
//     a lövés sorában és oszlopában.
//   - Minden lövés előtt rajzold ki a táblát: '~' = ismeretlen, 'X' = találat, 'o' = mellé. (A hajókat ne mutasd!)
//   - Ha minden hajó elsüllyedt: nyert; ha elfogytak a lövések: vesztett, és rajzold ki a táblát a hajókkal ('H').
//
// KÖTELEZŐ FÜGGVÉNYEK:
//   static void HajokElhelyez(int[,] tabla, int db)
//   static void Rajzol(int[,] tabla, bool hajokLatszanak)
//   static bool Koordinata(string be, out int sor, out int oszlop)   – true, ha érvényes
//   static int HajokSorbanOszlopban(int[,] tabla, int sor, int oszlop)
//
// PÉLDA FUTÁS:
//     1 2 3 4 5
//   A ~ ~ ~ ~ ~
//   B ~ ~ ~ ~ ~
//   C ~ ~ ~ ~ ~
//   D ~ ~ ~ ~ ~
//   E ~ ~ ~ ~ ~
//   Lövések: 12, hátralévő hajók: 4
//   Lövés: B3
//   Mellé! Ebben a sorban és oszlopban 2 hajó van.
//   ...
//   Lövés: C4
//   Talált, süllyedt!
//
// A megoldás a gondolatmenetet követő kommentekkel készült. Más helyes megoldás is lehet!
// Használat: új Console App projekt (.NET, "Do not use top-level statements"), ez a fájl a Program.cs.
// ======================================================================
namespace Feladat56
{
    internal class Program
    {
        static Random rnd = new Random();
        const int Meret = 5;
        const int HajoDb = 4;

        static void Main(string[] args)
        {
            int[,] tabla = new int[Meret, Meret]; // kezdetben minden mező 0 = víz
            HajokElhelyez(tabla, HajoDb);

            int lovesek = 12;
            int hatravan = HajoDb;

            while (lovesek > 0 && hatravan > 0)
            {
                Rajzol(tabla, false);
                Console.WriteLine($"Lövések: {lovesek}, hátralévő hajók: {hatravan}");

                Console.Write("Lövés: ");
                string be = Console.ReadLine() ?? "";
                if (!Koordinata(be, out int sor, out int oszlop))
                {
                    Console.WriteLine("Hibás koordináta! Példa: B3");
                    continue; // vissza a ciklus elejére, lövés nem vész el
                }

                switch (tabla[sor, oszlop])
                {
                    case 0: // víz
                        tabla[sor, oszlop] = 3;
                        lovesek--;
                        Console.WriteLine($"Mellé! Ebben a sorban és oszlopban {HajokSorbanOszlopban(tabla, sor, oszlop)} hajó van.");
                        break;
                    case 1: // hajó
                        tabla[sor, oszlop] = 2;
                        lovesek--;
                        hatravan--;
                        Console.WriteLine("Talált, süllyedt!");
                        break;
                    default: // 2 vagy 3: ide már lőtt
                        Console.WriteLine("Ide már lőttél!");
                        break;
                }
                Console.WriteLine();
            }

            if (hatravan == 0)
            {
                Rajzol(tabla, false);
                Console.WriteLine($"Győztél! Minden hajó elsüllyedt, {lovesek} lövésed maradt.");
            }
            else
            {
                Console.WriteLine("Elfogytak a lövéseid. A hajók helye:");
                Rajzol(tabla, true);
            }
        }

        // véletlen mezőt választunk; ha ott már hajó van, újat húzunk
        static void HajokElhelyez(int[,] tabla, int db)
        {
            int lerakva = 0;
            while (lerakva < db)
            {
                int sor = rnd.Next(tabla.GetLength(0));
                int oszlop = rnd.Next(tabla.GetLength(1));
                if (tabla[sor, oszlop] == 0)
                {
                    tabla[sor, oszlop] = 1;
                    lerakva++;
                }
            }
        }

        static void Rajzol(int[,] tabla, bool hajokLatszanak)
        {
            Console.Write("  ");
            for (int j = 0; j < tabla.GetLength(1); j++)
            {
                Console.Write($"{j + 1} ");
            }
            Console.WriteLine();

            for (int i = 0; i < tabla.GetLength(0); i++)
            {
                Console.Write($"{(char)('A' + i)} "); // 'A' + 0 = 'A', 'A' + 1 = 'B', ...
                for (int j = 0; j < tabla.GetLength(1); j++)
                {
                    char jel;
                    switch (tabla[i, j])
                    {
                        case 1: jel = hajokLatszanak ? 'H' : '~'; break;
                        case 2: jel = 'X'; break;
                        case 3: jel = 'o'; break;
                        default: jel = '~'; break;
                    }
                    Console.Write($"{jel} ");
                }
                Console.WriteLine();
            }
        }

        // "B3" → sor = 1, oszlop = 2; az out paraméterekben adjuk vissza a két indexet
        static bool Koordinata(string be, out int sor, out int oszlop)
        {
            sor = -1;
            oszlop = -1;
            be = be.Trim().ToUpper();
            if (be.Length != 2)
            {
                return false;
            }

            switch (be[0])
            {
                case 'A': sor = 0; break;
                case 'B': sor = 1; break;
                case 'C': sor = 2; break;
                case 'D': sor = 3; break;
                case 'E': sor = 4; break;
                default: return false;
            }

            // a számjegy karakter csak '1'..'5' lehet
            if (be[1] < '1' || be[1] > '5')
            {
                return false;
            }
            oszlop = be[1] - '1'; // karakterek kivonása: '3' - '1' = 2, vagyis a 3. oszlop indexe
            return true;
        }

        // hány még el nem süllyesztett hajó van a megadott sorban és oszlopban összesen
        static int HajokSorbanOszlopban(int[,] tabla, int sor, int oszlop)
        {
            int db = 0;
            for (int j = 0; j < tabla.GetLength(1); j++)
            {
                if (tabla[sor, j] == 1) db++;
            }
            for (int i = 0; i < tabla.GetLength(0); i++)
            {
                if (tabla[i, oszlop] == 1) db++;
            }
            return db; // a metszéspontot (a lövés helyét) nem kell levonni: ott most víz volt
        }
    }
}
