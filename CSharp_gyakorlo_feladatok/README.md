# C# gyakorló feladatok kezdőknek

Ujjgyakorlat az eddigi tananyaghoz: Console alapok, típusok, elágazások, try–catch, for / while / do–while, Random, tömbök, `List<T>`, eljárások, függvények, Dictionary.

## Használat

1. Visual Studio → **Create a new project** → **Console App** (.NET), **Do not use top-level statements** legyen bejelölve.
2. Másold a feladat fájljának tartalmát a `Program.cs`-be (a `Feladatok` mappából), és írd meg a megoldást a `// TODO` helyére.
3. Futtasd, próbáld ki a példa bemenetekkel és hibás bemenetekkel is.
4. Ha elakadtál, a `Megoldasok` mappában ugyanezzel a névvel találod a kommentezett megoldást. Előbb próbáld meg magad!

Nehézség: ★ = alap, ★★ = könnyű, ★★★ = közepes, ★★★★ = összetett (több témát kever).

## A) Console, változók, típusok (órák: 11-09, 11-13)

| # | Feladat | Nehézség | Téma |
|---|---|---|---|
| 1 | `01_Koszones.cs` – Köszönés | ★☆☆☆ | Console.WriteLine, Console.ReadLine, string, $ sztring-interpoláció |
| 2 | `02_Osszeg.cs` – Két szám összege | ★☆☆☆ | Convert.ToInt32, int, műveletek |
| 3 | `03_Alapmuveletek.cs` – Négy alapművelet | ★☆☆☆ | int, double, osztás, maradék (%) |
| 4 | `04_Teglalap.cs` – Téglalap kerülete és területe | ★☆☆☆ | int, kifejezések |
| 5 | `05_Tipushatarok.cs` – Típushatárok | ★☆☆☆ | byte, sbyte, short, int, MinValue, MaxValue |
| 6 | `06_Atlag.cs` – Átlag három jegyből | ★☆☆☆ | double, osztás tizedes törttel, Math.Round |
| 7 | `07_Celsius.cs` – Celsius → Fahrenheit | ★☆☆☆ | int, double, képlet |

## B) Elágazások: if / else if / else, switch (11-13)

| # | Feladat | Nehézség | Téma |
|---|---|---|---|
| 8 | `08_ParosParatlan.cs` – Páros vagy páratlan? | ★★☆☆ | if – else, % (osztási maradék), == |
| 9 | `09_Elojel.cs` – Pozitív, negatív vagy nulla | ★★☆☆ | if – else if – else |
| 10 | `10_Nagyobb.cs` – A nagyobb szám | ★★☆☆ | if – else if – else, összehasonlítás |
| 11 | `11_Legnagyobb.cs` – Három szám közül a legnagyobb | ★★☆☆ | if, változó értékének cseréje |
| 12 | `12_PontszamJegy.cs` – Pontszám → jegy | ★★☆☆ | if – else if tartományokkal, || |
| 13 | `13_HonapNeve.cs` – A hónap neve | ★★☆☆ | switch, case, break, default |
| 14 | `14_Evszak.cs` – Évszak a hónap számából | ★★☆☆ | if – else if, && és || operátorok |
| 15 | `15_Szokoev.cs` – Szökőév | ★★☆☆ | összetett feltétel: &&, ||, % |
| 16 | `16_Jelszo.cs` – Jelszó ellenőrzés | ★★☆☆ | string összehasonlítás ==, if – else |

## C) Hibakezelés: try – catch (11-13)

| # | Feladat | Nehézség | Téma |
|---|---|---|---|
| 17 | `17_BiztonsagosBekeres.cs` – Biztonságos számbekérés | ★★★☆ | try – catch, FormatException, OverflowException, Exception.Message |
| 18 | `18_Kalkulator.cs` – Egyszerű kalkulátor | ★★★☆ | switch szöveggel, try – catch, osztás nullával |

## D) for ciklus (11-16)

| # | Feladat | Nehézség | Téma |
|---|---|---|---|
| 19 | `19_Egytol_Tizig.cs` – Számolás 1-től 10-ig | ★★☆☆ | for ciklus |
| 20 | `20_Visszaszamlalas.cs` – Visszaszámlálás | ★★☆☆ | for ciklus visszafelé (i--) |
| 21 | `21_ParosakFor.cs` – Páros számok for ciklussal | ★★☆☆ | for ciklus, léptetés kettesével |
| 22 | `22_Szorzotabla.cs` – Szorzótábla | ★★☆☆ | for ciklus, ciklusváltozó használata a kiírásban |
| 23 | `23_OsszegEgytolN.cs` – Összeg 1-től n-ig | ★★★☆ | for ciklus, összegző (akkumulátor) változó |
| 24 | `24_Faktorialis.cs` – Faktoriális | ★★★☆ | for ciklus, szorzó változó, long típus |

## E) while ciklus (11-16)

| # | Feladat | Nehézség | Téma |
|---|---|---|---|
| 25 | `25_OtosokWhile.cs` – Az 5-tel osztható számok 100-ig | ★★★☆ | while ciklus, léptetés a ciklusmagban |
| 26 | `26_Szamjegyosszeg.cs` – Számjegyek összege | ★★★☆ | while ciklus, % 10 és / 10 |

## F) do – while, Random, játékok (11-16)

| # | Feladat | Nehézség | Téma |
|---|---|---|---|
| 27 | `27_ErvenyesBekeres.cs` – Érvényes szám bekérése | ★★★☆ | do – while, || feltétel, számláló |
| 28 | `28_Szamkitalalo.cs` – Számkitaláló tippszámlálóval | ★★★★ | Random, do – while, if – else if, számláló |
| 29 | `29_KoPapirOllo.cs` – Kő–papír–olló döntetlen-kezeléssel | ★★★★ | Random, do – while, összetett feltétel (&&, ||), else if |
| 30 | `30_Menu.cs` – Menüs program | ★★★★ | do – while, switch, try – catch együtt |

