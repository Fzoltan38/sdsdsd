// ======================================================================
// 29. feladat – Kő–papír–olló döntetlen-kezeléssel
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
// TIPP:
//   - A gép akkor nyer, ha: sajat == 0 && gep == 1 || sajat == 1 && gep == 2 || sajat == 2 && gep == 0.
//   - Három ág kell: döntetlen, a gép nyer, különben te nyertél.
// Használat: új Console App projekt (.NET, "Do not use top-level statements"), ez a fájl a Program.cs.
// ======================================================================
namespace Feladat29
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // TODO: ide írd a megoldást
        }
    }
}
