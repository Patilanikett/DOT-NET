using Infoway.ShoeWorld.UI.Services;
using Infoway.ShoeWorld.UI1.Models;
using Microsoft.AspNetCore.Mvc;
namespace Infoway.ShoeWorld.UI.Controllers;
public class CategoryController : Controller
{
    private readonly CategoriesService service;
    public CategoryController(CategoriesService service) => this.service=service;
    public async Task<IActionResult> Index() => View(await service.GetAllCategoriesAsync());
    public IActionResult Create() => View(new Category());
    [HttpPost,ValidateAntiForgeryToken] public async Task<IActionResult> Create(Category c){if(!ModelState.IsValid)return View(c);await service.RegisterCategory(c);return RedirectToAction(nameof(Index));}
    public async Task<IActionResult> Edit(int id){var c=await service.GetAllCategoryDetailsAsync(id);return c==null?NotFound():View(c);}
    [HttpPost,ValidateAntiForgeryToken] public async Task<IActionResult> Edit(Category c){if(!ModelState.IsValid)return View(c);await service.ModifyCategory(c);return RedirectToAction(nameof(Index));}
    [HttpPost,ValidateAntiForgeryToken] public async Task<IActionResult> Delete(int id){await service.RemoveCategory(id);return RedirectToAction(nameof(Index));}
}
