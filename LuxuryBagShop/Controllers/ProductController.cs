using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LuxuryBagShop.Data;
using LuxuryBagShop.Helpers;

public class ProductController : Controller
{
    private readonly ApplicationDbContext _context;

    public ProductController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Details(int id)
    {
        var product = await _context.Products
            .Include(p => p.Category)
            .Include(p => p.Brand)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (product == null)
        {
            return NotFound();
        }

        return View(product);
    }

    public async Task<IActionResult> Index(string? search, int? categoryId, int page = 1)
    {
        int pageSize = 8;

        var products = await _context.Products
            .Include(p => p.Category)
            .Include(p => p.Brand)
            .ToListAsync();

        // SEARCH (tên + id + brand + category + không dấu)
        if (!string.IsNullOrEmpty(search))
        {
            var keyword = StringHelper.RemoveVietnameseTone(search);

            products = products.Where(p =>
                StringHelper.RemoveVietnameseTone(p.Name).Contains(keyword) ||
                p.Id.ToString().Contains(keyword) ||
                StringHelper.RemoveVietnameseTone(p.Brand?.Name ?? "").Contains(keyword) ||
                StringHelper.RemoveVietnameseTone(p.Category?.Name ?? "").Contains(keyword)
            ).ToList();
        }

        // FILTER CATEGORY
        if (categoryId.HasValue)
        {
            products = products
                .Where(p => p.CategoryId == categoryId)
                .ToList();
        }

        int totalItems = products.Count();

        var items = products
            .OrderByDescending(p => p.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        ViewBag.Categories = await _context.Categories.ToListAsync();
        ViewBag.CurrentPage = page;
        ViewBag.TotalPages = (int)Math.Ceiling((double)totalItems / pageSize);
        ViewBag.Search = search;
        ViewBag.CategoryId = categoryId;

        return View(items);
    }
}