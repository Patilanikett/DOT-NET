
using Infoway.ShoeWorld.Models;
using Infoway.ShoeWorld.UI.Services;
using Infoway_ShoeWorld.Repository;
using Microsoft.AspNetCore.Mvc;

namespace Infoway.ShoeWorld.UI.Controllers;

public class ProductsController : Controller
{
    private readonly ProductsService _productsService;

    public ProductsController(ProductsService productsService)
    {
        _productsService = productsService;
    }


    public async Task<IActionResult> Index()
    {
        ViewData["PageTitle"] = "Welcome to Products List";
        var products = await _productsService.GetAllProductsAsync();
        return View(products);
    }

    public async Task<IActionResult> Details(int id)
    {
        ViewData["PageTitle"] = "Details Of-";
        var products = await _productsService.GetProductDetailsAsync(id);
        return View(products);
    }

}