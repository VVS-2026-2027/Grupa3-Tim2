# Izvještaj – Projektni zadatak II (Verifikacija i validacija softvera)

* **Ime i prezime studenta:** Lamija Maglić
* **Broj indeksa:** 19258
* **Tim / Grupa:** Grupa 3 – Tim 2
* **Analizirana metoda:** `ProductsController.VrijednostZaliha()`

---

## 0. Proširenje metode

Metoda `ProductsController.Index()` samo je učitavala proizvode (V=1). Proširena je administratorskim prikazom vrijednosti zaliha, a računanje je izdvojeno u [VrijednostZaliha](Controllers/ProductsController.cs) radi testiranja bez baze. Za svaki proizvod s količinom od 1 do 1000 i konačnom cijenom od 0,01 do 10 000 USD metoda množi cijenu s količinom i sabira iznose. Preskače prazne i neispravne stavke te zaokružuje samo konačni zbir na dvije decimale.

## 1. McCabe metrika i kontrolni graf

**Početni Git commit hash (baseline):** `a126217`

### 1.1. Poređenje ručnog proračuna i rezultata Code Metrics

| Metrika | Ručni proračun | Microsoft Code Metrics | Napomena / Razlika |
| :--- | :---: | :---: | :--- |
| **Ciklomatska kompleksnost ($V(G)$)** | 9 | 9 | V(G) = E − N + 2 = 23 − 16 + 2 = 9. Odluke su u čvorovima 2, 5 i 7–12. |
| **Broj linija koda (LOC)** | - | 21 | - |
| **Indeks održavanja (MI)** | - | 59 | - |
| **Dubina nasljeđivanja / Coupling** | - | Coupling 8 | - |

### 1.2. Kontrolni graf i Code Metrics
* **Rukom nacrtan kontrolni graf (CFG):**

![Rukom nacrtan kontrolni graf](dodatak_izvjestaju/LamijaMaglic/KontrolniGraf.jpg)

U čvoru 11 kod provjerava `Price < 0.01`. Cijena od 0,01 USD je dozvoljena, što potvrđuje test `Granice`.

**Microsoft Code Metrics u terminalu Ridera**

[Metrike](dodatak_izvjestaju/LamijaMaglic/Metrike.txt) su izračunate pomoću biblioteke `Microsoft.CodeAnalysis.Metrics 5.0.0`. Prvi red prikazuje početnu metodu, sljedeća tri optimizovane verzije, a posljednja dva refaktorisanu metodu i pomoćnu funkciju.

![Microsoft Code Metrics za sve verzije obračuna](dodatak_izvjestaju/LamijaMaglic/MetrikeTerminal.png)

**Nezavisne putanje u kontrolnom grafu**

| Putanja | Test | Redoslijed čvorova | Ishod |
| --- | --- | --- | --- |
| P1 | TC-01 | 1 → 2 → 3 → 16 | Lista je null, metoda vraća nulu. |
| P2 | TC-02 | 1 → 2 → 4 → 5 → 15 → 16 | Prazna lista, petlja se preskače. |
| P3 | TC-03 | 1 → 2 → 4 → 5 → 6 → 7 → 14 → 5 → 15 → 16 | Stavka je null. |
| P4 | TC-04 | 1 → 2 → 4 → 5 → 6 → 7 → 8 → 14 → 5 → 15 → 16 | Količina je nula. |
| P5 | TC-05 | 1 → 2 → 4 → 5 → 6 → 7 → 8 → 9 → 14 → 5 → 15 → 16 | Količina prelazi 1000. |
| P6 | TC-06 | 1 → 2 → 4 → 5 → 6 → 7 → 8 → 9 → 10 → 14 → 5 → 15 → 16 | Cijena je NaN. |
| P7 | TC-07 | 1 → 2 → 4 → 5 → 6 → 7 → 8 → 9 → 10 → 11 → 14 → 5 → 15 → 16 | Cijena je ispod 0,01 USD. |
| P8 | TC-08 | 1 → 2 → 4 → 5 → 6 → 7 → 8 → 9 → 10 → 11 → 12 → 14 → 5 → 15 → 16 | Cijena prelazi 10 000 USD. |
| P9 | TC-09 | 1 → 2 → 4 → 5 → 6 → 7 → 8 → 9 → 10 → 11 → 12 → 13 → 14 → 5 → 15 → 16 | Ispravna stavka ulazi u zbir. |

**Putanje s više iteracija.** Za svaku listu koja nije null početak je 1 → 2 → 4 → 5, a završetak 15 → 16. Između njih se za svaku stavku izvrši jedan blok B(k), gdje se redom prolazi od čvora 6 do čvora k, pa kroz 14 → 5. Vrijednosti k od 7 do 12 označavaju razlog preskakanja, a 13 dodavanje iznosa. Tako se može opisati bilo koji broj iteracija. Testovi pokrivaju svih devet nezavisnih putanja i odabrane kombinacije blokova iz tabele 2.2.

