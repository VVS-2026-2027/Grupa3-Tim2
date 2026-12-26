using Cvjecara_Latica.Models;
using Cvjecara_Latica.Services;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace UkupnaCijena.Tests
{
    // Regresijski testovi: tuning i refaktoring ne smiju promijeniti rezultat pocetne metode.
    [TestClass]
    public class VerzijeTests
    {
        private const double Tolerancija = 0.001;
        private readonly KalkulatorCijene _kalkulator = new KalkulatorCijene();

        [TestMethod]
        [DataRow(0.0, 1, 10.0, DiscountType.PercentageOff, false)]  // cijena 0
        [DataRow(20.0, null, 10.0, DiscountType.PercentageOff, true)] // kolicina nije zadana, dostava, iskoristen kod
        [DataRow(49.99, 1, 10.0, DiscountType.PercentageOff, false)] // tik ispod praga za dostavu
        [DataRow(50.0, 1, 10.0, DiscountType.AmountOff, false)]      // tacno na pragu za dostavu
        [DataRow(15.5, 9, 10.0, DiscountType.PercentageOff, false)]  // ispod praga za kolicinski popust
        [DataRow(15.5, 10, 10.0, DiscountType.PercentageOff, false)] // tacno na pragu za kolicinski popust
        [DataRow(20.0, 1, 100.0, DiscountType.AmountOff, false)]     // popust veci od cijene, uz dostavu
        public void SveVerzije_VracajuIstiRezultatKaoPocetna(double cijena, int? kolicina, double iznos, DiscountType tip, bool iskoristen)
        {
            var proizvod = new Product { Name = "Ruza", Price = cijena };
            var stavke = new List<Cart> { new Cart { Product = proizvod, ProductQuantity = kolicina } };
            var popust = new Discount { DiscountAmount = iznos, DiscountType = tip, IsUsed = iskoristen };

            double ocekivano = _kalkulator.IzracunajUkupnuCijenu(stavke, popust, out string ocekivaniPregled);

            Assert.AreEqual(ocekivano, _kalkulator.IzracunajUkupnuCijenu1(stavke, popust, out string pregled1), Tolerancija);
            Assert.AreEqual(ocekivano, _kalkulator.IzracunajUkupnuCijenu2(stavke, popust, out string pregled2), Tolerancija);
            Assert.AreEqual(ocekivano, _kalkulator.IzracunajUkupnuCijenu3(stavke, popust, out string pregled3), Tolerancija);
            Assert.AreEqual(ocekivano, _kalkulator.IzracunajUkupnuCijenuRefaktor(stavke, popust, out string pregled4), Tolerancija);

            Assert.AreEqual(ocekivaniPregled, pregled1);
            Assert.AreEqual(ocekivaniPregled, pregled2);
            Assert.AreEqual(ocekivaniPregled, pregled3);
            Assert.AreEqual(ocekivaniPregled, pregled4);
        }
    }
}
