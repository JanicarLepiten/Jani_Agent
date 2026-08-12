using Microsoft.AspNetCore.Mvc;

namespace JaniAgent_Website.Controllers
{
    public class PropertyController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
