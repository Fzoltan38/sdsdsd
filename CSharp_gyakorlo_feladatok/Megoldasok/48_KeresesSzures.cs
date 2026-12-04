// ======================================================================
// 48. feladat – Keresés és szűrés objektumlistában – MEGOLDÁS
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
// A megoldás a gondolatmenetet követő kommentekkel készült. Más helyes megoldás is lehet!
// Használat: új Console App projekt (.NET, "Do not use top-level statements"), ez a fájl a Program.cs.
// ======================================================================
namespace Feladat48
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Tanulo> lista = new List<Tanulo>
            {
                new Tanulo("Anna", 5),
                new Tanulo("Bence", 3),
                new Tanulo("Csilla", 4),
                new Tanulo("Dávid", 5),
                new Tanulo("Emese", 2),
                new Tanulo("Annamária", 5)
            };

            Console.Write("Keresett névrészlet: ");
            string reszlet = Console.ReadLine() ?? ""; // ?? "": ha null jönne, üres szöveget használunk

            Console.WriteLine("Találatok:");
            ListaKiir(Kereses(lista, reszlet)); // a függvény eredménye rögtön az eljárás paramétere

            Console.WriteLine("Ötösök:");
            ListaKiir(Otosok(lista)); // az OtosokLinq ugyanezt adná
        }

        // ezt az eljárást megkaptuk
        static void ListaKiir(List<Tanulo> lista)
        {
            foreach (Tanulo t in lista)
            {
                Console.WriteLine($"{t.Nev} ({t.Jegy})");
            }
        }

        // azokat adja vissza, akiknek a nevében szerepel a részlet (kis-nagybetűre nem érzékenyen)
        static List<Tanulo> Kereses(List<Tanulo> lista, string reszlet)
        {
            List<Tanulo> talalatok = new List<Tanulo>(); // új, üres eredménylista
            foreach (Tanulo t in lista)
            {
                if (t.Nev.ToLower().Contains(reszlet.ToLower())) // mindkettőt kisbetűssé alakítjuk az összehasonlításhoz
                {
                    talalatok.Add(t);
                }
            }
            return talalatok;
        }

        // az 5-ös jegyűek foreach-csel
        static List<Tanulo> Otosok(List<Tanulo> lista)
        {
            List<Tanulo> eredmeny = new List<Tanulo>();
            foreach (Tanulo t in lista)
            {
                if (t.Jegy == 5)
                {
                    eredmeny.Add(t);
                }
            }
            return eredmeny;
        }

        // ugyanez LINQ-val: a Where a feltételnek megfelelő elemeket válogatja ki, a ToList listává alakítja
        static List<Tanulo> OtosokLinq(List<Tanulo> lista)
        {
            return lista.Where(t => t.Jegy == 5).ToList();
        }
    }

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
