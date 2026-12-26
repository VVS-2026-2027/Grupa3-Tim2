using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Running;
using Cvjecara_Latica.Models;
using Cvjecara_Latica.Services;

BenchmarkRunner.Run<UkupnaCijenaBenchmark>();

[MemoryDiagnoser]
public class UkupnaCijenaBenchmark
{
    private readonly KalkulatorCijene _kalkulator = new KalkulatorCijene();
    private readonly Discount _popust = new Discount { DiscountType = DiscountType.PercentageOff, DiscountAmount = 10 };
    private List<Cart> _stavke = new();

    [Params(1000)]
    public int BrojStavki;

    [GlobalSetup]
    public void Priprema()
    {
        var random = new Random(7); // isti seed, pa su podaci isti u svakom mjerenju
        _stavke = Enumerable.Range(1, BrojStavki)
            .Select(i => new Cart
            {
                Product = new Product { Name = "Proizvod " + i, Price = Math.Round(random.NextDouble() * 200 + 1, 2) },
                ProductQuantity = random.Next(1, 16)
            })
            .ToList();
    }

    [Benchmark(Baseline = true)]
    public double Pocetna() => _kalkulator.IzracunajUkupnuCijenu(_stavke, _popust, out _);

    [Benchmark]
    public double Tuning1() => _kalkulator.IzracunajUkupnuCijenu1(_stavke, _popust, out _);

    [Benchmark]
    public double Tuning2() => _kalkulator.IzracunajUkupnuCijenu2(_stavke, _popust, out _);

    [Benchmark]
    public double Tuning3() => _kalkulator.IzracunajUkupnuCijenu3(_stavke, _popust, out _);
}
