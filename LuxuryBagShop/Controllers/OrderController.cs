using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using LuxuryBagShop.Data;
using LuxuryBagShop.Models;

namespace LuxuryBagShop.Controllers
{
    [Authorize]
    public class OrderController : Controller
    {
        private readonly ApplicationDbContext _context;

        public OrderController(ApplicationDbContext context)
        {
            _context = context;
        }

        // LIST ORDER
        public async Task<IActionResult> Index(string? search)
        {
            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

            var orders = _context.Orders
                .Where(o => o.UserId == userId)
                .AsQueryable();

            // 🔍 SEARCH
            if (!string.IsNullOrEmpty(search))
            {
                orders = orders.Where(o =>
                    o.CustomerName.Contains(search) ||
                    o.Phone.Contains(search) ||
                    o.Id.ToString().Contains(search));
            }

            orders = orders.OrderByDescending(o => o.OrderDate);

            return View(await orders.ToListAsync());
        }

        // DETAIL
        public async Task<IActionResult> Details(int id)
        {
            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

            var order = await _context.Orders
                .Include(o => o.OrderDetails)
                .ThenInclude(d => d.Product)
                .FirstOrDefaultAsync(o => o.Id == id && o.UserId == userId);

            if (order == null) return NotFound();

            return View(order);
        }

        // ================= EDIT GET =================
        public async Task<IActionResult> Edit(int id)
        {
            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

            var order = await _context.Orders
                .FirstOrDefaultAsync(o => o.Id == id && o.UserId == userId);

            if (order == null) return NotFound();

            // CHẶN KHÔNG CHO SỬA
            if (order.Status != "Pending" &&
                order.Status != "Approved")
            {
                TempData["error"] = "Đơn hàng này không thể chỉnh sửa";
                return RedirectToAction("Details", new { id });
            }

            return View(order);
        }


        // ================= EDIT POST =================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Order model)
        {
            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

            var order = await _context.Orders
                .FirstOrDefaultAsync(o => o.Id == model.Id && o.UserId == userId);

            if (order == null) return NotFound();

            // CHẶN
            if (order.Status != "Pending" &&
                order.Status != "Approved")
            {
                TempData["error"] = "Đơn hàng đã xử lý, không thể sửa";
                return RedirectToAction("Details", new { id = model.Id });
            }

            order.CustomerName = model.CustomerName;
            order.Phone = model.Phone;
            order.Address = model.Address;

            await _context.SaveChangesAsync();

            TempData["success"] = "Cập nhật thông tin đơn hàng thành công";

            return RedirectToAction("Details", new { id = model.Id });
        }
//Huydonhang
        public async Task<IActionResult> Cancel(int id)
        {
            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

            var order = await _context.Orders
                .FirstOrDefaultAsync(o => o.Id == id && o.UserId == userId);

            if (order == null) return NotFound();

            // CHẶN
            if (order.Status != "Pending" &&
                order.Status != "Approved")
            {
                TempData["error"] = "Không thể huỷ đơn hàng này";
                return RedirectToAction("Index");
            }

            order.Status = "Cancelled";

            await _context.SaveChangesAsync();

            TempData["success"] = "Huỷ đơn hàng thành công";

            return RedirectToAction("Index");
        }
    }
}