using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LuxuryBagShop.Data;
using Microsoft.AspNetCore.Authorization;
using System.Data;

namespace LuxuryBagShop.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]

    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext _context;

    public DashboardController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(int? year, int? month)
        {
            year ??= DateTime.Now.Year;

            ViewBag.SelectedYear = year;
            ViewBag.SelectedMonth = month;

            ViewBag.Years = Enumerable.Range(2023, 5);

            var orders = _context.Orders.AsQueryable();

            if (month.HasValue)
                orders = orders.Where(x => x.OrderDate.Month == month);

            orders = orders.Where(x => x.OrderDate.Year == year);

            ViewBag.TotalOrders = await orders.CountAsync();
            ViewBag.TotalProducts = await _context.Products.CountAsync();

            ViewBag.Revenue = await orders.SumAsync(x => x.TotalAmount);
            ViewBag.RevenueToday = await _context.Orders
                .Where(x => x.OrderDate.Date == DateTime.Today)
                .SumAsync(x => x.TotalAmount);

            // revenue chart
            ViewBag.Months = Enumerable.Range(1, 12);
            ViewBag.Revenues = Enumerable.Range(1, 12)
                .Select(m => _context.Orders
                    .Where(x => x.OrderDate.Month == m && x.OrderDate.Year == year)
                    .Sum(x => (decimal?)x.TotalAmount) ?? 0);

            // status chart
            ViewBag.StatusLabels = new[]
            {
                "Chờ xác nhận","Đã xác nhận","Đang giao","Hoàn thành","Huỷ"
            };

            ViewBag.StatusData = new[]
            {
                await _context.Orders.CountAsync(x=>x.Status=="Pending"),
                await _context.Orders.CountAsync(x=>x.Status=="Approved"),
                await _context.Orders.CountAsync(x=>x.Status=="Shipping"),
                await _context.Orders.CountAsync(x=>x.Status=="Completed"),
                await _context.Orders.CountAsync(x=>x.Status=="Cancelled")
            };

            // orders by day
            ViewBag.Days = Enumerable.Range(1, 31);
            ViewBag.OrderCounts = Enumerable.Range(1, 31)
                .Select(d => _context.Orders
                    .Where(x => x.OrderDate.Day == d &&
                                x.OrderDate.Month == (month ?? DateTime.Now.Month))
                    .Count());

            return View();
        }
    }

}
