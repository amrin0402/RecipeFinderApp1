using Microsoft.AspNetCore.Mvc;
using RecipeFinderApp1.Services;
using System.Threading.Tasks;

namespace RecipeFinderApp1.Controllers
{
    public class HomeController : Controller
    {
        private readonly MealService _mealService;
        public HomeController(MealService mealService) => _mealService = mealService;

        public IActionResult Index() => View();

        public async Task<IActionResult> Random()
        {
            var meal = await _mealService.GetRandomMeal();
            if (meal == null)
            {
                TempData["Error"] = "Could not fetch a random recipe right now.";
                return RedirectToAction("Index");
            }
            return RedirectToAction("Details", "Recipes", new { id = meal.IdMeal });
        }
    }
}
