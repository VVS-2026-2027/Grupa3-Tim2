using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Running;
using Cvjecara_Latica.Controllers;
using Cvjecara_Latica.Models;

BenchmarkRunner.Run<ProsjecnaCijenaBenchmark>();

[MemoryDiagnoser]
public class ProsjecnaCijenaBenchmark
{
    private readonly HomeController _kontroler = new HomeController(null!, null!, null!, null!, null!);
    private List<Product> _proizvodi = new();

    [Params(1000)]
    public int BrojProizvoda;

    [GlobalSetup]
    public void Priprema()
    {
        string[] kategorije = { "Rosebox", "Birthdays", "Valentine", "Weddings", "Womensday" };
        var random = new Random(5); // isti seed => isti podaci u svakom mjerenju
        _proizvodi = Enumerable.Range(0, BrojProizvoda)
            .Select(_ => new Product
            {
                Price = Math.Round(random.NextDouble() * 200 + 1, 2),
                Category = kategorije[random.Next(kategorije.Length)]
            })
            .ToList();
    }

    [Benchmark(Baseline = true)]
    public double Pocetna() => _kontroler.IzracunajProsjecnuCijenu(_proizvodi, "rosebox", "20-50");

    [Benchmark]
    public double Tuning1() => _kontroler.IzracunajProsjecnuCijenu1(_proizvodi, "rosebox", "20-50");

    // Ovdje dodajemo Tuning2, Tuning3 i Refaktor

    [Benchmark]
    public double Tuning2() => _kontroler.IzracunajProsjecnuCijenu2(_proizvodi, "rosebox", "20-50");

    [Benchmark]
    public double Tuning3() => _kontroler.IzracunajProsjecnuCijenu3(_proizvodi, "rosebox", "20-50");

    [Benchmark]
    public double Refaktor() => _kontroler.IzracunajProsjecnuCijenuRefaktor(_proizvodi, "rosebox", "20-50");
}