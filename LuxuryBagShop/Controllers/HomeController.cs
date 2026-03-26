using Microsoft.AspNetCore.Mvc;
using LuxuryBagShop.Data;
using Microsoft.EntityFrameworkCore;

namespace LuxuryBagShop.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            // ===== Banner =====
            ViewBag.Banners = await _context.Banners
                .Where(x => x.IsActive)
                .OrderBy(x => x.SortOrder)
                .ToListAsync();

            // ===== Products newest =====
            var products = await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Brand)
                .OrderByDescending(p => p.Id)
                .Take(8)
                .ToListAsync();

            // ===== Categories =====
            ViewBag.Categories = await _context.Categories
                .ToListAsync();

            // ===== Hot products (auto rotate) =====
            ViewBag.HotProducts = await _context.Products
                .Where(x => x.IsHot)
                .OrderByDescending(x => x.HotOrder)
                .Take(8)
                .ToListAsync();

            return View(products);
        }
    }
}