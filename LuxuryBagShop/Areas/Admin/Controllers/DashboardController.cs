using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LuxuryBagShop.Data;

namespace LuxuryBagShop.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext _context;

    public DashboardController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            // Total products
            ViewBag.TotalProducts = _context.Products.Count();

            // Total orders
            ViewBag.TotalOrders = _context.Orders.Count();

            // Total revenue
            ViewBag.Revenue = _context.OrderDetails
                .Sum(o => o.Price * o.Quantity);

            // Revenue today
            ViewBag.RevenueToday = _context.Orders
                .Where(o => o.OrderDate.Date == DateTime.Today)
                .Sum(o => o.TotalAmount);

            // Revenue by month
            var revenueByMonth = _context.Orders
                .GroupBy(o => o.OrderDate.Month)
                .Select(g => new
                {
                    Month = g.Key,
                    Revenue = g.Sum(x => x.TotalAmount)
                })
                .OrderBy(x => x.Month)
                .ToList();

            ViewBag.Months = revenueByMonth.Select(x => x.Month).ToList();
            ViewBag.Revenues = revenueByMonth.Select(x => x.Revenue).ToList();

            // Top selling products
            var topProducts = _context.OrderDetails
                .Include(o => o.Product)
                .GroupBy(o => o.Product.Name)
                .Select(g => new
                {
                    ProductName = g.Key,
                    Quantity = g.Sum(x => x.Quantity)
                })
                .OrderByDescending(x => x.Quantity)
                .Take(5)
                .ToList();

            ViewBag.TopProducts = topProducts;

            return View();
        }
    }

}
