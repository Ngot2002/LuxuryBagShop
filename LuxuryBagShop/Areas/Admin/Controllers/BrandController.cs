using Microsoft.AspNetCore.Mvc;
using LuxuryBagShop.Data;
using LuxuryBagShop.Models;

namespace LuxuryBagShop.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class BrandController : Controller
    {
        private readonly ApplicationDbContext _context;

    public BrandController(ApplicationDbContext context)
        {
            _context = context;
        }

        // LIST
        public IActionResult Index()
        {
            var brands = _context.Brands.ToList();
            return View(brands);
        }

        // CREATE
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Brand brand)
        {
            if (ModelState.IsValid)
            {
                _context.Brands.Add(brand);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            TempData["success"] = "Brand added successfully";
            return View(brand);
        }

        // EDIT
        public IActionResult Edit(int id)
        {
            var brand = _context.Brands.Find(id);

            if (brand == null)
            {
                return NotFound();
            }

            return View(brand);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Brand brand)
        {
            if (ModelState.IsValid)
            {
                _context.Brands.Update(brand);
                _context.SaveChanges();
                TempData["success"] = "Brand up successfully";

                return RedirectToAction("Index");
            }

            return View(brand);
        }

        // DELETE
        public async Task<IActionResult> Delete(int id)
        {
            var brand = await _context.Brands.FindAsync(id);

            if (brand == null)
            {
                return NotFound();
            }

            bool isUsed = _context.Products.Any(p => p.BrandId == id);

            if (isUsed)
            {
                TempData["error"] = "Cannot delete brand because products are using it";
                return RedirectToAction("Index");
            }

            _context.Brands.Remove(brand);
            await _context.SaveChangesAsync();

            TempData["success"] = "Brand deleted successfully";

            return RedirectToAction("Index");
        }

    }

}
