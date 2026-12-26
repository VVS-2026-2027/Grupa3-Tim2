# Izvještaj – Projektni zadatak II (Verifikacija i validacija softvera)

* **Ime i prezime studenta:** Nejla Hopić
* **Broj indeksa:** 19406
* **Tim / Grupa:** Grupa 3 - Tim 2
* **Analizirana metoda:** KalkulatorCijene.IzracunajUkupnuCijenu() 

---

## 0. Proširenje metode

Odabrana je metoda CartsController.SubmitOrder. Njena kompleksnost je veća od 7 i sadrži if iskaze i računanje popusta, ali nema petlju i direktno koristi bazu podataka, što otežava testiranje i mjerenje performansi. Zato je računanje izdvojeno u metodu KalkulatorCijene.IzracunajUkupnuCijenu i prošireno petljom kroz stavke, popustom od 5% za 10 ili više komada, dostavom od 5 USD za korpu ispod 50 USD i tekstualnim pregledom stavki. SubmitOrder poziva novu metodu, a projekat se kompajlira.

## 1. McCabe metrika i kontrolni graf 

**Početni Git commit hash (baseline):** `ecdb691`

### 1.1. Poređenje ručnog proračuna i IDE alata
| Metrika | Ručni proračun | Rezultat IDE alata (Code Metrics) | Napomena / Razlika |
| :--- | :---: | :---: | :--- |
| **Ciklomatska kompleksnost ($V(G)$)** | 10 | 10 | Identično |
| **Broj linija koda (LOC)** | - | 45 | - |
| **Indeks održavanja (MI)** | - |52 | - |
| **Dubina nasljeđivanja / Coupling** | - | 1/6 | - |

### 1.2. Kontrolni graf i IDE Code Metrics
* **Rukom nacrtan kontrolni graf (CFG):** 

![Kontrolni graf](dodatak_izvjestaju/NejlaHopic/KontrolniGraf.jpg)

*Napomena: uslov u čvoru 6 je `kolicina >= 10`.*

* **Screenshot IDE Code Metrics alata:**

![Code Metrics početne metode](dodatak_izvjestaju/NejlaHopic/CodeMetricsResults.png)


* **Raspisane putanje u kontrolom grafu:** 

Zbog petlje je broj mogućih putanja neograničen, pa je izdvojeno 10 nezavisnih putanja, koliko iznosi V(G). One pokrivaju sve čvorove i sve grane grafa.

| Putanja | Čvorovi | Slučaj |
| :---: | :--- | :--- |
| P1 | 1-2-9-12-19 | prazna korpa |
| P2 | 1-2-3-5-6-8-2-9-12-19 | stavka s cijenom 0 |
| P3 | 1-2-3-5-6-8-2-9-10-12-19 | korpa od 50 USD ili više, bez koda |
| P4 | 1-2-3-5-6-7-8-2-9-10-12-19 | količinski popust |
| P5 | 1-2-3-5-6-8-2-9-10-11-12-19 | korpa ispod 50 USD, dodaje se dostava |
| P6 | 1-2-3-5-6-8-2-9-10-12-13-19 | promo kod već iskorišten |
| P7 | 1-2-3-5-6-8-2-9-10-12-13-14-15-17-19 | popust u procentima |
| P8 | 1-2-3-5-6-8-2-9-10-12-13-14-16-17-19 | popust u iznosu |
| P9 | 1-2-3-5-6-8-2-9-10-12-13-14-16-17-18-19 | popust veći od cijene |
| P10 | 1-2-3-4-5-6-8-2-9-10-11-12-19 | količina nije zadana |


### 1.3. Diskusija kvaliteta koda

 **Kratka analiza:** Ciklomatska kompleksnost je 10 i u ručnom proračunu i u alatu, što je granica od koje se preporučuje pojačana kontrola i podjela metode. Indeks održavanja je 52, što je na skali Visual Studija (0–100) u zelenom području, pa je metoda održiva, ali bi se mogla poboljšati jer istovremeno računa cijenu, dostavu i popust i pravi pregled stavki. Testabilnost je dobra jer metoda ne koristi bazu podataka, ali je potrebno najmanje 10 testova da bi se pokrile sve nezavisne putanje.

---

## 2. White-box testiranje

 **Git commit hash sa implementiranim testovima:** `934774a`

### 2.1. Primijenjene tehnike i pokrivenost (Code Coverage)

