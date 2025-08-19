using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Ecommerce.Web.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index() => View();

        [Authorize]
        public IActionResult Dashboard() => View();

        [Authorize(Roles = "Admin")]
        public IActionResult AdminOnly() => Content("Admin area");
    }
}
