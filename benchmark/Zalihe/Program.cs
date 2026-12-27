using System.Diagnostics;
using Cvjecara_Latica.Models;
using static Cvjecara_Latica.Controllers.ProductsController;

const int ponavljanja = 100000;
var proizvodi = Enumerable.Range(0, 100)
    .Select(i => new Product { Stock = i % 10, Price = 1.25 + i }).ToList();

void Izmjeri(Func<IReadOnlyList<Product>, decimal> obracun)
{
    decimal kontrola = 0;
    for (int i = 0; i < 10000; i++)
        kontrola += obracun(proizvodi);

    long prije = GC.GetAllocatedBytesForCurrentThread();
    long pocetak = Stopwatch.GetTimestamp();
    for (int i = 0; i < ponavljanja; i++)
        kontrola += obracun(proizvodi);
    var vrijeme = Stopwatch.GetElapsedTime(pocetak);
    long bajti = GC.GetAllocatedBytesForCurrentThread() - prije;
    Console.WriteLine($"{obracun.Method.Name} {vrijeme.TotalMicroseconds / ponavljanja:F3} µs {bajti / ponavljanja} B kontrola={kontrola}");
}

Izmjeri(VrijednostZaliha);
Izmjeri(VrijednostZaliha1);
Izmjeri(VrijednostZaliha2);
Izmjeri(VrijednostZaliha3);
Izmjeri(VrijednostZalihaRefaktorisano);