| Tehnika testiranja | Primjenjiva? (Da/Ne) | Obrazloženje (ako nije primjenjiva) | Naziv unit test metoda u kodu |
| :--- | :---: | :--- | :--- |
| **Statement coverage** | Da | / | `Statement_PopustVeciOdCijene_VracaSamoDostavu`<br>`Statement_PopustUProcentima_UmanjujeCijenu` |
| **Branch (Decision) coverage** | Da | / | `Statement_PopustVeciOdCijene_VracaSamoDostavu`<br>`Statement_PopustUProcentima_UmanjujeCijenu`<br>`Branch_PraznaKorpaBezKoda_VracaNulu`<br>`Branch_IskoristenKod_NeUmanjujeCijenu` |
| **Condition coverage** | Da | / | `MCDC_UslovZaDostavu_SvakiUslovMijenjaIshod`<br>`MCDC_KodPostojiINijeIskoristen_PopustSePrimjenjuje`<br>`MCDC_KodNePostoji_PopustSeNePrimjenjuje`<br>`MCDC_KodPostojiAliJeIskoristen_PopustSeNePrimjenjuje` |
| **MCDC coverage** | Da | / | `MCDC_UslovZaDostavu_SvakiUslovMijenjaIshod`<br>`MCDC_KodPostojiINijeIskoristen_PopustSePrimjenjuje`<br>`MCDC_KodNePostoji_PopustSeNePrimjenjuje`<br>`MCDC_KodPostojiAliJeIskoristen_PopustSeNePrimjenjuje` |
| **Loop coverage** | Da | / | `Loop_RazlicitBrojStavki_SabiraSveStavke` |
| **Data flow coverage** | Da | / | `DataFlow_KolicinaNijeZadana_KoristiSeJedan`<br>`DataFlow_CijenaUmanjenaKolicinskimPopustom_DodajeSeNaUkupno`<br>`DataFlow_UkupnoIzPetlje_KoristiSeZaPopust`<br>`DataFlow_DostavaUzPopust_DodajeSeNaKraju` |
| **Path coverage** | Da | Zbog petlje je broj putanja neograničen, pa je pokriveno 10 nezavisnih putanja | `Path_P1_PraznaKorpa`<br>`Path_P2_StavkaSCijenomNula`<br>`Path_P3_KorpaBezDostaveIKoda`<br>`Path_P4_KolicinskiPopust`<br>`Path_P5_DodajeSeDostava`<br>`Path_P6_KodVecIskoristen`<br>`Path_P7_PopustUProcentima`<br>`Path_P8_PopustUIznosu`<br>`Path_P9_PopustVeciOdCijene`<br>`Path_P10_KolicinaNijeZadana` |


### 2.2. Dizajnirani testni slučajevi (Pregled)

