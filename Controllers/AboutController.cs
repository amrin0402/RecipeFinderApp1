using Microsoft.AspNetCore.Mvc;

namespace RecipeFinderApp1.Controllers
{
    public class AboutController : Controller
    {
        public IActionResult Index() => View();
    }
}
