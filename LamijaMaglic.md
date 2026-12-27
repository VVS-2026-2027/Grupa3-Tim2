# Izvještaj – Projektni zadatak II (Verifikacija i validacija softvera)

* **Ime i prezime studenta:** Lamija Maglić
* **Broj indeksa:** 19258
* **Tim / Grupa:** Grupa 3 – Tim 2
* **Analizirana metoda:** `ProductsController.VrijednostZaliha()`

---

## 0. Proširenje metode

Metoda `ProductsController.Index()` samo je učitavala proizvode (V=1). Proširena je administratorskim prikazom vrijednosti zaliha, a računanje je izdvojeno u [VrijednostZaliha](Controllers/ProductsController.cs) radi testiranja bez baze. Za svaku dostupnu stavku sabira se cijena puta količina prema granicama modela Product. Nedostajuće, rasprodane i neispravne stavke se preskaču, a konačni zbir zaokružuje se na dvije decimale.

## 1. McCabe metrika i kontrolni graf

**Početni Git commit hash (baseline):** `a126217`

### 1.1. Poređenje ručnog proračuna i IDE alata

| Metrika | Ručni proračun | Rezultat IDE alata (Code Metrics) | Napomena / Razlika |
| :--- | :---: | :---: | :--- |
| **Ciklomatska kompleksnost ($V(G)$)** | 9 | 9 | 23 grane − 16 čvorova + 2 = 9, odnosno 8 odluka + 1. |
| **Broj linija koda (LOC)** | - | 21 | - |
| **Indeks održavanja (MI)** | - | 59 | - |
| **Dubina nasljeđivanja / Coupling** | - | Coupling 8 | - |

### 1.2. Kontrolni graf i IDE Code Metrics
* **Rukom nacrtan kontrolni graf (CFG):**
  [Predložak grafa za ručno crtanje](dodatak_izvjestaju/LamijaMaglic/Graf.md) · Nedostaje fotografija.
* **Screenshot IDE Code Metrics alata:**
  [Izlaz Microsoft.CodeAnalysis.Metrics 5.0.0](dodatak_izvjestaju/LamijaMaglic/Metrike.txt) · Nedostaje snimak IDE-a.
* **Raspisane putanje u kontrolom grafu:** *(Iz nacrtanog kontrolnog grafa raspisati sve moguće putanje izvršenja koda na osnovu kojih će u nastavku biti kreirani testni slučajevi)*

P1 = 1→2→3→16. P2 = 1→2→4→5→15→16. Ostale putanje nastaju umetanjem blokova između 5 i 15 u P2. Blok B(k) prolazi kroz čvorove od 6 do k redom, zatim 14→5. P3–P9 redom koriste B(7) do B(13). Svaka od tih putanja uvodi barem jednu novu granu. Svaki niz blokova opisuje dodatne iteracije.
### 1.3. Diskusija kvaliteta koda
 **Kratka analiza (maksimalno 3 rečenice):** Iako metoda ima 21 liniju, osam odluka zahtijeva devet nezavisnih putanja. MI 59 ostavlja prostor za poboljšanje jer su validacija i računanje u istoj petlji. Odvajanje od baze omogućava ponovljive testove.

---

## 2. White-box testiranje

 **Git commit hash sa implementiranim testovima:** `41f3138`

### 2.1. Primijenjene tehnike i pokrivenost (Code Coverage)

| Tehnika testiranja | Primjenjiva? (Da/Ne) | Obrazloženje (ako nije primjenjiva) |Naziv unit test metoda u kodu |
| :--- | :---: | :--- | :---: |
| **Statement coverage** | Da | Sve izvršive linije, uključujući oba povrata. | NullLista, NullStavka, Rasprodano, NijeBroj, Ispravno |
| **Branch (Decision) coverage** | Da | Oba ishoda svih odluka. | TC-01–09 |
| **Condition coverage** | Da | Svaki pojedinačni uslov daje oba ishoda. | TC-04–09 |
| **MCDC coverage** | Da | TC-09 se poredi sa TC-04 i 05 za količinu te TC-06, 07 i 08 za cijenu. NaN daje netačno za oba poređenja granica. | TC-04–09 |
| **Loop coverage** | Da | 0, 1, 2, 4 i 1000 prolaza. Ulaz nema propisan maksimalan broj proizvoda. | Prazna, Ispravno, Granice, Mjesovito, VelikaLista |
| **Data flow coverage** | Da | TC-02 koristi prazan zbir, TC-09 dodaje iznos, TC-11 čuva prethodni iznos preko preskoka i koristi novi proizvod. | Prazna, Ispravno, Mjesovito |
| **Path coverage** | Samo bazne | TC-01 do 09 pokrivaju bazu. Broj ponavljanja petlje nije unaprijed ograničen. | TC-01–09 |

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


P(količina, cijena) označava proizvod. [Testovi](tests/Zalihe.Tests/ZaliheTests.cs) provjeravaju isti očekivani iznos za svih pet verzija.

