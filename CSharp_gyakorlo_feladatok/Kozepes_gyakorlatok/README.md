# Középszintű gyakorlatok

10 feladat az alapszintű sorozat után: vezérlési szerkezetek, tömb vagy lista, eljárások, függvények és paraméterátadás.

Minden feladatleírásban szerepel, hogy az egyes eljárások és függvények mit kapnak és mit adnak vissza.

## Paraméterezés röviden

```csharp
static void Koszon(string nev)      // eljárás: csinál valamit, nem ad vissza értéket
static int Osszead(int a, int b)    // függvény: return-nel visszaad egy értéket

Koszon("Peti");                     // hívás: a zárójelben az átadott érték
int eredmeny = Osszead(3, 4);       // a visszaadott értéket eltároljuk
```

- A paraméterek sorrendje és típusa a híváskor ugyanaz legyen, mint a fejlécben.
- Egy `int` paraméter **másolat**: ha a függvényben módosítod, a Main változója nem változik.
- **Tömb és lista** esetén az eljárás az eredetit éri el: a benne végzett módosítás a Main-ben is látszik.

## Használat

1. Visual Studio → **Console App** (.NET), a **Do not use top-level statements** legyen bejelölve.
2. A `Feladatok` mappából másold a fájlt a `Program.cs`-be, és dolgozz a `// TODO` helyeken.
3. Utána hasonlítsd össze a `Megoldasok` mappa azonos nevű fájljával.

| # | Feladat | Nehézség | Téma |
|---|---|---|---|
| 1 | `01_Dolgozatjegyek.cs` – Dolgozatjegyek | ★★☆ | tömb, ellenőrzött bekérés, függvény, eljárás |
| 2 | `02_HomersekletNaplo.cs` – Hőmérséklet-napló | ★★☆ | tömbök, átlag, maximum indexe |
| 3 | `03_SzamStatisztika.cs` – Számstatisztika | ★★☆ | List<int>, while, függvények listával |
| 4 | `04_Primszamok.cs` – Prímszámok | ★★★ | bool függvény, egymásba hívás, lista |
| 5 | `05_NevKereso.cs` – Névkereső | ★★☆ | tömb, lineáris keresés, while |
| 6 | `06_Szovegvizsgalo.cs` – Szövegvizsgáló | ★★★ | string bejárása, bool és int függvény, lista |
| 7 | `07_KockaStatisztika.cs` – Kockadobás-statisztika | ★★★ | Random, gyakoriság-tömb, oszlopdiagram |
| 8 | `08_Raktar.cs` – Raktárkészlet | ★★★ | tömb paraméterek, bool visszatérés |
| 9 | `09_Kosar.cs` – Vásárlói kosár | ★★☆ | List<int> paraméterként, több paraméter |
| 10 | `10_Bonuszpontok.cs` – Bónuszpontok | ★★★ | érték és tömb átadása paraméterben |
