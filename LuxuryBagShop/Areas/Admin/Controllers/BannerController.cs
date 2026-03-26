using LuxuryBagShop.Data;
using LuxuryBagShop.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LuxuryBagShop.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class BannerController : Controller
    {
        private readonly ApplicationDbContext _context;

        public BannerController(ApplicationDbContext context)
        {
            _context = context;
        }

        // LIST
        public async Task<IActionResult> Index()
        {
            var banners = await _context.Banners
                .OrderBy(x => x.SortOrder)
                .ToListAsync();

            return View(banners);
        }

        // DRAG DROP SORT
        [HttpPost]
        public async Task<IActionResult> Sort([FromBody] int[] ids)
        {
            for (int i = 0; i < ids.Length; i++)
            {
                var banner = await _context.Banners.FindAsync(ids[i]);

                if (banner != null)
                    banner.SortOrder = i;
            }

            await _context.SaveChangesAsync();

            return Ok();
        }

        // CREATE GET
        public IActionResult Create()
        {
            return View();
        }

        // CREATE POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            SiteBanner banner,
            IFormFile ImageFile,
            IFormFile MobileImageFile)
        {
            // desktop banner
            if (ImageFile != null)
            {
                var fileName = Guid.NewGuid() + Path.GetExtension(ImageFile.FileName);

                var path = Path.Combine(
                    Directory.GetCurrentDirectory(),
                    "wwwroot/images/banner",
                    fileName);

                using var stream = new FileStream(path, FileMode.Create);
                await ImageFile.CopyToAsync(stream);

                banner.ImageUrl = "/images/banner/" + fileName;
            }

            // mobile banner
            if (MobileImageFile != null)
            {
                var fileName = Guid.NewGuid() + Path.GetExtension(MobileImageFile.FileName);

                var path = Path.Combine(
                    Directory.GetCurrentDirectory(),
                    "wwwroot/images/banner",
                    fileName);

                using var stream = new FileStream(path, FileMode.Create);
                await MobileImageFile.CopyToAsync(stream);

                banner.MobileImageUrl = "/images/banner/" + fileName;
            }

            banner.IsActive = true;

            _context.Banners.Add(banner);
            await _context.SaveChangesAsync();

            TempData["success"] = "Thêm banner thành công";

            return RedirectToAction(nameof(Index));
        }
        // GET EDIT
        public async Task<IActionResult> Edit(int id)
        {
            var banner = await _context.Banners.FindAsync(id);
            return View(banner);
        }

        // POST EDIT
        [HttpPost]
        public async Task<IActionResult> Edit(
            SiteBanner banner,
            IFormFile ImageFile,
            IFormFile MobileImageFile)
        {
            var existing = await _context.Banners.FindAsync(banner.Id);

            if (existing == null) return NotFound();

            existing.Title = banner.Title;
            existing.Link = banner.Link;
            existing.SaleEnd = banner.SaleEnd;

            if (ImageFile != null)
            {
                var file = Guid.NewGuid() + Path.GetExtension(ImageFile.FileName);
                var path = Path.Combine("wwwroot/images/banner", file);

                using var stream = new FileStream(path, FileMode.Create);
                await ImageFile.CopyToAsync(stream);

                existing.ImageUrl = "/images/banner/" + file;
            }

            if (MobileImageFile != null)
            {
                var file = Guid.NewGuid() + Path.GetExtension(MobileImageFile.FileName);
                var path = Path.Combine("wwwroot/images/banner", file);

                using var stream = new FileStream(path, FileMode.Create);
                await MobileImageFile.CopyToAsync(stream);

                existing.MobileImageUrl = "/images/banner/" + file;
            }

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // DELETE
        public async Task<IActionResult> Delete(int id)
        {
            var banner = await _context.Banners.FindAsync(id);

            if (banner != null)
            {
                _context.Banners.Remove(banner);
                await _context.SaveChangesAsync();
            }

            TempData["success"] = "Xoá banner thành công";

            return RedirectToAction(nameof(Index));
        }
    }
}