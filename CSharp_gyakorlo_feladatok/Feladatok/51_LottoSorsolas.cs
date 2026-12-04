// ======================================================================
// 51. feladat – Lottósorsolás (ötös és hatos lottó)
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
// TIPP:
//   - A SzamBeker egy végtelen while (true) ciklus, amelyből a helyes számnál return lép ki; a try – catch a cikluson belül legyen.
//   - Ismétlés nélküli sorsolás: húzz egy számot, és csak akkor tedd a tömbbe, ha a Tartalmaz(tomb, i, szam) hamis.
//   - rnd.Next(1, max + 1) – a felső határ kizárt! Növekvő sorrend: Array.Sort(tomb).
//   - Az értékelésnél két külön switch kell (ötös és hatos lottó), amit egy if választ ki.
// Használat: új Console App projekt (.NET, "Do not use top-level statements"), ez a fájl a Program.cs.
// ======================================================================
namespace Feladat51
{
    internal class Program
    {

        static void Main(string[] args)
        {
            // TODO: ide írd a megoldást
        }

        static int SzamBeker(string szoveg, int min, int max)
        {
            throw new NotImplementedException(); // TODO
        }

        static bool Tartalmaz(int[] tomb, int db, int szam)
        {
            throw new NotImplementedException(); // TODO
        }

        static int[] Sorsol(int db, int max)
        {
            throw new NotImplementedException(); // TODO
        }

        static int Talalatok(int[] tipp, int[] nyero)
        {
            throw new NotImplementedException(); // TODO
        }

        static void Kiir(string cim, int[] tomb)
        {
            // TODO
        }
    }
}