## G) Tömbök és listák

| # | Feladat | Nehézség | Téma |
|---|---|---|---|
| 31 | `31_TombFordit.cs` – Beolvasás és fordított kiírás | ★★☆☆ | `int[]` tömb, for ciklus, indexelés |
| 32 | `32_OsszegAtlagTomb.cs` – Összeg és átlag | ★★☆☆ | Random, tömb feltöltése, összegző változó, átlag |
| 33 | `33_MinMax.cs` – Legkisebb és legnagyobb elem | ★★★☆ | kereséstétel tömbben, min/max kiválasztás, index tárolása |
| 34 | `34_ParosElemek.cs` – Páros elemek | ★★☆☆ | szűrés tömbben, számlálás, % (osztási maradék) |
| 35 | `35_LinearisKereses.cs` – Keresés a tömbben | ★★★☆ | lineáris keresés, break, -1 mint „nincs találat” jelzés |
| 36 | `36_CsereMegfordit.cs` – Elemek cseréje és a tömb megfordítása | ★★★☆ | két elem cseréje segédváltozóval, tömb megfordítása helyben |
| 37 | `37_ListaEpites.cs` – Lista építése és törlés | ★★★☆ | `List<int>`, Add, Count, RemoveAt, törlés visszafelé haladó ciklussal |
| 38 | `38_Rendezes.cs` – Rendezés buborékrendezéssel | ★★★★ | egymásba ágyazott for, elemcsere, tömb másolása, Array.Sort |
| 39 | `39_Szetvalogatas.cs` – Szétválogatás páros és páratlan listába | ★★★☆ | `List<int>`, foreach, több lista kezelése |
| 40 | `40_Duplikatumok.cs` – Többször szereplő elemek | ★★★★ | egymásba ágyazott ciklusok, számlálás, első előfordulás vizsgálata |

## H) Eljárások, függvények, összetett adatszerkezetek

| # | Feladat | Nehézség | Téma |
|---|---|---|---|
| 41 | `41_TombKiirEljaras.cs` – Eljárás: tömb kiírása és feltöltése | ★★☆☆ | static void eljárás, paraméter, a tömb referencia szerint adódik át |
| 42 | `42_OsszegAtlagFuggveny.cs` – Függvény: összeg és átlag | ★★★☆ | static függvény, return, függvény hívása függvényből |
| 43 | `43_TartalmazRendezett.cs` – Függvények bool visszatéréssel | ★★★☆ | bool függvény, korai return, ciklus függvényben |
| 44 | `44_FeltoltSzur.cs` – Függvények, amelyek tömböt adnak vissza | ★★★☆ | tömb visszaadása függvényből, szűrés új tömbbe |
| 45 | `45_RefOutParameter.cs` – ref és out paraméterek | ★★★★ | ref, out, érték szerinti és referencia szerinti átadás |
| 46 | `46_Matrix.cs` – Kétdimenziós tömb (mátrix) | ★★★★ | `int[,]`, GetLength, egymásba ágyazott for, eljárás és függvények mátrixszal |
| 47 | `47_TanuloLista.cs` – Osztály és objektumok listája | ★★★★ | saját osztály, `List<Tanulo>`, függvények listával |
| 48 | `48_KeresesSzures.cs` – Keresés és szűrés objektumlistában | ★★★★ | `List<Tanulo>`, string.Contains, foreach, LINQ Where |
| 49 | `49_SzoGyakorisag.cs` – Szógyakoriság Dictionary-vel | ★★★★ | `Dictionary<string, int>`, Split, ContainsKey, foreach KeyValuePair |
| 50 | `50_Termekkezelo.cs` – Termékkezelő menüs program | ★★★★ | `List<Termek>`, menü (do – while, switch, try – catch), eljárások és függvények együtt |

## I) Összetett feladatok: játékok és szimulációk

Ezek a feladatok az eddig tanultakat együtt használják: elágazások (if – else, switch), eljárások és függvények, tömbök és listák, véletlenszám-generálás. A feladat elején a **KÖTELEZŐ FÜGGVÉNYEK** listában látod, milyen függvényekre bontsd a programot.

| # | Feladat | Nehézség | Téma |
|---|---|---|---|
| 51 | `51_LottoSorsolas.cs` – Lottósorsolás (ötös és hatos lottó) | ★★★★ | switch a játéktípusra, ismétlés nélküli sorsolás, tippek ellenőrzése, találatok számlálása |
| 52 | `52_LottoStatisztika.cs` – Lottó szimuláció és statisztika | ★★★★ | sokszori sorsolás, gyakoriság-tömb, nyeremény switch-csel, long, max/min index |
| 53 | `53_Kockapoker.cs` – Kockapóker a gép ellen | ★★★★ | dobókockák tömbben, gyakoriság, kombinációk felismerése if – else if lánccal, Split |
| 54 | `54_Rulett.cs` – Rulett | ★★★★ | menü switch-csel, fogadástípusok, piros számok tömbje, előzmények `List<int>`-ben |
| 55 | `55_Akasztofa.cs` – Akasztófa | ★★★★ | véletlen szó, `char[]` állapot, `List<char>` tippek, rajz switch-csel |
| 56 | `56_Torpedo.cs` – Torpedó | ★★★★ | `int[,]` tábla, véletlen hajóelhelyezés ütközés nélkül, koordináta feldolgozása, out paraméter |
| 57 | `57_Huszonegy.cs` – Huszonegy magyar kártyával | ★★★★ | `List<string>` pakli, keverés, kártyaérték switch-csel, bank logikája, zsetonkezelés |
