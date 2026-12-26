using Cvjecara_Latica.Controllers;
using Cvjecara_Latica.Models;

namespace ProsjecnaCijena.Tests
{
    // Regresijski testovi: nakon tuninga i refaktoringa rezultat mora ostati isti.
    public class RegresijaTests
    {
        private readonly HomeController _kontroler = new HomeController(null!, null!, null!, null!, null!);

        [Theory]
        [InlineData(null, null)]
        [InlineData("rosebox", null)]
        [InlineData("ROSEBOX", "5-20")]
        [InlineData("valentine", "5 - 20 USD")]
        [InlineData(null, "200")]
        [InlineData(null, "20 USD")]
        [InlineData(null, "abc")]
        [InlineData(null, "1-2-3")]
        [InlineData(null, "a-20")]
        [InlineData(null, "5-b")]
        [InlineData(null, "-5")]
        [InlineData("nepostojeca", "5-20")]
        public void SveVerzije_VracajuIstiRezultat(string? category, string? price)
        {
            var proizvodi = new List<Product>
            {
                new Product { Price = 5, Category = "Rosebox" },
                new Product { Price = 12.5, Category = "rosebox" },
                new Product { Price = 20, Category = "Valentine" },
                new Product { Price = 200, Category = "Weddings" }
            };
            double ocekivano = _kontroler.IzracunajProsjecnuCijenu(proizvodi, category, price);

            Assert.Equal(ocekivano, _kontroler.IzracunajProsjecnuCijenu1(proizvodi, category, price), 6);
            // Ovdje dodajemo verzije 2, 3 i Refaktor

            Assert.Equal(ocekivano, _kontroler.IzracunajProsjecnuCijenu2(proizvodi, category, price), 6);

            Assert.Equal(ocekivano, _kontroler.IzracunajProsjecnuCijenu3(proizvodi, category, price), 6);

            Assert.Equal(ocekivano, _kontroler.IzracunajProsjecnuCijenuRefaktor(proizvodi, category, price), 6);
        }
    }
}