// ======================================================================
// 41. feladat – Eljárás: tömb kiírása és feltöltése – MEGOLDÁS
// Nehézség: ★★☆☆ | Téma: static void eljárás, paraméter, a tömb referencia szerint adódik át
// ----------------------------------------------------------------------
// FELADAT:
//   Írj egy static void TombKiir(int[] t) eljárást, amely egy sorban, vesszővel elválasztva kiírja a kapott tömböt.
//   Írj egy static void VeletlenTolt(int[] t, int min, int max) eljárást is, amely véletlen számokkal (min és max között, mindkettőt beleértve) tölti fel a kapott tömböt.
//   A Main-ben használd őket: írd ki az { 3, 8, 1, 9 } tömböt, majd tölts fel és írj ki egy 6 elemű tömböt.
//
// PÉLDA FUTÁS:
//   3, 8, 1, 9
//   (véletlen, a te futásod eltérhet)
//   45, 12, 90, 33, 71, 28
//
// A megoldás a gondolatmenetet követő kommentekkel készült. Más helyes megoldás is lehet!
// Használat: új Console App projekt (.NET, "Do not use top-level statements"), ez a fájl a Program.cs.
// ======================================================================
namespace Feladat41
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] a = { 3, 8, 1, 9 };
            TombKiir(a); // eljáráshívás: nincs visszatérési érték, csak elvégzi a feladatát

            int[] b = new int[6]; // üres (csupa 0) tömb
            VeletlenTolt(b, 10, 99); // az eljárás kitölti a b tömböt: nem kell visszaadnia semmit, mert ugyanazt a tömböt kapja
            TombKiir(b);
        }

        // eljárás: kiírja a tömböt "3, 8, 1, 9" formában
        static void TombKiir(int[] t)
        {
            for (int i = 0; i < t.Length; i++)
            {
                if (i > 0) // az első elem elé nem kell vessző
                {
                    Console.Write(", ");
                }
                Console.Write(t[i]);
            }
            Console.WriteLine(); // sortörés a végén
        }

        // eljárás: véletlen számokkal tölti fel a kapott tömböt (min és max között, mindkettő benne van)
        static void VeletlenTolt(int[] t, int min, int max)
        {
            Random rnd = new Random();
            for (int i = 0; i < t.Length; i++)
            {
                t[i] = rnd.Next(min, max + 1); // max + 1, mert a felső határ nem szerepel
            }
        }
    }
}
