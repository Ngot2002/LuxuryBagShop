using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LuxuryBagShop.Data;
using LuxuryBagShop.Models;
using Microsoft.AspNetCore.Authorization;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Processing;

namespace LuxuryBagShop.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class ProductController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ProductController(ApplicationDbContext context)
        {
            _context = context;
        }

        // LIST
        public async Task<IActionResult> Index()
        {
            var products = await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Brand)
                .ToListAsync();

            return View(products);
        }

        // CREATE GET
        public IActionResult Create()
        {
            ViewBag.Categories = _context.Categories.ToList();
            ViewBag.Brands = _context.Brands.ToList();
            return View();
        }

        // CREATE POST
        [HttpPost]
        public async Task<IActionResult> Create(
            Product product,
            IFormFile ImageFile,
            IFormFile ImageFile2,
            IFormFile ImageFile3,
            IFormFile ImageFile4,
            IFormFile ImageFile5,
            IFormFile ImageFile6)
        {
            product.ImageUrl = await SaveImage(ImageFile);
            product.ImageUrl2 = await SaveImage(ImageFile2);
            product.ImageUrl3 = await SaveImage(ImageFile3);
            product.ImageUrl4 = await SaveImage(ImageFile4);
            product.ImageUrl5 = await SaveImage(ImageFile5);
            product.ImageUrl6 = await SaveImage(ImageFile6);

            _context.Add(product);
            await _context.SaveChangesAsync();

            TempData["success"] = "Thêm sản phẩm thành công";

            return RedirectToAction(nameof(Index));

        }

        // EDIT GET
        public IActionResult Edit(int id)
        {
            var product = _context.Products.Find(id);

            ViewBag.Categories = _context.Categories.ToList();
            ViewBag.Brands = _context.Brands.ToList();

            return View(product);
        }

        // EDIT POST
        [HttpPost]
        public async Task<IActionResult> Edit(
           Product product,
           IFormFile ImageFile,
           IFormFile ImageFile2,
           IFormFile ImageFile3,
           IFormFile ImageFile4,
           IFormFile ImageFile5,
           IFormFile ImageFile6,
           bool DeleteImage1,
           bool DeleteImage2,
           bool DeleteImage3,
           bool DeleteImage4,
           bool DeleteImage5,
           bool DeleteImage6)
        {
            var existing = await _context.Products.FindAsync(product.Id);

            if (existing == null) return NotFound();

            existing.Name = product.Name;
            existing.Price = product.Price;
            existing.Stock = product.Stock;
            existing.CategoryId = product.CategoryId;
            existing.BrandId = product.BrandId;
            existing.Description = product.Description;

            // DELETE IMAGE
            if (DeleteImage1) existing.ImageUrl = null;
            if (DeleteImage2) existing.ImageUrl2 = null;
            if (DeleteImage3) existing.ImageUrl3 = null;
            if (DeleteImage4) existing.ImageUrl4 = null;
            if (DeleteImage5) existing.ImageUrl5 = null;
            if (DeleteImage6) existing.ImageUrl6 = null;

            // ADD IMAGE vào slot trống
            async Task AddImage(IFormFile file)
            {
                if (file == null) return;

                var img = await SaveImage(file);

                if (existing.ImageUrl == null) existing.ImageUrl = img;
                else if (existing.ImageUrl2 == null) existing.ImageUrl2 = img;
                else if (existing.ImageUrl3 == null) existing.ImageUrl3 = img;
                else if (existing.ImageUrl4 == null) existing.ImageUrl4 = img;
                else if (existing.ImageUrl5 == null) existing.ImageUrl5 = img;
                else if (existing.ImageUrl6 == null) existing.ImageUrl6 = img;
            }

            await AddImage(ImageFile);
            await AddImage(ImageFile2);
            await AddImage(ImageFile3);
            await AddImage(ImageFile4);
            await AddImage(ImageFile5);
            await AddImage(ImageFile6);

            await _context.SaveChangesAsync();

            TempData["success"] = "Cập nhật sản phẩm thành công";

            return RedirectToAction(nameof(Index));
        }

        // DELETE
        public async Task<IActionResult> Delete(int id)
        {
            var product = await _context.Products.FindAsync(id);

            if (product != null)
            {
                _context.Products.Remove(product);
                await _context.SaveChangesAsync();
                TempData["success"] = "Xóa sản phẩm thành công";
            }

            return RedirectToAction(nameof(Index));
        }

        private async Task<string?> SaveImage(IFormFile file)
        {
            if (file == null) return null;

            var fileName = Guid.NewGuid() + Path.GetExtension(file.FileName);

            var path = Path.Combine(
                Directory.GetCurrentDirectory(),
                "wwwroot/images/products",
                fileName);

            using (var image = await Image.LoadAsync(file.OpenReadStream()))
            {
                image.Mutate(x => x.Resize(new ResizeOptions
                {
                    Size = new Size(800, 800),
                    Mode = ResizeMode.Crop
                }));

                await image.SaveAsync(path);
            }

            return "/images/products/" + fileName;
        }
        // ===== HOT PRODUCTS PAGE =====
        public async Task<IActionResult> Hot()
        {
            var products = await _context.Products
                .OrderByDescending(x => x.IsHot)
                .ThenBy(x => x.HotOrder)
                .ToListAsync();

            return View(products);
        }

        // ===== TOGGLE HOT =====
        [HttpPost]
        public async Task<IActionResult> ToggleHot(int id)
        {
            var product = await _context.Products.FindAsync(id);

            product.IsHot = !product.IsHot;

            if (product.IsHot)
            {
                product.HotOrder = await _context.Products.CountAsync(x => x.IsHot);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Hot));
        }

        // ===== SORT HOT =====
        [HttpPost]
        public async Task<IActionResult> SortHot([FromBody] int[] ids)
        {
            for (int i = 0; i < ids.Length; i++)
            {
                var product = await _context.Products.FindAsync(ids[i]);
                product.HotOrder = i;
            }

            await _context.SaveChangesAsync();
            return Ok();
        }
    }
}