using Microsoft.AspNetCore.Mvc;

namespace DosyaPortali.Controllers
{
    public class AdminController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
