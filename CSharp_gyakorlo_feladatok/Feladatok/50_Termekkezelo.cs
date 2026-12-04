// ======================================================================
// 50. feladat – Termékkezelő menüs program
// Nehézség: ★★★★ | Téma: List<Termek>, menü (do – while, switch, try – catch), eljárások és függvények együtt
// ----------------------------------------------------------------------
// FELADAT:
//   Készíts menüs termékkezelő programot. A Termek osztályt (Nev, Ar, Db) megkapod.
//   Menü: 1 – felvétel, 2 – listázás, 3 – keresés névre, 4 – a készlet összértéke (Ar × Db összege), 5 – törlés sorszám alapján, 0 – kilépés.
//   Minden menüponthoz külön eljárás vagy függvény tartozzon (a lista a paramétere). A hibás számbevitelt try – catch kezelje, a program ne álljon le.
//
// PÉLDA FUTÁS:
//   1 – Felvétel  2 – Listázás  3 – Keresés  4 – Összérték  5 – Törlés  0 – Kilépés
//   Választás: 1
//   Név: Alma
//   Egységár (Ft): 300
//   Darabszám: 10
//   Termék felvéve.
//   (a menü újra megjelenik)
//   Választás: 2
//   1. Alma – 300 Ft, 10 db
//   Választás: 4
//   A készlet összértéke: 3000 Ft
//
// TIPP:
//   - A ciklus feltétele: while (valasztas != 0); a try – catch a ciklusmagban legyen (mint a 30. feladatban).
//   - Az összérték függvény (visszaad egy int-et), a többi lehet eljárás (void).
//   - Törlés előtt ellenőrizd, hogy a sorszám 1 és lista.Count között van-e; törlés: lista.RemoveAt(sorszam - 1).
// Használat: új Console App projekt (.NET, "Do not use top-level statements"), ez a fájl a Program.cs.
// ======================================================================
namespace Feladat50
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // TODO: ide írd a megoldást
        }

        static void Felvetel(List<Termek> lista)
        {
            // TODO
        }

        static void Listazas(List<Termek> lista)
        {
            // TODO
        }

        static void Kereses(List<Termek> lista)
        {
            // TODO
        }

        static int Osszertek(List<Termek> lista)
        {
            throw new NotImplementedException(); // TODO
        }

        static void Torles(List<Termek> lista)
        {
            // TODO
        }
    }

    // ezt az osztályt megkapod
    internal class Termek
    {
        public string Nev { get; set; }
        public int Ar { get; set; } // egységár forintban
        public int Db { get; set; } // készleten lévő darabszám

        public Termek(string nev, int ar, int db)
        {
            Nev = nev;
            Ar = ar;
            Db = db;
        }
    }
}
