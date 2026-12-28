using Infoway.ShoeWorld.Models;
using Infoway.ShoeWorld.UI.Services;
using Microsoft.AspNetCore.Mvc;
namespace Infoway.ShoeWorld.UI.Controllers;
public class ProductsController : Controller
{
    private readonly ProductsService service;
    private readonly CategoriesService categories;
    public ProductsController(ProductsService service, CategoriesService categories) { this.service=service; this.categories=categories; }
    public async Task<IActionResult> Index(string? search, int? categoryId)
    {
        var products = await service.GetAllProductsAsync();
        if (!string.IsNullOrWhiteSpace(search)) products = products.Where(p => p.ProductName.Contains(search,StringComparison.OrdinalIgnoreCase) || p.Description.Contains(search,StringComparison.OrdinalIgnoreCase)).ToList();
        if (categoryId.HasValue) products = products.Where(p => p.CategoryId==categoryId.Value).ToList();
        ViewBag.Categories = await categories.GetAllCategoriesAsync(); ViewBag.Search=search; ViewBag.CategoryId=categoryId;
        return View(products);
    }
    public async Task<IActionResult> Details(int id) { var p=await service.GetProductDetailsAsync(id); return p==null?NotFound():View(p); }
    public async Task<IActionResult> Create() { ViewBag.Categories=await categories.GetAllCategoriesAsync(); return View(new Product()); }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Product product) { if(!ModelState.IsValid){ViewBag.Categories=await categories.GetAllCategoriesAsync();return View(product);} await service.RegisterProduct(product); return RedirectToAction(nameof(Index)); }
    public async Task<IActionResult> Edit(int id) { var p=await service.GetProductDetailsAsync(id); if(p==null)return NotFound(); ViewBag.Categories=await categories.GetAllCategoriesAsync(); return View(p); }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Product product) { if(!ModelState.IsValid){ViewBag.Categories=await categories.GetAllCategoriesAsync();return View(product);} await service.ModifyProduct(product); return RedirectToAction(nameof(Index)); }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id) { await service.RemoveProduct(id); return RedirectToAction(nameof(Index)); }
}
