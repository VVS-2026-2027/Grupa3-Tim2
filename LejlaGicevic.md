# Izvještaj – Projektni zadatak II (Verifikacija i validacija softvera)

* **Ime i prezime studenta:** Lejla Gičević
* **Broj indeksa:** 19326
* **Tim / Grupa:** Grupa 3 – Tim 2
* **Analizirana metoda:** `HomeController.IzracunajProsjecnuCijenu()`

---

## 0. Proširenje metode

Odabrana je metoda `HomeController.SearchResults` (V(G) = 17). Ona ima dovoljno `if` iskaza, ali nema petlje ni algoritam preračunavanja, koje zadatak traži, pa ju je bilo potrebno proširiti.

Postojeća logika filtriranja po kategoriji i opsegu cijene izdvojena je u metodu `IzracunajProsjecnuCijenu` i proširena sa dvije petlje i računanjem prosječne cijene. Izdvojena je zato što `SearchResults` direktno koristi bazu podataka, što bi otežalo unit testiranje i uticalo na mjerenje performansi.

Nova metoda se poziva iz `SearchResults`, a prosječna cijena se prikazuje kupcu na stranici pretrage. Proširena metoda ima V(G) = 14 i kompajlira se.

## 1. McCabe metrika i kontrolni graf

**Početni Git commit hash (baseline):** `32d3d1a`

### 1.1. Poređenje ručnog proračuna i IDE alata

| Metrika | Ručni proračun | Rezultat IDE alata (Code Metrics) | Napomena / Razlika |
| :--- | :---: | :---: | :--- |
| **Ciklomatska kompleksnost ($V(G)$)** | 14 | 14 | Identično |
| **Broj linija koda (LOC)** | - | 49 (izvršnih 20) | - |
| **Indeks održavanja (MI)** | - | 49 | - |
| **Dubina nasljeđivanja / Coupling** | - | 3 / 4 | Dubina se odnosi na klasu `HomeController`, coupling na metodu |

Ručni proračun: 1 + 7 `if` + 2 `for` + 3 `&&` + 1 `||` = 14. Provjera preko grafa: V(G) = E − N + 2 = 37 − 25 + 2 = 14.

### 1.2. Kontrolni graf i IDE Code Metrics
* **Rukom nacrtan kontrolni graf (CFG):**

  ![Kontrolni graf](dodatak_izvjestaju/LejlaGicevic/graf.jpg)

  **Legenda čvorova:** 1 – početne vrijednosti `min` i `max`; 2 – cijena zadana?; 3 – sadrži `-`?; 4 – `Split`; 5 – `Length == 2`?; 6 – donja granica je broj?; 7 – gornja granica je broj?; 8 – `min = od, max = doCijene`; 9 – tačna cijena je broj?; 10 – `min = max = tacna`; 11 – nova lista, `i = 0`; 12 – `i < proizvodi.Count`?; 13 – kategorija nije zadana?; 14 – ista kategorija?; 15 – `Price >= min`?; 16 – `Price <= max`?; 17 – `cijene.Add`; 18 – `i++`; 19 – `suma = 0, i = 0`; 20 – `i < cijene.Count`?; 21 – `suma += cijene[i], i++`; 22 – `Count == 0`?; 23 – `return 0`; 24 – `return suma / Count`; 25 – kraj.

  
  Isti graf sa upisanim naredbama i uslovima u čvorovima:

  ![Kontrolni graf 2](dodatak_izvjestaju/LejlaGicevic/graf2.jpg)

* **Screenshot IDE Code Metrics alata:**

  ![Metrike metode](dodatak_izvjestaju/LejlaGicevic/metrike_pocetna.png)

  ![Metrike klase](dodatak_izvjestaju/LejlaGicevic/metrike_klasa.png)

* **Raspisane putanje u kontrolnom grafu:** zbog petlji ukupan broj putanja nije ograničen, pa je raspisan skup nezavisnih putanja. Od teorijskih 14 izvodljivo je 13, jer prazna lista cijena uvijek vodi na `return 0`.