| ID testa | Naziv unit test metode u kodu | Ulazni parametri | Očekivani izlaz / ponašanje | Koju granu / putanju pokriva (čvorovi sa CFG-a) |
| :--- | :--- | :--- | :--- | :--- |
| **TC-01** | `Statement_PopustVeciOdCijene_VracaSamoDostavu` | 1 USD bez količine i 2 USD × 10, kod 100 USD | 5 | 1-2-3-4-5-6-8-2-3-5-6-7-8-2-9-10-11-12-13-14-16-17-18-19 |
| **TC-02** | `Statement_PopustUProcentima_UmanjujeCijenu` | 60 USD × 1, kod 10% | 54 | 1-2-3-5-6-8-2-9-10-12-13-14-15-17-19 |
| **TC-03** | `Branch_PraznaKorpaBezKoda_VracaNulu` | prazna korpa, bez koda | 0 | 1-2-9-12-19 (grane 9-12 i 12-19) |
| **TC-04** | `Branch_IskoristenKod_NeUmanjujeCijenu` | 60 USD × 1, iskorišten kod 10% | 60 | 1-2-3-5-6-8-2-9-10-12-13-19 (grana 13-19) |
| **TC-05** | `MCDC_UslovZaDostavu_SvakiUslovMijenjaIshod` | a) 25 USD × 1<br>b) 0 USD × 1<br>c) 50 USD × 1 | a) 30<br>b) 0<br>c) 50 | a) 9-10-11<br>b) 9-12<br>c) 9-10-12 |
| **TC-06** | `MCDC_KodPostojiINijeIskoristen_PopustSePrimjenjuje` | 80 USD × 1, kod 25% | 60 | 12-13-14 |
| **TC-07** | `MCDC_KodNePostoji_PopustSeNePrimjenjuje` | 80 USD × 1, bez koda | 80 | 12-19 |
| **TC-08** | `MCDC_KodPostojiAliJeIskoristen_PopustSeNePrimjenjuje` | 80 USD × 1, iskorišten kod 25% | 80 | 12-13-19 |
| **TC-09** | `Loop_RazlicitBrojStavki_SabiraSveStavke` | 0, 1, 2, 5 i 100 stavki od 60 USD | 0, 60, 120, 300 i 6000 | petlja 2-3-5-6-8-2: 0, 1, 2, 5 i 100 prolaza |
| **TC-10** | `DataFlow_KolicinaNijeZadana_KoristiSeJedan` | 60 USD bez količine | pregled sadrži `Ruza x 1 = 60` | `kolicina`: dodjela u 4, upotreba u 5 i 8 |
| **TC-11** | `DataFlow_CijenaUmanjenaKolicinskimPopustom_DodajeSeNaUkupno` | 20 USD × 10 | 190 | `cijena`: dodjela u 5 i 7, upotreba u 8 |
| **TC-12** | `DataFlow_UkupnoIzPetlje_KoristiSeZaPopust` | 30 USD × 1 i 40 USD × 1, kod 10% | 63 | `ukupno`: dodjela u 8, upotreba u 15 i 19 |
| **TC-13** | `DataFlow_DostavaUzPopust_DodajeSeNaKraju` | 40 USD × 1, kod 10% | 41 | `dostava`: dodjela u 11, upotreba u 19 |
| **TC-14** | `Path_P1_PraznaKorpa` | prazna korpa, bez koda | 0 | P1: 1-2-9-12-19 |
| **TC-15** | `Path_P2_StavkaSCijenomNula` | 0 USD × 1 | 0 | P2: 1-2-3-5-6-8-2-9-12-19 |
| **TC-16** | `Path_P3_KorpaBezDostaveIKoda` | 60 USD × 1 | 60 | P3: 1-2-3-5-6-8-2-9-10-12-19 |
| **TC-17** | `Path_P4_KolicinskiPopust` | 10 USD × 10 | 95 | P4: 1-2-3-5-6-7-8-2-9-10-12-19 |
| **TC-18** | `Path_P5_DodajeSeDostava` | 20 USD × 1 | 25 | P5: 1-2-3-5-6-8-2-9-10-11-12-19 |
| **TC-19** | `Path_P6_KodVecIskoristen` | 60 USD × 1, iskorišten kod 10% | 60 | P6: 1-2-3-5-6-8-2-9-10-12-13-19 |
| **TC-20** | `Path_P7_PopustUProcentima` | 60 USD × 1, kod 10% | 54 | P7: 1-2-3-5-6-8-2-9-10-12-13-14-15-17-19 |
| **TC-21** | `Path_P8_PopustUIznosu` | 60 USD × 1, kod 10 USD | 50 | P8: 1-2-3-5-6-8-2-9-10-12-13-14-16-17-19 |
| **TC-22** | `Path_P9_PopustVeciOdCijene` | 60 USD × 1, kod 100 USD | 0 | P9: 1-2-3-5-6-8-2-9-10-12-13-14-16-17-18-19 |
| **TC-23** | `Path_P10_KolicinaNijeZadana` | 20 USD bez količine | 25 | P10: 1-2-3-4-5-6-8-2-9-10-11-12-19 |



### 2.3. Dokaz izvršavanja i pokrivenosti
 **Screenshot Test Runner-a i Code Coverage alata:**
 
 ![Rezultati TestRunner-a](dodatak_izvjestaju/NejlaHopic/TestRunnerResults.png)

![Rezultati Fine Code Coverage alata](dodatak_izvjestaju/NejlaHopic/FineCodeCoverage.png)

---

## 3. Code Tuning (Optimizacija performansi)

 **Alat korišten za mjerenje:** BenchmarkDotNet v0.14.0 (19–95 iteracija po metodi, 1000 stavki)

Benchmark:
![Rezultati  alata BenchmarkDotnet](dodatak_izvjestaju/NejlaHopic/Benchmark.png)

CodeMetrics:
 ![Rezultati  alata CodeMetrics - Tuning](dodatak_izvjestaju/NejlaHopic/CodeMetricsTuning.png)

### 3.1. Pregled primijenjenih tehnika i rezultata mjerenja