### 1.3. Diskusija kvaliteta koda

Iako metoda ima 21 liniju, osam odluka zahtijeva devet nezavisnih putanja. MI 59 ostavlja prostor za poboljšanje jer su validacija i računanje u istoj petlji. Odvajanje od baze omogućava ponovljive testove.

---

## 2. White-box testiranje

**Git commit hash sa implementiranim testovima:** `41f3138`

### 2.1. Primijenjene tehnike i pokrivenost (Code Coverage)

| Tehnika testiranja | Primjenjiva? (Da/Ne) | Obrazloženje | Testovi iz tabele 2.2 |
| :--- | :---: | :--- | :---: |
| **Statement coverage** | Da | Sve izvršive linije, uključujući oba povrata. | NullLista, NullStavka, Rasprodano, NijeBroj, Ispravno |
| **Branch (Decision) coverage** | Da | Oba ishoda svih odluka. | TC-01 do TC-09 |
| **Condition coverage** | Da | Svaki uslov daje oba ishoda, uključujući provjere liste i stavke na `null`. | TC-01 do TC-09 |
| **MC/DC coverage** | Da | TC-09 se poredi sa TC-04 i TC-05 za količinu te TC-06, TC-07 i TC-08 za cijenu. NaN daje netačno za oba poređenja granica. | TC-04 do TC-09 |
| **Loop coverage** | Da | 0, 1, 2, 4 i 1000 prolaza. Ulaz nema propisan maksimalan broj proizvoda. | Prazna, Ispravno, Granice, Mjesovito, VelikaLista |
| **Data flow coverage** | Da | TC-02 sabira praznu listu iznosa. TC-09 dodaje jedan iznos, a TC-11 provjerava da se prvi iznos sačuva dok se dvije stavke preskaču. | Prazna, Ispravno, Mjesovito |
| **Path coverage** | Djelimično | TC-01 do TC-09 pokrivaju svih devet nezavisnih putanja. Broj ponavljanja petlje nije unaprijed ograničen. | TC-01 do TC-09 |

### 2.2. Dizajnirani testni slučajevi (Pregled)

| ID testa | Naziv unit test metode u kodu | Ulazni parametri | Očekivani izlaz / ponašanje | Koju granu / putanju pokriva (čvorovi sa CFG-a) |
| :--- | :--- | :--- | :--- | :--- |
| TC-01 | `NullLista` | `null` | 0 | P1 |
| TC-02 | `Prazna` | `[]` | 0 | P2 |
| TC-03 | `NullStavka` | `[null]` | 0 | P3 |
| TC-04 | `Rasprodano` | `[P(0, 2)]` | 0 | P4 |
| TC-05 | `PrevelikaKolicina` | `[P(1001, 2)]` | 0 | P5 |
| TC-06 | `NijeBroj` | `[P(1, double.NaN)]` | 0 | P6 |
| TC-07 | `IspodMinimuma` | `[P(1, 0.009)]` | 0 | P7 |
| TC-08 | `IznadMaksimuma` | `[P(1, 10000.01)]` | 0 | P8 |
| TC-09 | `Ispravno` | `[P(1, 2)]` | 2 | P9 |
| TC-10 | `Granice` | `[P(1, 0.01), P(1000, 10000)]` | 10000000.01 | B(13) × 2 |
| TC-11 | `Mjesovito` | `[P(2, 1.0025), null, P(-1, 8), P(1, 1.005)]` | 3.01 | B(13), B(7), B(8), B(13) |
| TC-12 | `PolaCenta` | `[P(1, 1.005)]` | 1.01 | P9 |
| TC-13 | `VelikaLista` | `Enumerable.Repeat(P(3, 2), 1000).ToArray()` | 6000 | B(13) × 1000 |

`P(količina, cijena)` označava proizvod. [Testovi](tests/Zalihe.Tests/ZaliheTests.cs) provjeravaju isti očekivani iznos za svih pet verzija.

### 2.3. Dokaz izvršavanja i pokrivenosti

[Početni testovi](dodatak_izvjestaju/LamijaMaglic/pre.txt) i [završni testovi](dodatak_izvjestaju/LamijaMaglic/post.txt) prošli su 13/13. Coverlet za metodu bilježi 100% linija i grana.

![Izvorni VSTest HTML izvještaj](dodatak_izvjestaju/LamijaMaglic/vstest.png)

Riderov dotCover prikazuje 100% pokrivenosti iskaza za svih pet verzija metode i pomoćnu metodu `IspravnaStavka`. Početna metoda ima 19 pokrivenih iskaza od 19, a refaktorisana 15 od 15. Vrijednost od 54% odnosi se na cijeli `ProductsController`.

![Pokrivenost iskaza u Rideru](dodatak_izvjestaju/LamijaMaglic/dotCover.png)

Pokrivenost linija i grana prema Coverletovom izvještaju Cobertura XML prikazana je zasebno.

