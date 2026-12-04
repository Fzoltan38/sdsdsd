// ======================================================================
// 47. feladat – Osztály és objektumok listája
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
// TIPP:
//   - A Tanulo osztály a namespace-ben, a Program osztály alatt (vagy felett) legyen.
//   - Elem elérése: lista[i].Jegy; objektum létrehozása: new Tanulo("Anna", 5)
//   - Legjobbnál az első elemből indulj ki, és csak szigorúan nagyobb jegynél cserélj.
// Használat: új Console App projekt (.NET, "Do not use top-level statements"), ez a fájl a Program.cs.
// ======================================================================
namespace Feladat47
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // TODO: ide írd a megoldást
        }

        static double Osztalyatlag(List<Tanulo> lista)
        {
            throw new NotImplementedException(); // TODO
        }

        static Tanulo LegjobbTanulo(List<Tanulo> lista)
        {
            throw new NotImplementedException(); // TODO
        }
    }

    // TODO: ide írd a Tanulo osztályt (Nev, Jegy, konstruktor), különben a fenti kód nem fordul le
}