### 2.3. Dokaz izvršavanja i pokrivenosti
 **Screenshot Test Runner-a i Code Coverage alata:**
  [Početni testovi](dodatak_izvjestaju/LamijaMaglic/pre.txt) i [završni testovi](dodatak_izvjestaju/LamijaMaglic/post.txt) prošli su 13/13. Coverlet za metodu bilježi 100% linija i grana. Nedostaje snimak Test Runnera i pokrivenosti.

---

## 3. Code Tuning (Optimizacija performansi)

 **Alat korišten za mjerenje:** [Stopwatch i GC.GetAllocatedBytesForCurrentThread](benchmark/Zalihe/Program.cs), .NET 8 Release, 100 proizvoda, 10 000 poziva za zagrijavanje i 100 000 mjerenih po verziji. [Prosjeci po pozivu](dodatak_izvjestaju/LamijaMaglic/Mjerenje.txt) iz zajedničkog pokretanja svih verzija.


### 3.1. Pregled primijenjenih tehnika i rezultata mjerenja

| Faza / Tehnika tuninga | Git Commit Hash | Opis izmjene (1 rečenica) | Vrijeme izvršavanja ($\mu s$ / $ms$) | Alocirana memorija (B / KB) | McCabe ($V(G)$) | Indeks održavanja (MI) |
| :--- | :---: | :--- | :---: | :---: | :---: | :---: |
| **0. Baseline** | `a126217` | Lista iznosa i Sum | 4,704 µs | 4208 B | 9 | 59 |
| **1. Iznošenje invarijante** | `9a5476d` | Count se čita jednom prije petlje. | 4,771 µs | 4208 B | 9 | 58 |
| **2. Rezervacija memorije** | `c69c4b6` | Lista dobiva kapacitet jednak broju proizvoda. | 4,029 µs | 1656 B | 9 | 58 |
| **3. Spajanje petlji** | `fc9aa63` | Iznosi se odmah sabiraju u decimalnoj varijabli. | 3,126 µs | 0 B | 9 | 58 |

### 3.2. Diskusija (Performanse vs. Kvalitet koda)
 **Git commit hash sa implementiranim promjenama:** `fc9aa63`
 **Kratka analiza (maksimalno 4 rečenice):** Prva izmjena je u ovoj seriji bila 1,4% sporija, što može biti varijacija mjerenja. Rezervacija kapaciteta je smanjila alokacije jer lista više ne proširuje niz. Uklanjanjem liste i dodatnog prolaza vrijeme je smanjeno za 33,5% u odnosu na početak. Odluke su ostale iste, a MI je nakon dodavanja lokalne varijable pao za jedan bod.

---

## 4. Refaktoring

 **Finalni Git commit hash (nakon refaktoringa):** `f09f17f`

### 4.1. Pregled refaktoring koraka po checklisti

| Redni br. | Naziv refaktoring tehnike | Stavka iz checkliste (Predavanje 8-1) | Kratki opis promjene u kodu |
| :---: | :--- | :--- | :--- |
| **1.** | Extract Method | Izdvojiti metodu (slajd 25) i premjestiti složeni izraz u imenovanu logičku funkciju (21–22) | Provjere cijene i količine izdvojene su u IspravnaStavka. |
| **2.** | Replace Magic Number | Zamijeniti magični broj imenovanom konstantom (18–19) | Konstante opisuju granice modela. |
| **3.** | Rename Variable i Simplify Conditional | Jasnije imenovati varijablu (18) i rastaviti logički izraz (21) | broj postaje brojProizvoda, a pozitivne provjere raspona isključuju i NaN. |

### 4.2. Poređenje metrika (Poslije tuninga vs. Poslije refaktoringa)

| Metrika (Code Metrics) | Poslije Code Tuninga (Faza 3) | Poslije Refaktoringa (Faza 4) | Promjena ($\Delta$) |
| :--- | :---: | :---: | :---: |
| **Ciklomatska kompleksnost ($V(G)$)** | 9 | 5 | −4 |
| **Broj linija koda (LOC)** | 22 | 16 | −6 |
| **Indeks održavanja (MI)** | 58 | 63 | +5 |

 **Screenshot finalnog stanja Code Metrics alata:**
  [Rezultat mjerenja](dodatak_izvjestaju/LamijaMaglic/Metrike.txt) · Nedostaje završni snimak IDE-a.

### 4.3. Zaključak o refaktoringu
 **Kratka analiza (maksimalno 3 rečenice):** Glavna metoda sada opisuje obračun, dok IspravnaStavka zasebno ima CC 2 i MI 73 prema Microsoftovom alatu. Pad kompleksnosti glavne metode djelimično dolazi od premještanja odluka u pomoćnu metodu. Refaktorisana verzija je u ovoj seriji trajala 3,677 µs uz 0 B alokacija po pozivu.
