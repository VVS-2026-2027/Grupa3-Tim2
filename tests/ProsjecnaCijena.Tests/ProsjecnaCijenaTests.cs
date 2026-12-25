using Cvjecara_Latica.Controllers;
using Cvjecara_Latica.Models;

namespace ProsjecnaCijena.Tests
{
    public class ProsjecnaCijenaTests
    {
        // Metoda ne koristi bazu, korisnike ni email, pa zavisnosti nisu potrebne.
        private readonly HomeController _kontroler = new HomeController(null!, null!, null!, null!, null!);

        private static Product P(double cijena, string kategorija = "Rosebox") =>
            new Product { Price = cijena, Category = kategorija };

        // ---------- STATEMENT COVERAGE ----------

        // Statement coverage: opseg cijena, petlje i racunanje prosjeka (cvorovi 4, 8, 17, 21, 24).
        // Lista sadrzi i drugu kategoriju i cijenu van opsega, koje se ne smiju uracunati.
        [Fact]
        public void Statement_OpsegCijena_VracaProsjekOdgovarajucih()
        {
            var proizvodi = new List<Product> { P(10), P(14), P(10, "Valentine"), P(30) };
            Assert.Equal(12, _kontroler.IzracunajProsjecnuCijenu(proizvodi, "rosebox", "5-20"), 6);
        }

        // Statement coverage: tacna cijena i nijedan pogodak (cvorovi 10 i 23).
        // Zajedno s prethodnim testom izvrsava 100% iskaza.
        [Fact]
        public void Statement_TacnaCijenaBezPogodaka_VracaNulu()
        {
            var proizvodi = new List<Product> { P(50) };
            Assert.Equal(0, _kontroler.IzracunajProsjecnuCijenu(proizvodi, "rosebox", "200"), 6);
        }

        // ---------- BRANCH (DECISION) COVERAGE ----------

        // Branch coverage: prvi if je false (cijena nije zadana), nema filtera cijene.
        [Fact]
        public void Branch_CijenaNijeZadana_UzimaSveCijene()
        {
            var proizvodi = new List<Product> { P(10), P(30) };
            Assert.Equal(20, _kontroler.IzracunajProsjecnuCijenu(proizvodi, "rosebox", null), 6);
        }

        // Branch coverage: if za opseg je false (tri dijela umjesto dva), filter cijene se ignorise.
        [Fact]
        public void Branch_OpsegSaTriDijela_IgnoriseFilterCijene()
        {
            var proizvodi = new List<Product> { P(10), P(30) };
            Assert.Equal(20, _kontroler.IzracunajProsjecnuCijenu(proizvodi, "rosebox", "1-2-3"), 6);
        }

        // Branch coverage: else if je false (tekst nije broj), filter cijene se ignorise.
        [Fact]
        public void Branch_CijenaNijeBroj_IgnoriseFilterCijene()
        {
            var proizvodi = new List<Product> { P(10), P(30) };
            Assert.Equal(20, _kontroler.IzracunajProsjecnuCijenu(proizvodi, "rosebox", "abc"), 6);
        }

        // ---------- CONDITION COVERAGE ----------

        // Condition coverage: IsNullOrWhiteSpace(category) je true, sve kategorije se uzimaju.
        [Fact]
        public void Condition_KategorijaNijeZadana_UzimaSveKategorije()
        {
            var proizvodi = new List<Product> { P(10, "Rosebox"), P(20, "Valentine") };
            Assert.Equal(15, _kontroler.IzracunajProsjecnuCijenu(proizvodi, null, "5-20"), 6);
        }

        // Condition coverage: Price >= min je false (cijena 4 je ispod opsega).
        [Fact]
        public void Condition_CijenaIspodMinimuma_NeUzimaSe()
        {
            var proizvodi = new List<Product> { P(4), P(10) };
            Assert.Equal(10, _kontroler.IzracunajProsjecnuCijenu(proizvodi, "rosebox", "5-20"), 6);
        }

