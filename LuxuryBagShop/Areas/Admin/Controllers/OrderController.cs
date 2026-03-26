using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LuxuryBagShop.Data;
using Microsoft.AspNetCore.Authorization;

namespace LuxuryBagShop.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class OrderController : Controller
    {
        private readonly ApplicationDbContext _context;

        public OrderController(ApplicationDbContext context)
        {
            _context = context;
        }

        // LIST ORDERS
        public async Task<IActionResult> Index(
            string? search,
            int? month,
            int? year,
            string? status)
        {
            var orders = _context.Orders.AsQueryable();

            // search
            if (!string.IsNullOrEmpty(search))
            {
                orders = orders.Where(o =>
                    o.CustomerName.Contains(search) ||
                    o.Phone.Contains(search) ||
                    o.Id.ToString().Contains(search));
            }

            // filter month
            if (month.HasValue)
            {
                orders = orders.Where(o => o.OrderDate.Month == month);
            }

            // filter year
            if (year.HasValue)
            {
                orders = orders.Where(o => o.OrderDate.Year == year);
            }

            // filter status
            if (!string.IsNullOrEmpty(status))
            {
                orders = orders.Where(o => o.Status == status);
            }

            var result = await orders
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();

            // ===== STATS =====
            ViewBag.Total = result.Count;
            ViewBag.Pending = result.Count(x => x.Status == "Pending");
            ViewBag.Approved = result.Count(x => x.Status == "Approved");
            ViewBag.Shipping = result.Count(x => x.Status == "Shipping");
            ViewBag.Completed = result.Count(x => x.Status == "Completed");
            ViewBag.Cancelled = result.Count(x => x.Status == "Cancelled");

            ViewBag.Search = search;
            ViewBag.Month = month;
            ViewBag.Year = year;
            ViewBag.Status = status;

            return View(result);
        }

        // ORDER DETAIL
        public async Task<IActionResult> Details(int id)
        {
            var order = await _context.Orders
                .Include(o => o.OrderDetails)
                .ThenInclude(od => od.Product)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (order == null) return NotFound();

            return View(order);
        }

        // APPROVE ORDER
        public async Task<IActionResult> Approve(int id)
        {
            var order = await _context.Orders.FindAsync(id);
            if (order == null) return NotFound();

            order.Status = "Approved";
            await _context.SaveChangesAsync();

            TempData["success"] = "Xác nhận đơn hàng thành công";
            return RedirectToAction("Index");
        }

        // SHIPPING
        public async Task<IActionResult> Shipping(int id)
        {
            var order = await _context.Orders.FindAsync(id);

            order.Status = "Shipping";
            await _context.SaveChangesAsync();

            TempData["success"] = "Đơn hàng đã được vận chuyển";
            return RedirectToAction("Index");
        }

        // COMPLETE
        public async Task<IActionResult> Complete(int id)
        {
            var order = await _context.Orders.FindAsync(id);

            order.Status = "Completed";
            await _context.SaveChangesAsync();

            TempData["success"] = "Đơn hàng đã hoàn thành";
            return RedirectToAction("Index");
        }

        // CANCEL
        public async Task<IActionResult> Cancel(int id)
        {
            var order = await _context.Orders.FindAsync(id);

            order.Status = "Cancelled";
            await _context.SaveChangesAsync();

            TempData["success"] = "Đã huỷ đơn hàng";
            return RedirectToAction("Index");
        }
    }
}