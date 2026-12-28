using Infoway.ShoeWorld.UI.Services;
using Microsoft.AspNetCore.Mvc;

namespace Infoway.ShoeWorld.UI.Controllers
{
    public class CategoryController : Controller
    {
        private readonly CategoriesService _categoriesService;
        public CategoryController(CategoriesService categoriesService)
        {
            _categoriesService = categoriesService;
        }
        public async Task<IActionResult> Index()
        {
            ViewData["PageTitle"] = "Welcome to Categories List";
            var categories = await _categoriesService.GetAllCategoriesAsync();
            return View(categories);
        }
    }
}
