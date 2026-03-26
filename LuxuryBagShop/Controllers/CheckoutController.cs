using Microsoft.AspNetCore.Mvc;
using LuxuryBagShop.Data;
using LuxuryBagShop.Models;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace LuxuryBagShop.Controllers
{
    public class CheckoutController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CheckoutController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET
        public IActionResult Index()
        {
            return View();
        }

        // POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(Order model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            // lấy cart từ DB
            var cart = await _context.Carts
                .Include(x => x.Product)
                .Where(x => x.UserId == userId)
                .ToListAsync();

            if (!cart.Any())
            {
                return RedirectToAction("Index", "Cart");
            }

            // tạo order
            var order = new Order
            {
                CustomerName = model.CustomerName,
                Phone = model.Phone,
                Address = model.Address,
                OrderDate = DateTime.Now,
                Status = "Pending",
                UserId = userId,
                TotalAmount = 0
            };

            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            decimal total = 0;

            // tạo order detail
            foreach (var item in cart)
            {
                var detail = new OrderDetail
                {
                    OrderId = order.Id,
                    ProductId = item.ProductId,
                    Price = item.Product.Price,
                    Quantity = item.Quantity
                };

                total += item.Product.Price * item.Quantity;

                _context.OrderDetails.Add(detail);
            }

            order.TotalAmount = total;

            // xóa cart
            _context.Carts.RemoveRange(cart);

            await _context.SaveChangesAsync();

            TempData["success"] = "Đặt hàng thành công! Chúng tôi sẽ sớm xác nhận đơn hàng của bạn.";

            return RedirectToAction("Index", "Order");
        }
    }
}