| Faza / Tehnika tuninga | Git Commit Hash | Opis izmjene (1 rečenica) | Vrijeme izvršavanja ($\mu s$ / $ms$) | Alocirana memorija (B / KB) | McCabe ($V(G)$) | Indeks održavanja (MI) |
| :--- | :---: | :--- | :---: | :---: | :---: | :---: |
| **0. Baseline (prije tuninga)** | ecdb691 | Početno stanje metode | 2706,5 µs | 29769,15 KB | 10 | 52 |
| **1.Tuning stringova u .NET-u** | 0169dd4 | Spajanje teksta sa `+=` zamijenjeno je klasom `StringBuilder`, koja ne pravi novi string u svakom prolazu. | 184,9 µs | 123,32 KB |10 | 51 |
| **2. Minimiziranje rada unutar petlje** | fc83887 | Kultura za formatiranje čita se jednom prije petlje, a proizvod jednom po stavci. | 208,7 µs | 123,32 KB | 10 | 50 |
| **3.Korištenje keširanja** | 15381b5 |  Isti `StringBuilder` se čuva u klasi i koristi u svakom pozivu, umjesto da se pravi novi. | 174,5 µs | 59,53 KB | 10 | 50 |

### 3.2. Diskusija (Performanse vs. Kvalitet koda)
 **Git commit hash sa implementiranim promjenama:** `15381b5`
 
 **Kratka analiza:** Nakon tri tehnike metoda je oko 15,5 puta brža (sa 2706,5 µs na 174,5 µs), a alocirana memorija je pala sa 29769,15 KB na 59,53 KB. Najviše je pomogao StringBuilder, jer je += u svakom prolazu pravio novi string i kopirao sav prethodni tekst, dok je keširanje prepolovilo preostalu memoriju. Minimiziranje rada unutar petlje nije donijelo ubrzanje (208,7 µs prema 184,9 µs), jer su čitanja izvučena iz petlje bila zanemariva u odnosu na formatiranje teksta. McCabe je ostao 10 jer nijedna tehnika nije mijenjala uslove ni petlju, a indeks održavanja je blago pao sa 52 na 50 jer su dodane nove naredbe i varijable. 

---

## 4. Refaktoring

 **Finalni Git commit hash (nakon refaktoringa):** `caf3f05`

### 4.1. Pregled refaktoring koraka po checklisti

| Redni br. | Naziv refaktoring tehnike | Stavka iz checkliste (Predavanje 8-1) | Kratki opis promjene u kodu |
| :---: | :--- | :--- | :--- |
| **1.** | Extract Method | Routine Level – *Extract a routine* | Računanje cijene stavke, dostave, popusta i procenta izdvojeno je u četiri privatne metode. |
| **2.** | Replace Magic Number | Data Level – *Replace a magic number with a named constant* | Uvedene su konstante za podrazumijevanu količinu, prag i procenat količinskog popusta, prag za dostavu i cijenu dostave. |
| **3.** | Split Variable | Data Level – *Convert a multi-use variable to multiple single-use variables* | Varijabla `ukupno` razdvojena je na `cijenaStavki` i `umanjenje`. |
| **4.** | Early Return | Statement Level – *Return as soon as you know the answer* | `PrimijeniPopust` odmah vraća cijenu ako kod ne postoji ili je iskorišten, pa nema ugniježđenih `if` iskaza. |
| **5.** | Introduce Explaining Variable | Data Level – *Introduce an intermediate variable* | Uslov za dostavu sačuvan je u varijabli `placaSeDostava`. |


### 4.2. Poređenje metrika (Poslije tuninga vs. Poslije refaktoringa)

| Metrika (Code Metrics) | Poslije Code Tuninga (Faza 3) | Poslije Refaktoringa (Faza 4) | Promjena ($\Delta$) |
| :--- | :---: | :---: | :---: |
| **Ciklomatska kompleksnost ($V(G)$)** | 10 | 3 | -7 |
| **Broj linija koda (LOC)** | 47 | 19 | -28 |
| **Indeks održavanja (MI)** | 50 | 60 | +10 |


 **Screenshot finalnog stanja Code Metrics alata:**

![Rezultati  alata CodeMetrics - Refactoring](dodatak_izvjestaju/NejlaHopic/CodeRefactoring.png)



### 4.3. Zaključak o refaktoringu

**Kratka analiza:** Refaktoringom je kompleksnost glavne metode pala sa 10 na 3, broj linija sa 47 na 19, a indeks održavanja je porastao sa 50 na 60, dok nijedna izdvojena metoda nema kompleksnost veću od 4. Kod je čitljiviji jer svaka metoda ima jednu odgovornost, a imenovane konstante objašnjavaju značenje brojeva. Ukupan broj linija svih pet metoda je 52, malo više nego prije, ali se svaka može zasebno razumjeti i mijenjati.