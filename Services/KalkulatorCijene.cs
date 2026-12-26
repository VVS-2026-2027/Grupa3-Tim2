using System.Text;
using Cvjecara_Latica.Models;

namespace Cvjecara_Latica.Services
{
    public class KalkulatorCijene
    {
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

    }
}
