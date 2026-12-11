// ======================================================================
// 6. feladat – Szövegvizsgáló – MEGOLDÁS
// Nehézség: ★★★ | Téma: string bejárása, bool és int függvény, lista
// ----------------------------------------------------------------------
// FELADAT:
//   Kérj be szavakat üres sorig, és tedd őket listába.
//   Minden szóról írd ki a magánhangzók számát, és hogy palindrom-e (visszafelé is ugyanaz).
//   Elég a kisbetűs szavakkal foglalkozni.
//
//   ELJÁRÁSOK ÉS FÜGGVÉNYEK:
//     static int Maganhangzok(string szo)
//         függvény | kapja: egy szó | visszaadja: a magánhangzók száma
//     static string Megfordit(string szo)
//         függvény | kapja: egy szó | visszaadja: a szó visszafelé
//     static bool Palindrom(string szo)
//         függvény | kapja: egy szó | visszaadja: true, ha visszafelé is ugyanaz
//     static void Kiir(List<string> szavak)
//         eljárás | kapja: a szavak listája | nem ad vissza semmit
//
// PÉLDA FUTÁS:
//   Szó: görög
//   Szó: alma
//   Szó:
//   görög: 2 magánhangzó, palindrom
//   alma: 2 magánhangzó, nem palindrom
//
// Más helyes megoldás is lehet!
// Használat: új Console App projekt (.NET, "Do not use top-level statements"), ez a fájl a Program.cs.
// ======================================================================
namespace Kozep06
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<string> szavak = new List<string>();

            Console.Write("Szó: ");
            string szo = Console.ReadLine();

            while (szo != "")
            {
                szavak.Add(szo);
                Console.Write("Szó: ");
                szo = Console.ReadLine();
            }

            Kiir(szavak);
        }

        static int Maganhangzok(string szo)
        {
            int db = 0;
            foreach (char betu in szo)
            {
                if ("aáeéiíoóöőuúüű".Contains(betu))
                {
                    db++;
                }
            }
            return db;
        }

        static string Megfordit(string szo)
        {
            string eredmeny = "";
            for (int i = szo.Length - 1; i >= 0; i--)
            {
                eredmeny += szo[i];
            }
            return eredmeny;
        }

        static bool Palindrom(string szo)
        {
            return szo == Megfordit(szo);
        }

        static void Kiir(List<string> szavak)
        {
            foreach (string szo in szavak)
            {
                string jelleg = "nem palindrom";
                if (Palindrom(szo))
                {
                    jelleg = "palindrom";
                }
                Console.WriteLine($"{szo}: {Maganhangzok(szo)} magánhangzó, {jelleg}");
            }
        }
    }
}
