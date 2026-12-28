using Infoway.ShoeWorld.Dal;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace Infoway.ShoeWorld.UI.Controllers;
public class HomeController : Controller
{
    private readonly ShoeWorldDbContext db;
    public HomeController(ShoeWorldDbContext db)=>this.db=db;
    public async Task<IActionResult> Index(){ViewBag.Featured=await db.Products.OrderByDescending(p=>p.ProductId).Take(8).ToListAsync();ViewBag.Categories=await db.Categories.ToListAsync();return View();}
    public IActionResult Privacy()=>View();
    [ResponseCache(Duration=0,Location=ResponseCacheLocation.None,NoStore=true)] public IActionResult Error()=>View();
}
