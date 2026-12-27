using Cvjecara_Latica.Models;
using static Cvjecara_Latica.Controllers.ProductsController;

public class ZaliheTests
{
    private static Product P(int stock, double price) => new() { Stock = stock, Price = price };

    private static void Provjeri(Product?[]? lista, decimal rezultat)
    {
        Assert.Equal(rezultat, VrijednostZaliha1(lista));
        Assert.Equal(rezultat, VrijednostZaliha2(lista));
        Assert.Equal(rezultat, VrijednostZaliha3(lista));
        Assert.Equal(rezultat, VrijednostZalihaRefaktorisano(lista));
        Assert.Equal(rezultat, VrijednostZaliha(lista));
    }

    // Branch, basis path – nema kataloga.
    [Fact]
    public void NullLista() => Provjeri(null, 0m);

    // Loop, basis path – nula iteracija.
    [Fact]
    public void Prazna() => Provjeri([], 0m);

    // Branch, basis path – nedostaje stavka.
    [Fact]
    public void NullStavka() => Provjeri([null], 0m);

    // MC/DC, basis path – prvi uslov količine.
    [Fact]
    public void Rasprodano() => Provjeri([P(0, 2)], 0m);

    // MC/DC, basis path – drugi uslov količine.
    [Fact]
    public void PrevelikaKolicina() => Provjeri([P(1001, 2)], 0m);

    // MC/DC, basis path – NaN ne zadovoljava nijedno poređenje.
    [Fact]
    public void NijeBroj() => Provjeri([P(1, double.NaN)], 0m);

    // MC/DC, basis path – preniska cijena.
    [Fact]
    public void IspodMinimuma() => Provjeri([P(1, 0.009)], 0m);

    // MC/DC, basis path – previsoka cijena.
    [Fact]
    public void IznadMaksimuma() => Provjeri([P(1, 10000.01)], 0m);

    // Statement, MC/DC, basis path – svi uslovi odbacivanja netačni.
    [Fact]
    public void Ispravno() => Provjeri([P(1, 2)], 2m);

    // Loop, data flow – dvije iteracije na dozvoljenim granicama.
    [Fact]
    public void Granice() => Provjeri([P(1, 0.01), P(1000, 10000)], 10000000.01m);

    // Data flow, loop – preskok čuva zbir, zaokruživanje samo na kraju.
    [Fact]
    public void Mjesovito() => Provjeri([P(2, 1.0025), null, P(-1, 8), P(1, 1.005)], 3.01m);

    // Boundary, statement – pola centa naviše.
    [Fact]
    public void PolaCenta() => Provjeri([P(1, 1.005)], 1.01m);

    // Loop, data flow – hiljadu prolaza.
    [Fact]
    public void VelikaLista() => Provjeri(Enumerable.Repeat(P(3, 2), 1000).ToArray(), 6000m);
}
