using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Tradux.Controllers
{
    //[Authorize]
    public class ProfileController : Controller
    {
        public IActionResult Index() => View();
    }
}