| Put | Čvorovi |
| :---: | :--- |
| 1 | 1-2-11-12-19-20-22-23-25 |
| 2 | 1-2-11-12-13-15-16-17-18-12-19-20-21-20-22-24-25 |
| 3 | 1-2-11-12-13-14-15-16-17-18-12-19-20-21-20-22-24-25 |
| 4 | 1-2-11-12-13-14-18-12-19-20-22-23-25 |
| 5 | 1-2-3-9-10-11-12-13-15-16-17-18-12-19-20-21-20-22-24-25 |
| 6 | 1-2-3-9-11-12-13-15-16-17-18-12-19-20-21-20-22-24-25 |
| 7 | 1-2-3-4-5-6-7-8-11-12-13-15-16-17-18-12-19-20-21-20-22-24-25 |
| 8 | 1-2-3-4-5-11-12-13-15-16-17-18-12-19-20-21-20-22-24-25 |
| 9 | 1-2-3-4-5-6-11-12-13-15-16-17-18-12-19-20-21-20-22-24-25 |
| 10 | 1-2-3-4-5-6-7-11-12-13-15-16-17-18-12-19-20-21-20-22-24-25 |
| 11 | 1-2-3-9-10-11-12-13-15-18-12-19-20-22-23-25 |
| 12 | 1-2-3-9-10-11-12-13-15-16-18-12-19-20-22-23-25 |
| 13 | 1-2-11-12-13-15-16-17-18-12-13-15-16-17-18-12-19-20-21-20-21-20-22-24-25 |

### 1.3. Diskusija kvaliteta koda
 **Kratka analiza (maksimalno 3 rečenice):** V(G) = 14 je u rasponu od 10 do 20, što znači da je metoda složenija i da treba razmisliti o njenoj podjeli. Indeks održavanja od 49 je ispod granice od 65 sa predavanja, pa se metoda teže održava, iako je Visual Studio označava zelenom bojom. Razlog je to što jedna metoda čita opseg cijene, filtrira proizvode i računa prosjek, pa je i teža za testiranje jer za pokrivanje svih nezavisnih putanja treba mnogo testova.

---

## 2. White-box testiranje

 **Git commit hash sa implementiranim testovima:** `f960af0`

### 2.1. Primijenjene tehnike i pokrivenost (Code Coverage)

| Tehnika testiranja | Primjenjiva? (Da/Ne) | Obrazloženje (ako nije primjenjiva) | Naziv unit test metoda u kodu |
| :--- | :---: | :--- | :--- |
| **Statement coverage** | Da | / | `Statement_*` (2 testa) |
| **Branch (Decision) coverage** | Da | / | `Statement_*` i `Branch_*` |
| **Condition coverage** | Da | / | prethodni testovi, `Condition_*` i `MCDC_ParsiranjeOpsega` |
| **MCDC coverage** | Da | / | `MCDC_ParsiranjeOpsega`, `MCDC_Kategorija`, `MCDC_OpsegCijene` |
| **Loop coverage** | Da | Kod nema maksimum, pa je pretpostavljeno n = 100 | `Loop_PrvaPetlja_BrojProizvoda`, `Loop_DrugaPetlja_BrojPogodaka` |
| **Data flow coverage** | Da | / | `DataFlow_MinIMax`, `DataFlow_Suma_OdPocetneVrijednostiDoRezultata` |
| **Path coverage** | Da | Broj putanja je neograničen zbog petlji, pa su testirane nezavisne putanje | `Path_NezavisniPutevi`, `Path_Put13_DvaPogotka` |

### 2.2. Dizajnirani testni slučajevi (Pregled)

Ulazni parametri su navedeni redom: cijene proizvoda (kategorija); `category`, `price`.

