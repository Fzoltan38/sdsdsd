// ======================================================================
// 57. feladat – Huszonegy magyar kártyával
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
// TIPP:
//   - Pakli: két egymásba ágyazott foreach (szín × figura) → 4 × 8 = 32 lap, pl. $"{szin} {figura}".
//   - Keverés: minden i indexre válassz egy véletlen j-t, és cseréld meg a két lapot segédváltozóval.
//   - Húzás: a pakli[0] lapot elmented, majd pakli.RemoveAt(0).
//   - Figura a lap nevéből: kartya.Split(' ')[1]; erre írj switch-et.
//   - Az eredményt érdemes egy int-ben tárolni (1 = nyert, -1 = vesztett), így a zseton: zseton += eredmeny * tet.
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
            // TODO: ide írd a megoldást
        }

        static int SzamBeker(string szoveg, int min, int max)
        {
            throw new NotImplementedException(); // TODO
        }

        static List<string> PakliKeszit()
        {
            throw new NotImplementedException(); // TODO
        }

        static void Kever(List<string> pakli)
        {
            // TODO
        }

        static string Huz(List<string> pakli)
        {
            throw new NotImplementedException(); // TODO
        }

        static int Ertek(string kartya)
        {
            throw new NotImplementedException(); // TODO
        }

        static int Osszeg(List<string> kez)
        {
            throw new NotImplementedException(); // TODO
        }

        static void KezKiir(string nev, List<string> kez)
        {
            // TODO
        }
    }
}
