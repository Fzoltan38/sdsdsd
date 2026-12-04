// ======================================================================
// 47. feladat – Osztály és objektumok listája – MEGOLDÁS
// Nehézség: ★★★★ | Téma: saját osztály, List<Tanulo>, függvények listával
// ----------------------------------------------------------------------
// FELADAT:
//   Hozz létre egy Tanulo osztályt Nev (string) és Jegy (int) tulajdonsággal és egy konstruktorral.
//   A Main-ben tölts fel egy List<Tanulo> listát: Anna 5, Bence 3, Csilla 4, Dávid 5, Emese 2.
//   Írj egy static double Osztalyatlag(List<Tanulo> lista) függvényt és egy static Tanulo LegjobbTanulo(List<Tanulo> lista) függvényt (feltételezheted, hogy a lista nem üres; holtversenynél az első legyen).
//   Írd ki az osztályátlagot és a legjobb tanulót.
//
// PÉLDA FUTÁS:
//   Osztályátlag: 3,8
//   Legjobb tanuló: Anna (5)
//
// A megoldás a gondolatmenetet követő kommentekkel készült. Más helyes megoldás is lehet!
// Használat: új Console App projekt (.NET, "Do not use top-level statements"), ez a fájl a Program.cs.
// ======================================================================
namespace Feladat47
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Tanulo> lista = new List<Tanulo>();
            lista.Add(new Tanulo("Anna", 5)); // new Tanulo(...): új objektum a konstruktorral
            lista.Add(new Tanulo("Bence", 3));
            lista.Add(new Tanulo("Csilla", 4));
            lista.Add(new Tanulo("Dávid", 5));
            lista.Add(new Tanulo("Emese", 2));

            Console.WriteLine($"Osztályátlag: {Math.Round(Osztalyatlag(lista), 2)}");

            Tanulo legjobb = LegjobbTanulo(lista); // a függvény egy Tanulo objektumot ad vissza
            Console.WriteLine($"Legjobb tanuló: {legjobb.Nev} ({legjobb.Jegy})");
        }

        // a lista jegyeinek átlaga
        static double Osztalyatlag(List<Tanulo> lista)
        {
            int osszeg = 0;
            foreach (Tanulo t in lista) // objektumok közül mindig az éppen soron következő
            {
                osszeg += t.Jegy;
            }
            return (double)osszeg / lista.Count; // listánál Count, nem Length
        }

        // a legjobb jegyű tanuló (holtversenynél az első); a lista nem lehet üres
        static Tanulo LegjobbTanulo(List<Tanulo> lista)
        {
            Tanulo legjobb = lista[0]; // kiindulás: az első tanuló
            for (int i = 1; i < lista.Count; i++)
            {
                if (lista[i].Jegy > legjobb.Jegy) // csak szigorúan nagyobbnál cserélünk, így holtversenynél az első marad
                {
                    legjobb = lista[i];
                }
            }
            return legjobb;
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