| ID testa | Naziv unit test metode u kodu | Ulazni parametri | Očekivani izlaz / ponašanje | Koju granu / putanju pokriva (čvorovi sa CFG-a) |
| :--- | :--- | :--- | :---: | :--- |
| **TC-01** | `Statement_OpsegCijena_VracaProsjekOdgovarajucih` | 10, 14, 30 (Rosebox), 10 (Valentine); `"rosebox"`, `"5-20"` | 12 | 1-2-3-4-5-6-7-8-11, petlja 12–18 (4×), 12-19, petlja 20-21 (2×), 20-22-24-25 |
| **TC-02** | `Statement_TacnaCijenaBezPogodaka_VracaNulu` | 50 (Rosebox); `"rosebox"`, `"200"` | 0 | 1-2-3-9-10-11-12-13-14-15-18-12-19-20-22-23-25 |
| **TC-03** | `Branch_CijenaNijeZadana_UzimaSveCijene` | 10, 30 (Rosebox); `"rosebox"`, `null` | 20 | 1-2-11-12-13-14-15-16-17-18-12-13-14-15-16-17-18-12-19-20-21-20-21-20-22-24-25 |
| **TC-04** | `Branch_OpsegSaTriDijela_IgnoriseFilterCijene` | 10, 30 (Rosebox); `"rosebox"`, `"1-2-3"` | 20 | 1-2-3-4-5-11-12-13-14-15-16-17-18-12-13-14-15-16-17-18-12-19-20-21-20-21-20-22-24-25 |
| **TC-05** | `Branch_CijenaNijeBroj_IgnoriseFilterCijene` | 10, 30 (Rosebox); `"rosebox"`, `"abc"` | 20 | 1-2-3-9-11-12-13-14-15-16-17-18-12-13-14-15-16-17-18-12-19-20-21-20-21-20-22-24-25 |
| **TC-06** | `Condition_KategorijaNijeZadana_UzimaSveKategorije` | 10 (Rosebox), 20 (Valentine); `null`, `"5-20"` | 15 | 1-2-3-4-5-6-7-8-11-12-13-15-16-17-18-12-13-15-16-17-18-12-19-20-21-20-21-20-22-24-25 |
| **TC-07** | `Condition_CijenaIspodMinimuma_NeUzimaSe` | 4, 10 (Rosebox); `"rosebox"`, `"5-20"` | 10 | 1-2-3-4-5-6-7-8-11-12-13-14-15-18-12-13-14-15-16-17-18-12-19-20-21-20-22-24-25 |
| **TC-08** | `Condition_CijenaIznadMaksimuma_NeUzimaSe` | 10, 21 (Rosebox); `"rosebox"`, `"5-20"` | 10 | 1-2-3-4-5-6-7-8-11-12-13-14-15-16-17-18-12-13-14-15-16-18-12-19-20-21-20-22-24-25 |
| **TC-09** | `MCDC_ParsiranjeOpsega` | 10, 30 (Rosebox); `"rosebox"`, `"5-20"` | 10 | 1-2-3-4-5-6-7-8-11-12-13-14-15-16-17-18-12-13-14-15-16-18-12-19-20-21-20-22-24-25 |
| **TC-10** | `MCDC_ParsiranjeOpsega` | 10, 30 (Rosebox); `"rosebox"`, `"5-20-9"` | 20 | 1-2-3-4-5-11-12-13-14-15-16-17-18-12-13-14-15-16-17-18-12-19-20-21-20-21-20-22-24-25 |
| **TC-11** | `MCDC_ParsiranjeOpsega` | 10, 30 (Rosebox); `"rosebox"`, `"a-20"` | 20 | 1-2-3-4-5-6-11-12-13-14-15-16-17-18-12-13-14-15-16-17-18-12-19-20-21-20-21-20-22-24-25 |
| **TC-12** | `MCDC_ParsiranjeOpsega` | 10, 30 (Rosebox); `"rosebox"`, `"5-b"` | 20 | 1-2-3-4-5-6-7-11-12-13-14-15-16-17-18-12-13-14-15-16-17-18-12-19-20-21-20-21-20-22-24-25 |
| **TC-13** | `MCDC_Kategorija` | 10 (Rosebox); `null`, `null` | 10 | 1-2-11-12-13-15-16-17-18-12-19-20-21-20-22-24-25 |
| **TC-14** | `MCDC_Kategorija` | 10 (Rosebox); `"rosebox"`, `null` | 10 | 1-2-11-12-13-14-15-16-17-18-12-19-20-21-20-22-24-25 |
| **TC-15** | `MCDC_Kategorija` | 10 (Rosebox); `"valentine"`, `null` | 0 | 1-2-11-12-13-14-18-12-19-20-22-23-25 |
| **TC-16** | `MCDC_OpsegCijene` | 5 (Rosebox); `"rosebox"`, `"5-20"` | 5 | 1-2-3-4-5-6-7-8-11-12-13-14-15-16-17-18-12-19-20-21-20-22-24-25 |
| **TC-17** | `MCDC_OpsegCijene` | 20 (Rosebox); `"rosebox"`, `"5-20"` | 20 | 1-2-3-4-5-6-7-8-11-12-13-14-15-16-17-18-12-19-20-21-20-22-24-25 |
| **TC-18** | `MCDC_OpsegCijene` | 4.99 (Rosebox); `"rosebox"`, `"5-20"` | 0 | 1-2-3-4-5-6-7-8-11-12-13-14-15-18-12-19-20-22-23-25 |
| **TC-19** | `MCDC_OpsegCijene` | 20.01 (Rosebox); `"rosebox"`, `"5-20"` | 0 | 1-2-3-4-5-6-7-8-11-12-13-14-15-16-18-12-19-20-22-23-25 |
| **TC-20** | `Loop_PrvaPetlja_BrojProizvoda` | 0 proizvoda; `null`, `null` | 0 | 1-2-11-12-19-20-22-23-25 |
| **TC-21** | `Loop_PrvaPetlja_BrojProizvoda` | 1 proizvod; `null`, `null` | 1 | 1-2-11-12-13-15-16-17-18-12-19-20-21-20-22-24-25 |
| **TC-22** | `Loop_PrvaPetlja_BrojProizvoda` | 2 proizvoda; `null`, `null` | 1,5 | 1-2-11-12-13-15-16-17-18-12-13-15-16-17-18-12-19-20-21-20-21-20-22-24-25 |
| **TC-23** | `Loop_PrvaPetlja_BrojProizvoda` | 50 proizvoda; `null`, `null` | 25,5 | 1-2-11, petlja 12–18 (50×), 12-19, petlja 20-21 (50×), 20-22-24-25 |
| **TC-24** | `Loop_PrvaPetlja_BrojProizvoda` | 99 proizvoda; `null`, `null` | 50 | 1-2-11, petlja 12–18 (99×), 12-19, petlja 20-21 (99×), 20-22-24-25 |
| **TC-25** | `Loop_PrvaPetlja_BrojProizvoda` | 100 proizvoda; `null`, `null` | 50,5 | 1-2-11, petlja 12–18 (100×), 12-19, petlja 20-21 (100×), 20-22-24-25 |
| **TC-26** | `Loop_PrvaPetlja_BrojProizvoda` | 101 proizvod; `null`, `null` | 51 | 1-2-11, petlja 12–18 (101×), 12-19, petlja 20-21 (101×), 20-22-24-25 |
| **TC-27** | `Loop_DrugaPetlja_BrojPogodaka` | 101 proizvod, 0 pogodaka; `"rosebox"`, `null` | 0 | 1-2-11, petlja 12–18 (101×), 12-19, 20-22-23-25 |
| **TC-28** | `Loop_DrugaPetlja_BrojPogodaka` | 101 proizvod, 1 pogodak; `"rosebox"`, `null` | 1 | 1-2-11, petlja 12–18 (101×), 12-19, petlja 20-21 (1×), 20-22-24-25 |
| **TC-29** | `Loop_DrugaPetlja_BrojPogodaka` | 101 proizvod, 2 pogotka; `"rosebox"`, `null` | 1,5 | 1-2-11, petlja 12–18 (101×), 12-19, petlja 20-21 (2×), 20-22-24-25 |
| **TC-30** | `Loop_DrugaPetlja_BrojPogodaka` | 101 proizvod, 50 pogodaka; `"rosebox"`, `null` | 25,5 | 1-2-11, petlja 12–18 (101×), 12-19, petlja 20-21 (50×), 20-22-24-25 |
| **TC-31** | `Loop_DrugaPetlja_BrojPogodaka` | 101 proizvod, 99 pogodaka; `"rosebox"`, `null` | 50 | 1-2-11, petlja 12–18 (101×), 12-19, petlja 20-21 (99×), 20-22-24-25 |
| **TC-32** | `Loop_DrugaPetlja_BrojPogodaka` | 101 proizvod, 100 pogodaka; `"rosebox"`, `null` | 50,5 | 1-2-11, petlja 12–18 (101×), 12-19, petlja 20-21 (100×), 20-22-24-25 |
| **TC-33** | `Loop_DrugaPetlja_BrojPogodaka` | 101 proizvod, 101 pogodak; `"rosebox"`, `null` | 51 | 1-2-11, petlja 12–18 (101×), 12-19, petlja 20-21 (101×), 20-22-24-25 |
| **TC-34** | `DataFlow_MinIMax` | 0, 10, 200 (Rosebox); `null`, `null` | 70 | 1-2-11-12-13-15-16-17-18-12-13-15-16-17-18-12-13-15-16-17-18-12-19-20-21-20-21-20-21-20-22-24-25 |
| **TC-35** | `DataFlow_MinIMax` | 0, 10, 200 (Rosebox); `null`, `"5-20"` | 10 | 1-2-3-4-5-6-7-8-11-12-13-15-18-12-13-15-16-17-18-12-13-15-16-18-12-19-20-21-20-22-24-25 |
| **TC-36** | `DataFlow_MinIMax` | 0, 10, 200 (Rosebox); `null`, `"200"` | 200 | 1-2-3-9-10-11-12-13-15-18-12-13-15-18-12-13-15-16-17-18-12-19-20-21-20-22-24-25 |
| **TC-37** | `DataFlow_Suma_OdPocetneVrijednostiDoRezultata` | 10, 20 (Rosebox); `null`, `null` | 15 | 1-2-11-12-13-15-16-17-18-12-13-15-16-17-18-12-19-20-21-20-21-20-22-24-25 |
| **TC-38** | `Path_NezavisniPutevi` | prazna lista; `null`, `null` | 0 | 1-2-11-12-19-20-22-23-25 |
| **TC-39** | `Path_NezavisniPutevi` | 10 (Rosebox); `null`, `null` | 10 | 1-2-11-12-13-15-16-17-18-12-19-20-21-20-22-24-25 |
| **TC-40** | `Path_NezavisniPutevi` | 10 (Rosebox); `"rosebox"`, `null` | 10 | 1-2-11-12-13-14-15-16-17-18-12-19-20-21-20-22-24-25 |
| **TC-41** | `Path_NezavisniPutevi` | 10 (Rosebox); `"valentine"`, `null` | 0 | 1-2-11-12-13-14-18-12-19-20-22-23-25 |
| **TC-42** | `Path_NezavisniPutevi` | 10 (Rosebox); `null`, `"10"` | 10 | 1-2-3-9-10-11-12-13-15-16-17-18-12-19-20-21-20-22-24-25 |
| **TC-43** | `Path_NezavisniPutevi` | 10 (Rosebox); `null`, `"abc"` | 10 | 1-2-3-9-11-12-13-15-16-17-18-12-19-20-21-20-22-24-25 |
| **TC-44** | `Path_NezavisniPutevi` | 10 (Rosebox); `null`, `"5-20"` | 10 | 1-2-3-4-5-6-7-8-11-12-13-15-16-17-18-12-19-20-21-20-22-24-25 |
| **TC-45** | `Path_NezavisniPutevi` | 10 (Rosebox); `null`, `"5-20-9"` | 10 | 1-2-3-4-5-11-12-13-15-16-17-18-12-19-20-21-20-22-24-25 |
| **TC-46** | `Path_NezavisniPutevi` | 10 (Rosebox); `null`, `"a-20"` | 10 | 1-2-3-4-5-6-11-12-13-15-16-17-18-12-19-20-21-20-22-24-25 |
| **TC-47** | `Path_NezavisniPutevi` | 10 (Rosebox); `null`, `"5-b"` | 10 | 1-2-3-4-5-6-7-11-12-13-15-16-17-18-12-19-20-21-20-22-24-25 |
| **TC-48** | `Path_NezavisniPutevi` | 10 (Rosebox); `null`, `"11"` | 0 | 1-2-3-9-10-11-12-13-15-18-12-19-20-22-23-25 |
| **TC-49** | `Path_NezavisniPutevi` | 10 (Rosebox); `null`, `"9"` | 0 | 1-2-3-9-10-11-12-13-15-16-18-12-19-20-22-23-25 |
| **TC-50** | `Path_Put13_DvaPogotka` | 10, 20 (Rosebox); `null`, `null` | 15 | 1-2-11-12-13-15-16-17-18-12-13-15-16-17-18-12-19-20-21-20-21-20-22-24-25 |

