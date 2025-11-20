using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Tradux.Controllers
{
    //[Authorize]
    public class DocumentController : Controller
    {
        public IActionResult Upload() => View();
        public IActionResult SelectLanguages() => View();
        public IActionResult Payment() => View();
        public IActionResult Receipt() => View();
        public IActionResult Status() => View();
    }
}
