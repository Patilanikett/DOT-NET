using Infoway.ShoeWorld.Dal;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace Infoway.ShoeWorld.UI.Controllers;
public class CartController : Controller
{
    private const string Key="ShoeWorldCart";
    private readonly ShoeWorldDbContext db;
    public CartController(ShoeWorldDbContext db)=>this.db=db;
    private Dictionary<int,int> GetCart()=>HttpContext.Session.GetString(Key) is string s ? System.Text.Json.JsonSerializer.Deserialize<Dictionary<int,int>>(s)??new() : new();
    private void Save(Dictionary<int,int> cart)=>HttpContext.Session.SetString(Key,System.Text.Json.JsonSerializer.Serialize(cart));
    public async Task<IActionResult> Index(){var c=GetCart();var ids=c.Keys.ToList();var products=await db.Products.Where(p=>ids.Contains(p.ProductId)).ToListAsync();ViewBag.Quantities=c;return View(products);}
    [HttpPost,ValidateAntiForgeryToken] public async Task<IActionResult> Add(int productId){var p=await db.Products.FindAsync(productId);if(p==null)return NotFound();var c=GetCart();c[productId]=c.GetValueOrDefault(productId)+1;Save(c);TempData["Message"]="Added to your bag.";return RedirectToAction("Index","Products");}
    [HttpPost,ValidateAntiForgeryToken] public IActionResult Update(int productId,int quantity){var c=GetCart();if(quantity<=0)c.Remove(productId);else c[productId]=Math.Min(quantity,20);Save(c);return RedirectToAction(nameof(Index));}
    [HttpPost,ValidateAntiForgeryToken] public IActionResult Remove(int productId){var c=GetCart();c.Remove(productId);Save(c);return RedirectToAction(nameof(Index));}
    public IActionResult Checkout()=>View();
    [HttpPost,ValidateAntiForgeryToken] public IActionResult Checkout(string name,string address,string city){if(string.IsNullOrWhiteSpace(name)||string.IsNullOrWhiteSpace(address)||string.IsNullOrWhiteSpace(city)){ModelState.AddModelError("","Please complete all delivery details.");return View();}var c=GetCart();if(c.Count==0)return RedirectToAction(nameof(Index));Save(new());TempData["Message"]="Order request received. Connect a payment gateway and order persistence before accepting real payments.";return RedirectToAction(nameof(Index));}
}