        // Condition coverage: Price <= max je false (cijena 21 je iznad opsega).
        [Fact]
        public void Condition_CijenaIznadMaksimuma_NeUzimaSe()
        {
            var proizvodi = new List<Product> { P(10), P(21) };
            Assert.Equal(10, _kontroler.IzracunajProsjecnuCijenu(proizvodi, "rosebox", "5-20"), 6);
        }

        // ---------- MCDC ----------

        // MCDC za: Length == 2 && TryParse(od) && TryParse(do)  -> 3 uslova, 4 testa (N + 1)
        [Theory]
        [InlineData("5-20", 10)]   // MCDC: T T T => true,  opseg vazi, prosjek samo od 10
        [InlineData("5-20-9", 20)] // MCDC: F - - => false, mijenja se samo prvi uslov
        [InlineData("a-20", 20)]   // MCDC: T F - => false, mijenja se samo drugi uslov
        [InlineData("5-b", 20)]    // MCDC: T T F => false, mijenja se samo treci uslov
        public void MCDC_ParsiranjeOpsega(string price, double ocekivano)
        {
            var proizvodi = new List<Product> { P(10), P(30) };
            Assert.Equal(ocekivano, _kontroler.IzracunajProsjecnuCijenu(proizvodi, "rosebox", price), 6);
        }

        // MCDC za: IsNullOrWhiteSpace(category) || kategorije su iste  -> 2 uslova, 3 testa
        [Theory]
        [InlineData(null, 10)]        // MCDC: T - => true
        [InlineData("rosebox", 10)]   // MCDC: F T => true
        [InlineData("valentine", 0)]  // MCDC: F F => false
        public void MCDC_Kategorija(string? category, double ocekivano)
        {
            var proizvodi = new List<Product> { P(10, "Rosebox") };
            Assert.Equal(ocekivano, _kontroler.IzracunajProsjecnuCijenu(proizvodi, category, null), 6);
        }

        // MCDC za: Price >= min && Price <= max  -> 2 uslova, 3 testa (uz granicne vrijednosti)
        [Theory]
        [InlineData(5, 5)]    // MCDC: T T => true, donja granica
        [InlineData(20, 20)]  // MCDC: T T => true, gornja granica
        [InlineData(4.99, 0)] // MCDC: F - => false
        [InlineData(20.01, 0)]// MCDC: T F => false
        public void MCDC_OpsegCijene(double cijena, double ocekivano)
        {
            var proizvodi = new List<Product> { P(cijena) };
            Assert.Equal(ocekivano, _kontroler.IzracunajProsjecnuCijenu(proizvodi, "rosebox", "5-20"), 6);
        }

        // ---------- LOOP COVERAGE ----------

        // Loop coverage, prva petlja (kroz proizvode); n = 100 je pretpostavljeni najveci asortiman.
        [Theory]
        [InlineData(0)]   // Loop: petlja se preskace
        [InlineData(1)]   // Loop: jedan prolaz
        [InlineData(2)]   // Loop: dva prolaza
        [InlineData(50)]  // Loop: m prolaza, m < n
        [InlineData(99)]  // Loop: n - 1 prolaza
        [InlineData(100)] // Loop: n prolaza
        [InlineData(101)] // Loop: n + 1 prolaza
        public void Loop_PrvaPetlja_BrojProizvoda(int brojProizvoda)
        {
            var proizvodi = Enumerable.Range(1, brojProizvoda).Select(i => P(i)).ToList();
            double ocekivano = brojProizvoda == 0 ? 0 : (brojProizvoda + 1) / 2.0; // prosjek 1..n
            Assert.Equal(ocekivano, _kontroler.IzracunajProsjecnuCijenu(proizvodi, null, null), 6);
        }

