// ======================================================================
// 48. feladat – Keresés és szűrés objektumlistában
// Nehézség: ★★★★ | Téma: List<Tanulo>, string.Contains, foreach, LINQ Where
// ----------------------------------------------------------------------
// FELADAT:
//   A Tanulo osztályt és a listát megkapod (Anna 5, Bence 3, Csilla 4, Dávid 5, Emese 2, Annamária 5), valamint a ListaKiir eljárást.
//   Írj egy static List<Tanulo> Kereses(List<Tanulo> lista, string reszlet) függvényt, amely visszaadja azokat, akiknek a nevében szerepel a megadott részlet (kis- és nagybetűre nem érzékenyen).
//   Írj egy static List<Tanulo> Otosok(List<Tanulo> lista) függvényt foreach-csel, és egy másikat OtosokLinq néven LINQ Where-rel, amely az 5-ös jegyűeket adja vissza.
//   A Main-ben kérj be egy névrészletet, írd ki a találatokat, majd az ötösöket.
//
// PÉLDA FUTÁS:
//   Keresett névrészlet: ann
//   Találatok:
//   Anna (5)
//   Annamária (5)
//   Ötösök:
//   Anna (5)
//   Dávid (5)
//   Annamária (5)
//
// TIPP:
//   - Kis-nagybetű: nev.ToLower().Contains(reszlet.ToLower())
//   - Az eredménylistát a függvényen belül hozd létre (new List<Tanulo>()), és add hozzá a találatokat.
//   - LINQ: lista.Where(t => t.Jegy == 5).ToList();
// Használat: új Console App projekt (.NET, "Do not use top-level statements"), ez a fájl a Program.cs.
// ======================================================================
namespace Feladat48
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // TODO: ide írd a megoldást
        }

        // ezt az eljárást megkapod
        static void ListaKiir(List<Tanulo> lista)
        {
            foreach (Tanulo t in lista)
            {
                Console.WriteLine($"{t.Nev} ({t.Jegy})");
            }
        }

        static List<Tanulo> Kereses(List<Tanulo> lista, string reszlet)
        {
            throw new NotImplementedException(); // TODO
        }

        static List<Tanulo> Otosok(List<Tanulo> lista)
        {
            throw new NotImplementedException(); // TODO
        }

        static List<Tanulo> OtosokLinq(List<Tanulo> lista)
        {
            throw new NotImplementedException(); // TODO
        }
    }

    // ezt az osztályt megkapod
    internal class Tanulo
    {
        public string Nev { get; set; }
        public int Jegy { get; set; }

        // konstruktor: létrehozáskor azonnal megadhatjuk az adatokat
        public Tanulo(string nev, int jegy)
        {
            Nev = nev;
            Jegy = jegy;
        }
    }
}
