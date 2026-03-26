using LuxuryBagShop.Data;
using LuxuryBagShop.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace LuxuryBagShop.Controllers
{
    public class CartController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CartController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var cart = _context.Carts
                .Include(x => x.Product)
                .Where(x => x.UserId == userId)
                .Select(x => new CartItem
                {
                    ProductId = x.ProductId,
                    Name = x.Product.Name,
                    Price = x.Product.Price,
                    ImageUrl = x.Product.ImageUrl,
                    Quantity = x.Quantity
                }).ToList();

            return View(cart);
        }

        [HttpGet]
        [Route("Cart/AddToCart/{id}")]
        public IActionResult AddToCart(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var cart = _context.Carts
                .FirstOrDefault(x => x.ProductId == id && x.UserId == userId);

            if (cart == null)
            {
                _context.Carts.Add(new Cart
                {
                    ProductId = id,
                    UserId = userId,
                    Quantity = 1
                });
            }
            else
            {
                cart.Quantity++;
            }

            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        public IActionResult Remove(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var cart = _context.Carts
                .FirstOrDefault(x => x.ProductId == id && x.UserId == userId);

            if (cart != null)
            {
                _context.Carts.Remove(cart);
                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }
        public IActionResult Update(int id, int qty)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var cart = _context.Carts
                .FirstOrDefault(x => x.ProductId == id && x.UserId == userId);

            if (cart != null)
            {
                cart.Quantity = qty;
                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }
    }
}