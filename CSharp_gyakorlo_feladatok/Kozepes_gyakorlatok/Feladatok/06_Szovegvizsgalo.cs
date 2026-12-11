// ======================================================================
// 6. feladat – Szövegvizsgáló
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
// TIPP:
//   - A magánhangzók: "aáeéiíoóöőuúüű".Contains(betu)
//   - A fordított szót úgy kapod meg, hogy a betűket hátulról előre fűzöd egy üres stringhez.
// Használat: új Console App projekt (.NET, "Do not use top-level statements"), ez a fájl a Program.cs.
// ======================================================================
namespace Kozep06
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // TODO: ide írd a megoldást
        }

        static int Maganhangzok(string szo)
        {
            return 0; // TODO
        }

        static string Megfordit(string szo)
        {
            return ""; // TODO
        }

        static bool Palindrom(string szo)
        {
            return false; // TODO
        }

        static void Kiir(List<string> szavak)
        {
            // TODO
        }
    }
}
