# Kontrolni graf početne metode

Predložak za ručno crtanje. Čvor 14 obuhvata uvećanje brojača nakon svake obrađene ili preskočene stavke.

```mermaid
flowchart TD
  A([1 Ulaz]) --> B{2 Lista je null?}
  B -- Da --> C[3 Vrati nulu]
  C --> Z([16 Izlaz])
  B -- Ne --> D[4 Nova lista iznosa, i = 0]
  D --> E{5 i < Count?}
  E -- Ne --> O[15 Saberi, zaokruži i vrati]
  O --> Z
  E -- Da --> F[6 Učitaj proizvod]
  F --> G{7 Proizvod je null?}
  G -- Da --> N[14 i++]
  G -- Ne --> H{8 Stock ≤ 0?}
  H -- Da --> N
  H -- Ne --> I{9 Stock > 1000?}
  I -- Da --> N
  I -- Ne --> J{10 Cijena nije konačna?}
  J -- Da --> N
  J -- Ne --> K{11 Cijena < 0.01?}
  K -- Da --> N
  K -- Ne --> L{12 Cijena > 10000?}
  L -- Da --> N
  L -- Ne --> M[13 Dodaj cijenu puta količinu]
  M --> N
  N --> E
```

Graf ima 16 čvorova i 23 grane. Odluke su 2, 5 i 7–12. Operatori `||` prekidaju provjeru čim jedan uslov postane tačan.