        // Loop coverage, druga petlja (kroz cijene koje su prosle filter); prva uvijek ima 101 prolaz.
        [Theory]
        [InlineData(0)]   // Loop: petlja se preskace
        [InlineData(1)]   // Loop: jedan prolaz
        [InlineData(2)]   // Loop: dva prolaza
        [InlineData(50)]  // Loop: m prolaza, m < n
        [InlineData(99)]  // Loop: n - 1 prolaza
        [InlineData(100)] // Loop: n prolaza
        [InlineData(101)] // Loop: n + 1 prolaza
        public void Loop_DrugaPetlja_BrojPogodaka(int brojPogodaka)
        {
            var proizvodi = Enumerable.Range(1, 101)
                .Select(i => P(i, i <= brojPogodaka ? "Rosebox" : "Weddings")).ToList();
            double ocekivano = brojPogodaka == 0 ? 0 : (brojPogodaka + 1) / 2.0;
            Assert.Equal(ocekivano, _kontroler.IzracunajProsjecnuCijenu(proizvodi, "rosebox", null), 6);
        }

        // ---------- DATA FLOW COVERAGE ----------

        // Data flow za min i max: svaka definicija mora stici do upotrebe u cvorovima 15 i 16.
        [Theory]
        [InlineData(null, 70)]  // Data flow: definicija u cvoru 1 (0 i MaxValue) -> 15, 16
        [InlineData("5-20", 10)]// Data flow: definicija u cvoru 8 (od, do) -> 15, 16
        [InlineData("200", 200)]// Data flow: definicija u cvoru 10 (tacna) -> 15, 16
        public void DataFlow_MinIMax(string? price, double ocekivano)
        {
            var proizvodi = new List<Product> { P(0), P(10), P(200) };
            Assert.Equal(ocekivano, _kontroler.IzracunajProsjecnuCijenu(proizvodi, null, price), 6);
        }

        // Data flow za suma: 19 -> 21 (prvi prolaz), 21 -> 21 (drugi prolaz), 21 -> 24 (dijeljenje).
        [Fact]
        public void DataFlow_Suma_OdPocetneVrijednostiDoRezultata()
        {
            var proizvodi = new List<Product> { P(10), P(20) };
            Assert.Equal(15, _kontroler.IzracunajProsjecnuCijenu(proizvodi, null, null), 6);
        }

        // ---------- PATH COVERAGE (nezavisni putevi) ----------

        // Path coverage: svaki red je jedan put iz skupa nezavisnih puteva (jedan proizvod, cijena 10).
        [Theory]
        [InlineData(null, null, false, 0)]            // Put 1: bez filtera, prazna lista
        [InlineData(null, null, true, 10)]            // Put 2: bez filtera, jedan pogodak
        [InlineData("rosebox", null, true, 10)]       // Put 3: kategorija odgovara
        [InlineData("valentine", null, true, 0)]      // Put 4: kategorija ne odgovara
        [InlineData(null, "10", true, 10)]            // Put 5: tacna cijena
        [InlineData(null, "abc", true, 10)]           // Put 6: neispravna tacna cijena
        [InlineData(null, "5-20", true, 10)]          // Put 7: ispravan opseg
        [InlineData(null, "5-20-9", true, 10)]        // Put 8: tri dijela
        [InlineData(null, "a-20", true, 10)]          // Put 9: neispravna donja granica
        [InlineData(null, "5-b", true, 10)]           // Put 10: neispravna gornja granica
        [InlineData(null, "11", true, 0)]             // Put 11: cijena ispod minimuma
        [InlineData(null, "9", true, 0)]              // Put 12: cijena iznad maksimuma
        public void Path_NezavisniPutevi(string? category, string? price, bool imaProizvod, double ocekivano)
        {
            var proizvodi = new List<Product>();
            if (imaProizvod) proizvodi.Add(P(10, "Rosebox"));
            Assert.Equal(ocekivano, _kontroler.IzracunajProsjecnuCijenu(proizvodi, category, price), 6);
        }

        // Path coverage, Put 13: dva pogotka, obje petlje prolaze dva puta.
        [Fact]
        public void Path_Put13_DvaPogotka()
        {
            var proizvodi = new List<Product> { P(10), P(20) };
            Assert.Equal(15, _kontroler.IzracunajProsjecnuCijenu(proizvodi, null, null), 6);
        }
    }
}
