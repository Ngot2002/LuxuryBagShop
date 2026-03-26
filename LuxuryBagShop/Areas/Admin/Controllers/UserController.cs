using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LuxuryBagShop.Data;

namespace LuxuryBagShop.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class UserController : Controller
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly ApplicationDbContext _context;

        public UserController(
            UserManager<IdentityUser> userManager,
            ApplicationDbContext context)
        {
            _userManager = userManager;
            _context = context;
        }

        // ================= LIST =================
        public async Task<IActionResult> Index(string search)
        {
            var usersQuery = _userManager.Users.AsQueryable();

            if (!string.IsNullOrEmpty(search))
            {
                usersQuery = usersQuery.Where(u =>
                    u.Email.Contains(search) ||
                    u.UserName.Contains(search));
            }

            var users = await usersQuery.ToListAsync();

            var list = new List<(IdentityUser user, string role)>();

            foreach (var u in users)
            {
                var roles = await _userManager.GetRolesAsync(u);
                list.Add((u, roles.FirstOrDefault() ?? "User"));
            }

            return View(list);
        }

        // ================= LOCK =================
        public async Task<IActionResult> Lock(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            user.LockoutEnd = DateTime.Now.AddYears(100);
            await _userManager.UpdateAsync(user);
            return RedirectToAction("Index");
        }

        // ================= UNLOCK =================
        public async Task<IActionResult> Unlock(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            user.LockoutEnd = null;
            await _userManager.UpdateAsync(user);
            return RedirectToAction("Index");
        }

        // ================= DELETE =================
        public async Task<IActionResult> Delete(string id)
        {
            var currentUserId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

            var user = await _userManager.FindByIdAsync(id);

            if (user == null)
                return NotFound();

            // không cho xoá chính mình
            if (user.Id == currentUserId)
            {
                TempData["error"] = "Không thể xoá tài khoản đang đăng nhập";
                return RedirectToAction("Index");
            }

            // không cho xoá admin
            var roles = await _userManager.GetRolesAsync(user);
            if (roles.Contains("Admin"))
            {
                TempData["error"] = "Không thể xoá tài khoản Admin";
                return RedirectToAction("Index");
            }

            await _userManager.DeleteAsync(user);

            TempData["success"] = "Đã xoá user thành công";

            return RedirectToAction("Index");
        }

        // ================= MAKE ADMIN =================
        public async Task<IActionResult> MakeAdmin(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            await _userManager.AddToRoleAsync(user, "Admin");
            return RedirectToAction("Index");
        }

        // ================= REMOVE ADMIN =================
        public async Task<IActionResult> RemoveAdmin(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            await _userManager.RemoveFromRoleAsync(user, "Admin");
            return RedirectToAction("Index");
        }

        // ================= USER ORDERS =================
        public async Task<IActionResult> Orders(string id)
        {
            var orders = await _context.Orders
                .Where(o => o.UserId == id)
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();

            return View(orders);
        }
    }
}