### 2.3. Dokaz izvršavanja i pokrivenosti
 **Screenshot Test Runner-a i Code Coverage alata:**

  ![Rezultat testova](dodatak_izvjestaju/LejlaGicevic/testovi_rezultat.png)

  ![Pokrivenost koda](dodatak_izvjestaju/LejlaGicevic/pokrivenost.png)

---

## 3. Code Tuning (Optimizacija performansi)

 **Alat korišten za mjerenje:** `BenchmarkDotNet v0.14.0 (13–22 iteracije po metodi, 1000 proizvoda)`

### 3.1. Pregled primijenjenih tehnika i rezultata mjerenja

| Faza / Tehnika tuninga | Git Commit Hash | Opis izmjene (1 rečenica) | Vrijeme izvršavanja ($\mu s$ / $ms$) | Alocirana memorija (B / KB) | McCabe ($V(G)$) | Indeks održavanja (MI) |
| :--- | :---: | :--- | :---: | :---: | :---: | :---: |
| **0. Baseline (prije tuninga)** | `32d3d1a` | Početno stanje metode | 29,32 µs | 40712 B | 14 | 49 |
| **1. Jamming (spajanje petlji)** | `75efb9a` | Dvije petlje su spojene u jednu, pa pomoćna lista cijena više nije potrebna. | 28,36 µs | 40104 B | 13 | 50 |
| **2. Minimiziranje rada unutar petlje** | `f86ca6f` | Provjera i pretvaranje tražene kategorije u mala slova izvršavaju se jednom, prije petlje. | 20,73 µs | 40104 B | 14 | 48 |
| **3. Tuning stringova** | `91226f2` | Poređenje preko `ToLower()` zamijenjeno je metodom `string.Compare`, koja ne pravi nove stringove. | 5,55 µs | 104 B | 13 | 48 |

