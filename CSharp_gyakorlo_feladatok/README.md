# C# gyakorló feladatok kezdőknek

Ujjgyakorlat az eddigi tananyaghoz: Console alapok, típusok, elágazások, try–catch, for / while / do–while, Random.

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
