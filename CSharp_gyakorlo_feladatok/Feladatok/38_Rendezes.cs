// ======================================================================
// 38. feladat – Rendezés buborékrendezéssel
// Nehézség: ★★★★ | Téma: egymásba ágyazott for, elemcsere, tömb másolása, Array.Sort
// ----------------------------------------------------------------------
// FELADAT:
//   Töltsd fel véletlen számokkal (1 és 99 között) egy 8 elemű tömböt.
//   Rendezd növekvő sorrendbe saját kézzel megírt buborékrendezéssel.
//   Ellenőrzésként készíts másolatot a rendezés előtt, rendezd az Array.Sort-tal, és hasonlítsd össze a két tömböt.
//
// PÉLDA FUTÁS:
//   Rendezés előtt: 5, 2, 9, 1, 7, 3, 8, 4
//   Rendezés után: 1, 2, 3, 4, 5, 7, 8, 9
//   Ellenőrzés az Array.Sort-tal: egyezik
//
// TIPP:
//   - Buborékrendezés: a szomszédos elemeket hasonlítod, és ha rossz sorrendben vannak, megcseréled őket.
//   - A belső ciklus minden körben egy elemmel rövidebb: j < tomb.Length - 1 - i.
//   - Másolat: int[] masolat = (int[])tomb.Clone();  (a simán odaadott tömb ugyanaz a tömb marad!)
// Használat: új Console App projekt (.NET, "Do not use top-level statements"), ez a fájl a Program.cs.
// ======================================================================
namespace Feladat38
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // TODO: ide írd a megoldást
        }
    }
}
