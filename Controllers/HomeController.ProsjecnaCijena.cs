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
    }
}