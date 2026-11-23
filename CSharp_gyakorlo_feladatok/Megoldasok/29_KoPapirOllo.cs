// ======================================================================
// 29. feladat – Kő–papír–olló döntetlen-kezeléssel – MEGOLDÁS
// Nehézség: ★★★★ | Téma: Random, do – while, összetett feltétel (&&, ||), else if
// ----------------------------------------------------------------------
// FELADAT:
//   Írj kő–papír–olló játékot (0 – kő, 1 – papír, 2 – olló). A gép véletlenszerűen választ, te számot adsz meg.
//   Döntetlen esetén írja ki: Döntetlen, újra!, és játsszatok újra. Csak valódi győzelemnél legyen vége a játéknak,
//   és ilyenkor jelezze, ki nyert (az órai változat döntetlennél is „Te nyertél”-t írt, ezt javítsd ki).
//
// PÉLDA FUTÁS:
//   Kérek egy számot 0-2 között: 1
//   A gép tippje: 1
//   Döntetlen, újra!
//   Kérek egy számot 0-2 között: 0
//   A gép tippje: 2
//   Te nyertél
//
// A megoldás a gondolatmenetet követő kommentekkel készült. Más helyes megoldás is lehet!
// Használat: új Console App projekt (.NET, "Do not use top-level statements"), ez a fájl a Program.cs.
// ======================================================================
namespace Feladat29
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Random rnd = new Random();
            int gep; // a gép választása: 0 kő, 1 papír, 2 olló
            int sajat; // a te választásod

            do
            {
                gep = rnd.Next(0, 3); // 0, 1 vagy 2 (a 3 már nem szerepel)
                Console.Write("Kérek egy számot 0-2 között: ");
                sajat = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine($"A gép tippje: {gep}");

                if (gep == sajat) // először a döntetlent kezeljük külön
                {
                    Console.WriteLine("Döntetlen, újra!");
                }
                else if (sajat == 0 && gep == 1 || sajat == 1 && gep == 2 || sajat == 2 && gep == 0)
                {
                    Console.WriteLine("A gép nyert"); // kő–papír, papír–olló, olló–kő: a gép győz
                }
                else // ami nem döntetlen és nem a gép nyert: te nyertél
                {
                    Console.WriteLine("Te nyertél");
                }
            } while (gep == sajat); // döntetlennél újrakezdjük
        }
    }
}