![Rezultati mjerenja](dodatak_izvjestaju/LejlaGicevic/benchmark.png)

### 3.2. Diskusija (Performanse vs. Kvalitet koda)
 **Git commit hash sa implementiranim promjenama:** `91226f2`

 
**Kratka analiza (maksimalno 4 rečenice):** Nakon tri tehnike metoda je oko 5,3 puta brža (sa 29,32 µs na 5,55 µs), a alocirana memorija je pala sa 40712 B na 104 B. Najviše je pomogla treća tehnika, jer `string.Compare` poredi kategorije direktno, dok je `ToLower()` pravio novi string za skoro svaki proizvod. McCabe je pao sa 14 na 13 jer je spajanjem petlji uklonjena jedna petlja. Indeks održavanja je ostao skoro isti (49 na početku, 48 na kraju), jer je tuning ubrzao kod, ali je metoda i dalje duga i radi više poslova odjednom.

---

## 4. Refaktoring

 **Finalni Git commit hash (nakon refaktoringa):** `eb725be`

### 4.1. Pregled refaktoring koraka po checklisti

| Redni br. | Naziv refaktoring tehnike | Stavka iz checkliste (Predavanje 8-1) | Kratki opis promjene u kodu |
| :---: | :--- | :--- | :--- |
| **1.** | Izdvajanje metoda | Extract a routine | Čitanje opsega cijene i provjera filtera izdvojeni su u metode `OdrediOpsegCijena`, `PokusajProcitatiCijenu` i `OdgovaraFilteru`. |
| **2.** | Uvođenje imenovanih konstanti | Replace a magic number with a named constant | Vrijednosti `"USD"`, `'-'`, 0 i `double.MaxValue` zamijenjene su konstantama. |
| **3.** | Izdvajanje složenog uslova | Move a complex boolean expression into a well-named boolean function | Uslov za kategoriju izdvojen je u metodu `JeTrazenaKategorija`. |
| **4.** | Raniji povratak iz metode | Return as soon as you know the answer | `OdrediOpsegCijena` vraća rezultat čim je opseg poznat, umjesto ugniježđenih `if` blokova. |

