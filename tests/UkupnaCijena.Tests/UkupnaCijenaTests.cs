using Cvjecara_Latica.Models;
using Cvjecara_Latica.Services;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace UkupnaCijena.Tests
{
    [TestClass]
    public class UkupnaCijenaTests
    {
        private const double Tolerancija = 0.001;
        private readonly KalkulatorCijene _kalkulator = new KalkulatorCijene();

        // ---------- POMOCNE METODE (samo prave ulazne podatke) ----------

        private static Cart Stavka(double cijena, int? kolicina) =>
            new Cart { Product = new Product { Name = "Ruza", Price = cijena }, ProductQuantity = kolicina };

        private static List<Cart> Korpa(params Cart[] stavke) => stavke.ToList();

        private static Discount Procenat(double iznos, bool iskoristen = false) =>
            new Discount { DiscountType = DiscountType.PercentageOff, DiscountAmount = iznos, IsUsed = iskoristen };

        private static Discount Iznos(double iznos) =>
            new Discount { DiscountType = DiscountType.AmountOff, DiscountAmount = iznos };

        // ---------- STATEMENT COVERAGE ----------

        // Statement coverage: nezadana kolicina, kolicinski popust, dostava i popust u iznosu veci od cijene.
        [TestMethod]
        public void Statement_PopustVeciOdCijene_VracaSamoDostavu()
        {
            double rezultat = _kalkulator.IzracunajUkupnuCijenu(Korpa(Stavka(1, null), Stavka(2, 10)), Iznos(100), out _);
            Assert.AreEqual(5, rezultat, Tolerancija);
        }

        // Statement coverage: popust u procentima (cvor 15). Zajedno s prethodnim testom izvrsava 100% iskaza.
        [TestMethod]
        public void Statement_PopustUProcentima_UmanjujeCijenu()
        {
            double rezultat = _kalkulator.IzracunajUkupnuCijenu(Korpa(Stavka(60, 1)), Procenat(10), out _);
            Assert.AreEqual(54, rezultat, Tolerancija);
        }

        // ---------- BRANCH (DECISION) COVERAGE ----------
        // Dva statement testa vec prolaze vecinu grana; ova dva dodaju preostale F grane.

        // Branch coverage: nema stavki (2-F u prvom prolazu), ukupno nije vece od 0 (9-F), nema koda (12-F).
        [TestMethod]
        public void Branch_PraznaKorpaBezKoda_VracaNulu()
        {
            double rezultat = _kalkulator.IzracunajUkupnuCijenu(Korpa(), null, out _);
            Assert.AreEqual(0, rezultat, Tolerancija);
        }

        // Branch coverage: kod postoji, ali je vec iskoristen (13-F).
        [TestMethod]
        public void Branch_IskoristenKod_NeUmanjujeCijenu()
        {
            double rezultat = _kalkulator.IzracunajUkupnuCijenu(Korpa(Stavka(60, 1)), Procenat(10, iskoristen: true), out _);
            Assert.AreEqual(60, rezultat, Tolerancija);
        }

        // ---------- CONDITION I MCDC COVERAGE ----------

        // Condition i MCDC coverage: uslov (ukupno > 0 && ukupno < 50), cvorovi 9 i 10.
        [TestMethod]
        [DataRow(25.0, 30.0)] // T, T -> dostava se dodaje
        [DataRow(0.0, 0.0)]   // F, - -> prvi uslov sam mijenja ishod
        [DataRow(50.0, 50.0)] // T, F -> drugi uslov sam mijenja ishod (granicna vrijednost)
        public void MCDC_UslovZaDostavu_SvakiUslovMijenjaIshod(double cijena, double ocekivano)
        {
            double rezultat = _kalkulator.IzracunajUkupnuCijenu(Korpa(Stavka(cijena, 1)), null, out _);
            Assert.AreEqual(ocekivano, rezultat, Tolerancija);
        }

        // Condition i MCDC coverage: uslov (popust != null && !popust.IsUsed), slucaj T, T -> popust se primjenjuje.
        [TestMethod]
        public void MCDC_KodPostojiINijeIskoristen_PopustSePrimjenjuje()
        {
            double rezultat = _kalkulator.IzracunajUkupnuCijenu(Korpa(Stavka(80, 1)), Procenat(25), out _);
            Assert.AreEqual(60, rezultat, Tolerancija);
        }

        // Condition i MCDC coverage: isti uslov, slucaj F, - -> prvi uslov sam mijenja ishod.
        [TestMethod]
        public void MCDC_KodNePostoji_PopustSeNePrimjenjuje()
        {
            double rezultat = _kalkulator.IzracunajUkupnuCijenu(Korpa(Stavka(80, 1)), null, out _);
            Assert.AreEqual(80, rezultat, Tolerancija);
        }

        // Condition i MCDC coverage: isti uslov, slucaj T, F -> drugi uslov sam mijenja ishod.
        [TestMethod]
        public void MCDC_KodPostojiAliJeIskoristen_PopustSeNePrimjenjuje()
        {
            double rezultat = _kalkulator.IzracunajUkupnuCijenu(Korpa(Stavka(80, 1)), Procenat(25, iskoristen: true), out _);
            Assert.AreEqual(80, rezultat, Tolerancija);
        }

        // ---------- LOOP COVERAGE ----------

        // Loop coverage: jednostavna petlja (cvor 2). Gornja granica broja stavki ne postoji, pa se testira i veliki broj.
        [TestMethod]
        [DataRow(0, 0.0)]      // petlja se preskace
        [DataRow(1, 60.0)]     // jedan prolaz
        [DataRow(2, 120.0)]    // dva prolaza
        [DataRow(5, 300.0)]    // tipican broj prolaza
        [DataRow(100, 6000.0)] // veliki broj prolaza
        public void Loop_RazlicitBrojStavki_SabiraSveStavke(int brojStavki, double ocekivano)
        {
            List<Cart> stavke = Enumerable.Repeat(Stavka(60, 1), brojStavki).ToList();
            double rezultat = _kalkulator.IzracunajUkupnuCijenu(stavke, null, out _);
            Assert.AreEqual(ocekivano, rezultat, Tolerancija);
        }

        // ---------- DATA FLOW COVERAGE ----------

        // Data flow coverage: varijabla kolicina - definicija na 1 (cvor 4), upotreba u cijeni i pregledu (cvorovi 5 i 8).
        [TestMethod]
        public void DataFlow_KolicinaNijeZadana_KoristiSeJedan()
        {
            _kalkulator.IzracunajUkupnuCijenu(Korpa(Stavka(60, null)), null, out string pregled);
            StringAssert.Contains(pregled, "Ruza x 1 = 60");
        }

        // Data flow coverage: varijabla cijena - definicija (cvor 5), nova definicija (cvor 7), upotreba (cvor 8).
        [TestMethod]
        public void DataFlow_CijenaUmanjenaKolicinskimPopustom_DodajeSeNaUkupno()
        {
            double rezultat = _kalkulator.IzracunajUkupnuCijenu(Korpa(Stavka(20, 10)), null, out _);
            Assert.AreEqual(190, rezultat, Tolerancija);
        }

        // Data flow coverage: varijabla ukupno - definicija u dva prolaza petlje (cvor 8), upotreba u cvorovima 15 i 19.
        [TestMethod]
        public void DataFlow_UkupnoIzPetlje_KoristiSeZaPopust()
        {
            double rezultat = _kalkulator.IzracunajUkupnuCijenu(Korpa(Stavka(30, 1), Stavka(40, 1)), Procenat(10), out _);
            Assert.AreEqual(63, rezultat, Tolerancija);
        }

        // Data flow coverage: varijabla dostava - definicija (cvor 11), upotreba na kraju (cvor 19), popust je ne umanjuje.
        [TestMethod]
        public void DataFlow_DostavaUzPopust_DodajeSeNaKraju()
        {
            double rezultat = _kalkulator.IzracunajUkupnuCijenu(Korpa(Stavka(40, 1)), Procenat(10), out _);
            Assert.AreEqual(41, rezultat, Tolerancija);
        }

        // ---------- PATH COVERAGE (10 nezavisnih putanja, V(G) = 10) ----------

        // Path coverage: P1 = 1-2-9-12-19
        [TestMethod]
        public void Path_P1_PraznaKorpa()
        {
            double rezultat = _kalkulator.IzracunajUkupnuCijenu(Korpa(), null, out _);
            Assert.AreEqual(0, rezultat, Tolerancija);
        }

        // Path coverage: P2 = 1-2-3-5-6-8-2-9-12-19
        [TestMethod]
        public void Path_P2_StavkaSCijenomNula()
        {
            double rezultat = _kalkulator.IzracunajUkupnuCijenu(Korpa(Stavka(0, 1)), null, out _);
            Assert.AreEqual(0, rezultat, Tolerancija);
        }

        // Path coverage: P3 = 1-2-3-5-6-8-2-9-10-12-19
        [TestMethod]
        public void Path_P3_KorpaBezDostaveIKoda()
        {
            double rezultat = _kalkulator.IzracunajUkupnuCijenu(Korpa(Stavka(60, 1)), null, out _);
            Assert.AreEqual(60, rezultat, Tolerancija);
        }

        // Path coverage: P4 = 1-2-3-5-6-7-8-2-9-10-12-19
        [TestMethod]
        public void Path_P4_KolicinskiPopust()
        {
            double rezultat = _kalkulator.IzracunajUkupnuCijenu(Korpa(Stavka(10, 10)), null, out _);
            Assert.AreEqual(95, rezultat, Tolerancija);
        }

        // Path coverage: P5 = 1-2-3-5-6-8-2-9-10-11-12-19
        [TestMethod]
        public void Path_P5_DodajeSeDostava()
        {
            double rezultat = _kalkulator.IzracunajUkupnuCijenu(Korpa(Stavka(20, 1)), null, out _);
            Assert.AreEqual(25, rezultat, Tolerancija);
        }

        // Path coverage: P6 = 1-2-3-5-6-8-2-9-10-12-13-19
        [TestMethod]
        public void Path_P6_KodVecIskoristen()
        {
            double rezultat = _kalkulator.IzracunajUkupnuCijenu(Korpa(Stavka(60, 1)), Procenat(10, iskoristen: true), out _);
            Assert.AreEqual(60, rezultat, Tolerancija);
        }

        // Path coverage: P7 = 1-2-3-5-6-8-2-9-10-12-13-14-15-17-19
        [TestMethod]
        public void Path_P7_PopustUProcentima()
        {
            double rezultat = _kalkulator.IzracunajUkupnuCijenu(Korpa(Stavka(60, 1)), Procenat(10), out _);
            Assert.AreEqual(54, rezultat, Tolerancija);
        }

        // Path coverage: P8 = 1-2-3-5-6-8-2-9-10-12-13-14-16-17-19
        [TestMethod]
        public void Path_P8_PopustUIznosu()
        {
            double rezultat = _kalkulator.IzracunajUkupnuCijenu(Korpa(Stavka(60, 1)), Iznos(10), out _);
            Assert.AreEqual(50, rezultat, Tolerancija);
        }

        // Path coverage: P9 = 1-2-3-5-6-8-2-9-10-12-13-14-16-17-18-19
        [TestMethod]
        public void Path_P9_PopustVeciOdCijene()
        {
            double rezultat = _kalkulator.IzracunajUkupnuCijenu(Korpa(Stavka(60, 1)), Iznos(100), out _);
            Assert.AreEqual(0, rezultat, Tolerancija);
        }

        // Path coverage: P10 = 1-2-3-4-5-6-8-2-9-10-11-12-19
        [TestMethod]
        public void Path_P10_KolicinaNijeZadana()
        {
            double rezultat = _kalkulator.IzracunajUkupnuCijenu(Korpa(Stavka(20, null)), null, out _);
            Assert.AreEqual(25, rezultat, Tolerancija);
        }
    }
}