![Pokrivenost linija i grana po metodi](dodatak_izvjestaju/LamijaMaglic/pokrivenost.png)

---

## 3. Code Tuning (Optimizacija performansi)

**Alat korišten za mjerenje:** [Stopwatch i GC.GetAllocatedBytesForCurrentThread](benchmark/Zalihe/Program.cs), .NET 8 Release, 100 proizvoda, 10 000 poziva za zagrijavanje i 100 000 mjerenih po verziji. Tabela prikazuje prosjeke po pozivu iz drugog pokretanja. U [prvom mjerenju](dodatak_izvjestaju/LamijaMaglic/Mjerenje.txt) i u ponovljenom mjerenju najbrža je bila treća verzija.

![Ponovljeno mjerenje u Terminalu](dodatak_izvjestaju/LamijaMaglic/BenchmarkTerminal.png)

### 3.1. Pregled primijenjenih tehnika i rezultata mjerenja

| Faza / Tehnika tuninga | Git Commit Hash | Opis izmjene | Vrijeme izvršavanja ($\mu s$ / $ms$) | Alocirana memorija (B / KB) | McCabe ($V(G)$) | Indeks održavanja (MI) |
| :--- | :---: | :--- | :---: | :---: | :---: | :---: |
| **0. Baseline** | `a126217` | Iznosi se čuvaju u listi i sabiraju pozivom `Sum()`. | 3,666 µs | 4208 B | 9 | 59 |
| **1. Iznošenje invarijante** | `9a5476d` | `Count` se čita jednom prije petlje. | 3,966 µs | 4208 B | 9 | 58 |
| **2. Rezervacija memorije** | `c69c4b6` | Lista dobiva kapacitet jednak broju proizvoda. | 3,799 µs | 1656 B | 9 | 58 |
| **3. Spajanje petlji** | `fc9aa63` | Iznosi se odmah sabiraju u decimalnoj varijabli. | 2,700 µs | 0 B | 9 | 58 |

### 3.2. Diskusija (Performanse vs. Kvalitet koda)
**Git commit hash sa implementiranim promjenama:** `fc9aa63`

Prva izmjena je u ovoj seriji bila 8,2% sporija, što može biti varijacija mjerenja. Rezervacija kapaciteta smanjila je alokacije sa 4208 na 1656 B, ali je vrijeme i dalje bilo iznad početnog. Uklanjanjem liste i dodatnog prolaza vrijeme je smanjeno za 26,4% u odnosu na početak. Odluke su ostale iste, a MI je nakon dodavanja lokalne varijable pao za jedan bod.

---

## 4. Refaktoring

**Finalni Git commit hash (nakon refaktoringa):** `f09f17f`

### 4.1. Pregled refaktoring koraka po checklisti

| Redni br. | Naziv refaktoring tehnike | Stavka iz checkliste (Predavanje 8-1) | Kratki opis promjene u kodu |
| :---: | :--- | :--- | :--- |
| **1.** | Extract Method | Izdvojiti metodu (slajd 25) i premjestiti složeni izraz u imenovanu logičku funkciju (21–22) | Provjere cijene i količine izdvojene su u IspravnaStavka. |
| **2.** | Replace Magic Number | Zamijeniti magični broj imenovanom konstantom (18–19) | Konstante opisuju granice modela. |
| **3.** | Rename Variable i Simplify Conditional | Jasnije imenovati varijablu (18) i rastaviti logički izraz (21) | `broj` postaje `brojProizvoda`, a pozitivne provjere raspona isključuju i NaN. |

### 4.2. Poređenje metrika (Poslije tuninga vs. Poslije refaktoringa)

| Metrika (Code Metrics) | Poslije Code Tuninga (Faza 3) | Poslije Refaktoringa (Faza 4) | Promjena ($\Delta$) |
| :--- | :---: | :---: | :---: |
| **Ciklomatska kompleksnost ($V(G)$)** | 9 | 5 | −4 |
| **Broj linija koda (LOC)** | 22 | 16 | −6 |
| **Indeks održavanja (MI)** | 58 | 63 | +5 |

**Metrike nakon refaktoringa**

Nakon refaktoringa glavna metoda zavisi od pet tipova, a pomoćna od jednog. [Rezultati svih verzija](dodatak_izvjestaju/LamijaMaglic/Metrike.txt) izmjereni su istim alatom.

![Metrike nakon refaktoringa u posljednja dva reda](dodatak_izvjestaju/LamijaMaglic/MetrikeTerminal.png)

### 4.3. Zaključak o refaktoringu

Izdvajanjem validacije u `IspravnaStavka` (CC 2, MI 73) glavna metoda postala je kraća za šest linija. Dio odluka sada je u pomoćnoj metodi, pa se pad kompleksnosti sa 9 na 5 odnosi samo na glavnu metodu. Refaktorisana verzija je u ovoj seriji trajala 3,447 µs uz 0 B alokacija po pozivu.
