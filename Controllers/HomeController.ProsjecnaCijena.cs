using Cvjecara_Latica.Models;
using Microsoft.AspNetCore.Mvc;

namespace Cvjecara_Latica.Controllers
{
    public partial class HomeController
    {
        //korak 0/1: pocetna (baseline) metoda 
        [NonAction]
        public double IzracunajProsjecnuCijenu(List<Product> proizvodi, string? category, string? price)
        {
            double min = 0;
            double max = double.MaxValue;

            if (!string.IsNullOrWhiteSpace(price))
            {
                if (price.Contains("-"))
                {
                    var range = price.Split('-');
                    if (range.Length == 2 &&
                        int.TryParse(range[0].Trim(), out int od) &&
                        int.TryParse(range[1].Replace("USD", "").Trim(), out int doCijene))
                    {
                        min = od;
                        max = doCijene;
                    }
                }
                else if (int.TryParse(price.Replace("USD", "").Trim(), out int tacna))
                {
                    min = tacna;
                    max = tacna;
                }
            }

            List<double> cijene = new List<double>();
            for (int i = 0; i < proizvodi.Count; i++)
            {
                if (string.IsNullOrWhiteSpace(category) ||
                    proizvodi[i].Category.ToLower() == category.ToLower())
                {
                    if (proizvodi[i].Price >= min && proizvodi[i].Price <= max)
                        cijene.Add(proizvodi[i].Price);
                }
            }

            double suma = 0;
            for (int i = 0; i < cijene.Count; i++)
            {
                suma += cijene[i];
            }

            if (cijene.Count == 0)
                return 0;

            return suma / cijene.Count;
        }


        // KORAK 3.1: Jamming (spajanje petlji) 
        [NonAction]
        public double IzracunajProsjecnuCijenu1(List<Product> proizvodi, string? category, string? price)
        {
            double min = 0;
            double max = double.MaxValue;

            if (!string.IsNullOrWhiteSpace(price))
            {
                if (price.Contains("-"))
                {
                    var range = price.Split('-');
                    if (range.Length == 2 &&
                        int.TryParse(range[0].Trim(), out int od) &&
                        int.TryParse(range[1].Replace("USD", "").Trim(), out int doCijene))
                    {
                        min = od;
                        max = doCijene;
                    }
                }
                else if (int.TryParse(price.Replace("USD", "").Trim(), out int tacna))
                {
                    min = tacna;
                    max = tacna;
                }
            }

            double suma = 0;
            int broj = 0;
            for (int i = 0; i < proizvodi.Count; i++)
            {
                if (string.IsNullOrWhiteSpace(category) ||
                    proizvodi[i].Category.ToLower() == category.ToLower())
                {
                    if (proizvodi[i].Price >= min && proizvodi[i].Price <= max)
                    {
                        suma += proizvodi[i].Price;
                        broj++;
                    }
                }
            }

            if (broj == 0)
                return 0;

            return suma / broj;
        }


        // KORAK 3.2: Minimiziranje rada unutar petlje
        [NonAction]
        public double IzracunajProsjecnuCijenu2(List<Product> proizvodi, string? category, string? price)
        {
            double min = 0;
            double max = double.MaxValue;

            if (!string.IsNullOrWhiteSpace(price))
            {
                if (price.Contains("-"))
                {
                    var range = price.Split('-');
                    if (range.Length == 2 &&
                        int.TryParse(range[0].Trim(), out int od) &&
                        int.TryParse(range[1].Replace("USD", "").Trim(), out int doCijene))
                    {
                        min = od;
                        max = doCijene;
                    }
                }
                else if (int.TryParse(price.Replace("USD", "").Trim(), out int tacna))
                {
                    min = tacna;
                    max = tacna;
                }
            }

            bool sveKategorije = string.IsNullOrWhiteSpace(category);
            string trazenaKategorija = (category ?? "").ToLower();

            double suma = 0;
            int broj = 0;
            for (int i = 0; i < proizvodi.Count; i++)
            {
                Product proizvod = proizvodi[i];
                if (sveKategorije || proizvod.Category.ToLower() == trazenaKategorija)
                {
                    double cijena = proizvod.Price;
                    if (cijena >= min && cijena <= max)
                    {
                        suma += cijena;
                        broj++;
                    }
                }
            }

            if (broj == 0)
                return 0;

            return suma / broj;
        }