### 4.2. Poređenje metrika (Poslije tuninga vs. Poslije refaktoringa)

| Metrika (Code Metrics) | Poslije Code Tuninga (Faza 3) | Poslije Refaktoringa (Faza 4) | Promjena ($\Delta$) |
| :--- | :---: | :---: | :---: |
| **Ciklomatska kompleksnost ($V(G)$)** | 13 | 4 | -9 |
| **Broj linija koda (LOC)** | 51 | 18 | -33 |
| **Indeks održavanja (MI)** | 48 | 65 | +17 |


Vrijednosti poslije refaktoringa odnose se na glavnu metodu `IzracunajProsjecnuCijenuRefaktor`. Izdvojene pomoćne metode imaju V(G) od 1 do 7 i MI od 67 do 89.

**Screenshot finalnog stanja Code Metrics alata:**

![Metrike poslije refaktoringa](dodatak_izvjestaju/LejlaGicevic/metrike_refaktoring.png)

### 4.3. Zaključak o refaktoringu
**Kratka analiza (maksimalno 3 rečenice):** Refaktoringom je metoda podijeljena na manje metode sa jasnim nazivima, pa se iz glavne metode odmah vidi šta radi: odredi opseg cijene, filtrira proizvode i izračuna prosjek. V(G) glavne metode je pao sa 13 na 4, a MI je porastao sa 48 na 65, pa je kod lakši za čitanje, testiranje i izmjene. Ukupna složenost nije nestala, nego je raspoređena na pet metoda, od kojih je svaka zasebno jednostavna.