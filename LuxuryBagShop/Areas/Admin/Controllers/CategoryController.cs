using Microsoft.AspNetCore.Mvc;
using LuxuryBagShop.Data;
using LuxuryBagShop.Models;
using Microsoft.AspNetCore.Authorization;
using System.Data;

namespace LuxuryBagShop.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]

    public class CategoryController : Controller
    {
        private readonly ApplicationDbContext _context;

    public CategoryController(ApplicationDbContext context)
        {
            _context = context;
        }

        // LIST
        public IActionResult Index()
        {
            var categories = _context.Categories.ToList();
            return View(categories);
        }

        // CREATE
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Category category)
        {
            if (ModelState.IsValid)
            {
                _context.Categories.Add(category);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            TempData["success"] = "Thêm phân loại thành công";
            return View(category);
        }

        // EDIT GET
        public IActionResult Edit(int id)
        {
            var category = _context.Categories.Find(id);

            if (category == null)
            {
                return NotFound();
            }

            return View(category);
        }

        // EDIT POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Category category)
        {
            if (ModelState.IsValid)
            {
                _context.Categories.Update(category);
                _context.SaveChanges();

                return RedirectToAction("Index");
            }
            TempData["success"] = "Cập nhật thương hiệu thành công";
            return View(category);
        }

        // DELETE
        public async Task<IActionResult> Delete(int id)
        {
            var category = await _context.Categories.FindAsync(id);

            if (category == null)
                return NotFound();

            bool isUsed = _context.Products.Any(p => p.CategoryId == id);

            if (isUsed)
            {
                TempData["error"] = "Không thể xoá vì đã có sản phầm dùng phân loại này này";
                return RedirectToAction("Index");
            }

            _context.Categories.Remove(category);
            await _context.SaveChangesAsync();

            TempData["success"] = "xoá phân loại thành công";

            return RedirectToAction("Index");
        }
    }

}
