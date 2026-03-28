using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;

namespace LuxuryBagShop.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class AuthController : Controller
    {
        private readonly SignInManager<IdentityUser> _signInManager;
        private readonly UserManager<IdentityUser> _userManager;

        public AuthController(
            SignInManager<IdentityUser> signInManager,
            UserManager<IdentityUser> userManager)
        {
            _signInManager = signInManager;
            _userManager = userManager;
        }

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(string email, string password)
        {
            var user = await _userManager.FindByEmailAsync(email);

            if (user == null)
            {
                ViewBag.Error = "Sai tài khoản";
                return View();
            }

            // check role admin
            if (!await _userManager.IsInRoleAsync(user, "Admin"))
            {
                ViewBag.Error = "Không phải tài khoản Admin";
                return View();
            }

            var result = await _signInManager.PasswordSignInAsync(
                email,
                password,
                false,
                false);

            if (result.Succeeded)
            {
                return Redirect("/Admin");
            }

            ViewBag.Error = "Sai mật khẩu";
            return View();
        }

        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return Redirect("/Admin/Login");
        }
    }
}