        // KORAK 3.3: Tuning stringova (Compare umjesto ToLower)
        [NonAction]
        public double IzracunajProsjecnuCijenu3(List<Product> proizvodi, string? category, string? price)
        {
            double min = 0;
            double max = double.MaxValue;

            if (!string.IsNullOrWhiteSpace(price))
            {
                if (price.Contains("-"))
                {
                    var range = price.Split('-');
                    if (range.Length == 2 &&
                        int.TryParse(range[0].Trim(), out int od) &&
                        int.TryParse(range[1].Replace("USD", "").Trim(), out int doCijene))
                    {
                        min = od;
                        max = doCijene;
                    }
                }
                else if (int.TryParse(price.Replace("USD", "").Trim(), out int tacna))
                {
                    min = tacna;
                    max = tacna;
                }
            }

            bool sveKategorije = string.IsNullOrWhiteSpace(category);

            double suma = 0;
            int broj = 0;
            for (int i = 0; i < proizvodi.Count; i++)
            {
                Product proizvod = proizvodi[i];
                if (sveKategorije ||
                    string.Compare(proizvod.Category, category, StringComparison.OrdinalIgnoreCase) == 0)
                {
                    double cijena = proizvod.Price;
                    if (cijena >= min && cijena <= max)
                    {
                        suma += cijena;
                        broj++;
                    }
                }
            }

            if (broj == 0)
                return 0;

            return suma / broj;
        }


        // KORAK 4: Refaktoring
        private const char SeparatorOpsega = '-';
        private const string OznakaValute = "USD";
        private const double NajmanjaCijena = 0;
        private const double NajvecaCijena = double.MaxValue;

        [NonAction]
        public double IzracunajProsjecnuCijenuRefaktor(List<Product> proizvodi, string? category, string? price)
        {
            var (min, max) = OdrediOpsegCijena(price);
            double suma = 0;
            int broj = 0;

            foreach (Product proizvod in proizvodi)
            {
                if (OdgovaraFilteru(proizvod, category, min, max))
                {
                    suma += proizvod.Price;
                    broj++;
                }
            }

            return broj == 0 ? 0 : suma / broj;
        }

        private static (double Min, double Max) OdrediOpsegCijena(string? price)
        {
            if (string.IsNullOrWhiteSpace(price))
                return (NajmanjaCijena, NajvecaCijena);

            string[] granice = price.Split(SeparatorOpsega);

            if (granice.Length == 1 && PokusajProcitatiCijenu(granice[0], out int tacna))
                return (tacna, tacna);

            if (granice.Length == 2 &&
                int.TryParse(granice[0].Trim(), out int min) &&
                PokusajProcitatiCijenu(granice[1], out int max))
                return (min, max);

            return (NajmanjaCijena, NajvecaCijena);
        }

        private static bool PokusajProcitatiCijenu(string tekst, out int cijena)
        {
            return int.TryParse(tekst.Replace(OznakaValute, "").Trim(), out cijena);
        }

        private static bool OdgovaraFilteru(Product proizvod, string? category, double min, double max)
        {
            return JeTrazenaKategorija(proizvod, category) && proizvod.Price >= min && proizvod.Price <= max;
        }

        private static bool JeTrazenaKategorija(Product proizvod, string? category)
        {
            return string.IsNullOrWhiteSpace(category) ||
                   string.Compare(proizvod.Category, category, StringComparison.OrdinalIgnoreCase) == 0;
        }
    }
}