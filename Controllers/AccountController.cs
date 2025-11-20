using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Tradux.Controllers
{
    //[AllowAnonymous]
    public class AccountController : Controller
    {
        public IActionResult Login() => View();
        public IActionResult Register() => View();
        public IActionResult Logout() => RedirectToAction("Index", "Home");
    }
}
