using Infoway.ShoeWorld.Models;
using Microsoft.AspNetCore.Mvc;

public class CategoriesController : Controller
{
    private readonly CategoriesService _categoriesService;

    public CategoriesController(CategoriesService categoriesService)
    {
        _categoriesService = categoriesService;
    }

    public async Task<IActionResult> Index()
    {
        List<Category> categories =
            await _categoriesService.GetAllCategoriesAsync();

        return View(categories);
    }
}