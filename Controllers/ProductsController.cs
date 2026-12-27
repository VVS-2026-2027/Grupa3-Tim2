using Cvjecara_Latica.Data;
using Cvjecara_Latica.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Cvjecara_Latica.Controllers
{
    [Authorize]
    public class ProductsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ProductsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Products
        [AllowAnonymous]
        public async Task<IActionResult> Index()
        {
            var proizvodi = await _context.Products.ToListAsync();
            if (User.IsInRole("Administrator"))
                ViewData["VrijednostZaliha"] = VrijednostZalihaRefaktorisano(proizvodi);
            return View(proizvodi);
        }

        [NonAction]
        public static decimal VrijednostZaliha(IReadOnlyList<Product?>? proizvodi)
        {
            if (proizvodi is null)
                return 0m;

            var iznosi = new List<decimal>();
            for (int i = 0; i < proizvodi.Count; i++)
            {
                var proizvod = proizvodi[i];
                if (proizvod is null)
                    continue;
                if (proizvod.Stock <= 0 || proizvod.Stock > 1000)
                    continue;
                if (!double.IsFinite(proizvod.Price) || proizvod.Price < 0.01 || proizvod.Price > 10000)
                    continue;

                iznosi.Add((decimal)proizvod.Price * proizvod.Stock);
            }
            return decimal.Round(iznosi.Sum(), 2, MidpointRounding.AwayFromZero);
        }

        [NonAction]
        public static decimal VrijednostZaliha1(IReadOnlyList<Product?>? proizvodi)
        {
            if (proizvodi is null)
                return 0m;

            int broj = proizvodi.Count;
            var iznosi = new List<decimal>();
            for (int i = 0; i < broj; i++)
            {
                var proizvod = proizvodi[i];
                if (proizvod is null)
                    continue;
                if (proizvod.Stock <= 0 || proizvod.Stock > 1000)
                    continue;
                if (!double.IsFinite(proizvod.Price) || proizvod.Price < 0.01 || proizvod.Price > 10000)
                    continue;

                iznosi.Add((decimal)proizvod.Price * proizvod.Stock);
            }
            return decimal.Round(iznosi.Sum(), 2, MidpointRounding.AwayFromZero);
        }

        [NonAction]
        public static decimal VrijednostZaliha2(IReadOnlyList<Product?>? proizvodi)
        {
            if (proizvodi is null)
                return 0m;

            int broj = proizvodi.Count;
            var iznosi = new List<decimal>(broj);
            for (int i = 0; i < broj; i++)
            {
                var proizvod = proizvodi[i];
                if (proizvod is null)
                    continue;
                if (proizvod.Stock <= 0 || proizvod.Stock > 1000)
                    continue;
                if (!double.IsFinite(proizvod.Price) || proizvod.Price < 0.01 || proizvod.Price > 10000)
                    continue;

                iznosi.Add((decimal)proizvod.Price * proizvod.Stock);
            }
            return decimal.Round(iznosi.Sum(), 2, MidpointRounding.AwayFromZero);
        }

        [NonAction]
        public static decimal VrijednostZaliha3(IReadOnlyList<Product?>? proizvodi)
        {
            if (proizvodi is null)
                return 0m;

            int broj = proizvodi.Count;
            decimal ukupno = 0m;
            for (int i = 0; i < broj; i++)
            {
                var proizvod = proizvodi[i];
                if (proizvod is null)
                    continue;
                if (proizvod.Stock <= 0 || proizvod.Stock > 1000)
                    continue;
                if (!double.IsFinite(proizvod.Price) || proizvod.Price < 0.01 || proizvod.Price > 10000)
                    continue;

                ukupno += (decimal)proizvod.Price * proizvod.Stock;
            }
            return decimal.Round(ukupno, 2, MidpointRounding.AwayFromZero);
        }

        [NonAction]
        public static decimal VrijednostZalihaRefaktorisano(IReadOnlyList<Product?>? proizvodi)
        {
            if (proizvodi is null)
                return 0m;

            decimal ukupno = 0m;
            int brojProizvoda = proizvodi.Count;
            for (int i = 0; i < brojProizvoda; i++)
            {
                var proizvod = proizvodi[i];
                if (proizvod is not null && IspravnaStavka(proizvod))
                    ukupno += (decimal)proizvod.Price * proizvod.Stock;
            }
            return decimal.Round(ukupno, 2, MidpointRounding.AwayFromZero);
        }

        private static bool IspravnaStavka(Product proizvod)
        {
            const int maksimalnaKolicina = 1000;
            const double minimalnaCijena = 0.01;
            const double maksimalnaCijena = 10000;
            return proizvod.Stock is > 0 and <= maksimalnaKolicina
                && proizvod.Price is >= minimalnaCijena and <= maksimalnaCijena;
        }

        // GET: Products/Details/5
        [AllowAnonymous]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var product = await _context.Products
                .FirstOrDefaultAsync(m => m.ProductID == id);
            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }

        // GET: Products/Create
        [Authorize(Roles = "Administrator")]
        public IActionResult Create()
        {
            return View();
        }

        // POST: Products/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.

        [Authorize(Roles = "Administrator")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ProductID,Name,ImageUrl,Price,FlowerType,Stock,Category,Description,productType")] Product product)
        {
            if (ModelState.IsValid)
            {
                _context.Add(product);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(product);
        }

        // GET: Products/Edit/5
        [Authorize(Roles = "Administrator")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var product = await _context.Products.FindAsync(id);
            if (product == null)
            {
                return NotFound();
            }
            return View(product);
        }

        // POST: Products/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [Authorize(Roles = "Administrator")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ProductID,Name,ImageUrl,Price,FlowerType,Stock,Category,Description,productType")] Product product)
        {
            if (id != product.ProductID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(product);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ProductExists(product.ProductID))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(product);
        }

        // GET: Products/Delete/5
        [Authorize(Roles = "Administrator")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var product = await _context.Products
                .FirstOrDefaultAsync(m => m.ProductID == id);
            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }

        // POST: Products/Delete/5
        [Authorize(Roles = "Administrator")]
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product != null)
            {
                _context.Products.Remove(product);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ProductExists(int id)
        {
            return _context.Products.Any(e => e.ProductID == id);
        }
    }
}
