// ======================================================================
// 50. feladat – Termékkezelő menüs program – MEGOLDÁS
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
// A megoldás a gondolatmenetet követő kommentekkel készült. Más helyes megoldás is lehet!
// Használat: új Console App projekt (.NET, "Do not use top-level statements"), ez a fájl a Program.cs.
// ======================================================================
namespace Feladat50
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Termek> lista = new List<Termek>(); // a program adatai: a lista minden menüpontnak átadódik
            int valasztas = -1; // kezdőérték, ami nem 0, így a ciklus biztosan elindul

            do
            {
                Console.WriteLine("1 – Felvétel  2 – Listázás  3 – Keresés  4 – Összérték  5 – Törlés  0 – Kilépés");
                try // a hibás bevitel itt ne állítsa le az egész programot
                {
                    Console.Write("Választás: ");
                    valasztas = Convert.ToInt32(Console.ReadLine());

                    switch (valasztas)
                    {
                        case 1: Felvetel(lista); break;
                        case 2: Listazas(lista); break;
                        case 3: Kereses(lista); break;
                        case 4:
                            Console.WriteLine($"A készlet összértéke: {Osszertek(lista)} Ft"); // a függvény értéke a kiírásba kerül
                            break;
                        case 5: Torles(lista); break;
                        case 0: Console.WriteLine("Viszlát!"); break;
                        default: Console.WriteLine("Ismeretlen menüpont"); break;
                    }
                }
                catch (Exception kivetel) // pl. betűt írtak számként: kiírjuk a hibát, és a menü újra jön
                {
                    Console.WriteLine(kivetel.Message);
                    valasztas = -1; // hiba után ne lépjen ki véletlenül a ciklusból
                }
            } while (valasztas != 0); // csak a 0-s választás lépteti ki a programot
        }

        // új termék bekérése és hozzáadása a listához
        static void Felvetel(List<Termek> lista)
        {
            Console.Write("Név: ");
            string nev = Console.ReadLine() ?? "";
            Console.Write("Egységár (Ft): ");
            int ar = Convert.ToInt32(Console.ReadLine()); // hibás szám esetén a hívó try – catch-e kezeli a kivételt
            Console.Write("Darabszám: ");
            int db = Convert.ToInt32(Console.ReadLine());

            lista.Add(new Termek(nev, ar, db));
            Console.WriteLine("Termék felvéve.");
        }

        // a lista kiírása sorszámmal
        static void Listazas(List<Termek> lista)
        {
            if (lista.Count == 0)
            {
                Console.WriteLine("A lista üres.");
            }
            else
            {
                for (int i = 0; i < lista.Count; i++)
                {
                    Console.WriteLine($"{i + 1}. {lista[i].Nev} – {lista[i].Ar} Ft, {lista[i].Db} db"); // sorszám: index + 1
                }
            }
        }

        // keresés a névben (kis-nagybetűre nem érzékenyen)
        static void Kereses(List<Termek> lista)
        {
            Console.Write("Keresett névrészlet: ");
            string reszlet = (Console.ReadLine() ?? "").ToLower();

            bool talalt = false; // jelző: volt-e legalább egy találat
            foreach (Termek t in lista)
            {
                if (t.Nev.ToLower().Contains(reszlet))
                {
                    Console.WriteLine($"{t.Nev} – {t.Ar} Ft, {t.Db} db");
                    talalt = true;
                }
            }
            if (!talalt)
            {
                Console.WriteLine("Nincs találat.");
            }
        }

        // függvény: a készlet összértéke (egységár × darabszám összege)
        static int Osszertek(List<Termek> lista)
        {
            int osszeg = 0;
            foreach (Termek t in lista)
            {
                osszeg += t.Ar * t.Db;
            }
            return osszeg;
        }

        // törlés sorszám alapján
        static void Torles(List<Termek> lista)
        {
            Listazas(lista); // előbb megmutatjuk a sorszámokat
            if (lista.Count > 0)
            {
                Console.Write("Törlendő sorszám: ");
                int sorszam = Convert.ToInt32(Console.ReadLine());
                if (sorszam >= 1 && sorszam <= lista.Count) // csak létező sorszámot törlünk
                {
                    lista.RemoveAt(sorszam - 1); // a sorszám 1-től, az index 0-tól indul
                    Console.WriteLine("Termék törölve.");
                }
                else
                {
                    Console.WriteLine("Nincs ilyen sorszám.");
                }
            }
        }
    }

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
