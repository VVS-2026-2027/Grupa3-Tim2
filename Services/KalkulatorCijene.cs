using System.Globalization;
using System.Text;
using Cvjecara_Latica.Models;

namespace Cvjecara_Latica.Services
{
    public class KalkulatorCijene
    {
        private const int PodrazumijevanaKolicina = 1;
        private const int MinKolicinaZaPopust = 10;
        private const double KolicinskiPopustProcenat = 5;
        private const double PragZaBesplatnuDostavu = 50;
        private const double CijenaDostave = 5;

        // Korak 0/1: pocetna (baseline) metoda
        public double IzracunajUkupnuCijenu(List<Cart> stavke, Discount? popust, out string pregled)
        {
            double ukupno = 0;
            double dostava = 0;
            pregled = "";

            foreach (var stavka in stavke)
            {
                int kolicina = stavka.ProductQuantity ?? 1;
                double cijena = stavka.Product.Price * kolicina;

                if (kolicina >= 10)
                {
                    cijena -= cijena * 5 / 100;
                }

                ukupno += cijena;
                pregled += $"{stavka.Product.Name} x {kolicina} = {cijena:F2} USD\n";
            }

            if (ukupno > 0 && ukupno < 50)
            {
                dostava = 5;
            }

            if (popust != null && !popust.IsUsed)
            {
                if (popust.DiscountType == DiscountType.PercentageOff)
                {
                    ukupno -= ukupno * popust.DiscountAmount / 100;
                }
                else
                {
                    ukupno -= popust.DiscountAmount;
                }

                if (ukupno < 0)
                {
                    ukupno = 0;
                }
            }

            return ukupno + dostava;
        }

        // Korak 3.1: tuning stringova - StringBuilder umjesto spajanja sa +=
        public double IzracunajUkupnuCijenu1(List<Cart> stavke, Discount? popust, out string pregled)
        {
            double ukupno = 0;
            double dostava = 0;
            var tekst = new StringBuilder();

            foreach (var stavka in stavke)
            {
                int kolicina = stavka.ProductQuantity ?? 1;
                double cijena = stavka.Product.Price * kolicina;

                if (kolicina >= 10)
                {
                    cijena -= cijena * 5 / 100;
                }

                ukupno += cijena;
                tekst.Append($"{stavka.Product.Name} x {kolicina} = {cijena:F2} USD\n");
            }

            if (ukupno > 0 && ukupno < 50)
            {
                dostava = 5;
            }

            if (popust != null && !popust.IsUsed)
            {
                if (popust.DiscountType == DiscountType.PercentageOff)
                {
                    ukupno -= ukupno * popust.DiscountAmount / 100;
                }
                else
                {
                    ukupno -= popust.DiscountAmount;
                }

                if (ukupno < 0)
                {
                    ukupno = 0;
                }
            }

            pregled = tekst.ToString();
            return ukupno + dostava;
        }

        // Korak 3.2: minimiziranje rada unutar petlje - kultura se cita jednom, a proizvod jednom po stavci
        public double IzracunajUkupnuCijenu2(List<Cart> stavke, Discount? popust, out string pregled)
        {
            double ukupno = 0;
            double dostava = 0;
            CultureInfo kultura = CultureInfo.CurrentCulture;
            var tekst = new StringBuilder();

            foreach (var stavka in stavke)
            {
                Product proizvod = stavka.Product;
                int kolicina = stavka.ProductQuantity ?? 1;
                double cijena = proizvod.Price * kolicina;

                if (kolicina >= 10)
                {
                    cijena -= cijena * 5 / 100;
                }

                ukupno += cijena;
                tekst.Append(kultura, $"{proizvod.Name} x {kolicina} = {cijena:F2} USD\n");
            }

            if (ukupno > 0 && ukupno < 50)
            {
                dostava = 5;
            }

            if (popust != null && !popust.IsUsed)
            {
                if (popust.DiscountType == DiscountType.PercentageOff)
                {
                    ukupno -= ukupno * popust.DiscountAmount / 100;
                }
                else
                {
                    ukupno -= popust.DiscountAmount;
                }

                if (ukupno < 0)
                {
                    ukupno = 0;
                }
            }

            pregled = tekst.ToString();
            return ukupno + dostava;
        }

        // Korak 3.3: kesiranje - isti StringBuilder se koristi za sve pozive nad istim objektom
        private readonly StringBuilder _tekst = new StringBuilder();

        public double IzracunajUkupnuCijenu3(List<Cart> stavke, Discount? popust, out string pregled)
        {
            double ukupno = 0;
            double dostava = 0;
            CultureInfo kultura = CultureInfo.CurrentCulture;
            _tekst.Clear();

            foreach (var stavka in stavke)
            {
                Product proizvod = stavka.Product;
                int kolicina = stavka.ProductQuantity ?? 1;
                double cijena = proizvod.Price * kolicina;

                if (kolicina >= 10)
                {
                    cijena -= cijena * 5 / 100;
                }

                ukupno += cijena;
                _tekst.Append(kultura, $"{proizvod.Name} x {kolicina} = {cijena:F2} USD\n");
            }

            if (ukupno > 0 && ukupno < 50)
            {
                dostava = 5;
            }

            if (popust != null && !popust.IsUsed)
            {
                if (popust.DiscountType == DiscountType.PercentageOff)
                {
                    ukupno -= ukupno * popust.DiscountAmount / 100;
                }
                else
                {
                    ukupno -= popust.DiscountAmount;
                }

                if (ukupno < 0)
                {
                    ukupno = 0;
                }
            }

            pregled = _tekst.ToString();
            return ukupno + dostava;
        }

        // Korak 4: refaktoring - metoda podijeljena na manje, svaka ima jednu odgovornost
        public double IzracunajUkupnuCijenuRefaktor(List<Cart> stavke, Discount? popust, out string pregled)
        {
            double cijenaStavki = 0;
            CultureInfo kultura = CultureInfo.CurrentCulture;
            _tekst.Clear();

            foreach (Cart stavka in stavke)
            {
                int kolicina = stavka.ProductQuantity ?? PodrazumijevanaKolicina;
                double cijena = IzracunajCijenuStavke(stavka.Product.Price, kolicina);

                cijenaStavki += cijena;
                _tekst.Append(kultura, $"{stavka.Product.Name} x {kolicina} = {cijena:F2} USD\n");
            }

            pregled = _tekst.ToString();
            return PrimijeniPopust(cijenaStavki, popust) + IzracunajDostavu(cijenaStavki);
        }

        private static double IzracunajCijenuStavke(double cijenaProizvoda, int kolicina)
        {
            double cijena = cijenaProizvoda * kolicina;

            if (kolicina < MinKolicinaZaPopust)
            {
                return cijena;
            }

            return cijena - IzracunajProcenat(cijena, KolicinskiPopustProcenat);
        }

        private static double IzracunajDostavu(double cijenaStavki)
        {
            bool placaSeDostava = cijenaStavki > 0 && cijenaStavki < PragZaBesplatnuDostavu;
            return placaSeDostava ? CijenaDostave : 0;
        }

        private static double PrimijeniPopust(double cijenaStavki, Discount? popust)
        {
            if (popust == null || popust.IsUsed)
            {
                return cijenaStavki;
            }

            double umanjenje = popust.DiscountType == DiscountType.PercentageOff
                ? IzracunajProcenat(cijenaStavki, popust.DiscountAmount)
                : popust.DiscountAmount;

            return Math.Max(0, cijenaStavki - umanjenje);
        }

        private static double IzracunajProcenat(double iznos, double procenat)
        {
            return iznos * procenat / 100;
        }
    }
}
