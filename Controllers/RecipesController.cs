using Microsoft.AspNetCore.Mvc;
using RecipeFinderApp1.Models;
using RecipeFinderApp1.Services;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace RecipeFinderApp1.Controllers
{
    public class RecipesController : Controller
    {
        private readonly MealService _mealService;
        public RecipesController(MealService mealService) => _mealService = mealService;

        public async Task<IActionResult> Search(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
                return View(new List<Meal>());

            var results = await _mealService.SearchMeals(keyword.Trim());
            return View(results);
        }

        public async Task<IActionResult> Details(string id)
        {
            if (string.IsNullOrWhiteSpace(id)) return NotFound();
            var meal = await _mealService.GetMealById(id);
            if (meal == null) return NotFound();
            return View(meal);
        }
    }
}
