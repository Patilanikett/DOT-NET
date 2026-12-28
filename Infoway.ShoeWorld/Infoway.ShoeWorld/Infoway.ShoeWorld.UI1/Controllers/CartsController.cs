using Infoway.ShoeWorld.Models;
using Infoway.ShoeWorld.UI.Services;
using Infoway_ShoeWorld.Repository1;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Infoway.ShoeWorld.UI.Controllers
{
    public class CartsController : Controller
    {
        private readonly CartsManagementService _cartsService;
        private readonly IYourCart _yourCart;
        public CartsController(CartsManagementService cartsService, IYourCart yourCart)
        {
            _cartsService = cartsService;
            _yourCart = yourCart;
        }

        public async Task<IActionResult> YourCart()
        {
            if (HttpContext.Session.GetInt32("CartId") != null)
            {
                var cartItems = await _yourCart.GetCartItemsAsync(Convert.ToInt32(HttpContext.Session.GetInt32("CartId")));
                return View(cartItems);
            }
            return View();
        }
        public async Task<IActionResult> AddToCart(int productId)
        {
            HttpContext.Session.SetInt32("CustomerId", 1);
            if (HttpContext.Session.GetInt32("CartId") == null)
            {
                Cart cart = new Cart()
                {
                    CartDate = DateTime.Now,
                    CustomerId = HttpContext.Session.GetInt32("CustomerId")
                };
                var result = await _cartsService.CreateNewCart(cart);
                if (result > 0)
                {
                    HttpContext.Session.SetInt32("CartId", cart.CartId);
                }
                else
                {
                    HttpContext.Session.SetInt32("CartId", 0);
                }
            }
            CartItem cartItem = new CartItem()
            {
                CartId = Convert.ToInt32(HttpContext.Session.GetInt32("CartId")),
                ProductId = productId,
                Quantity = 1
            };
            var cartItemResult = await _cartsService.AddCartItem(cartItem);
            if (cartItemResult > 0)
            {
                return RedirectToAction("YourCart");
            }
            return View("YourCart");
        }

        public async Task<IActionResult> Checkout()
        {
            int? cartId = HttpContext.Session.GetInt32("CartId");
            if (cartId == null || cartId == 0)
            {
                return RedirectToAction("YourCart");
            }

            var cartItems = await _yourCart.GetCartItemsAsync(cartId.Value);
            if (cartItems == null || cartItems.Count == 0)
            {
                return RedirectToAction("YourCart");
            }

            ViewBag.InvoiceNumber = $"INV-{DateTime.Now:yyyyMMdd}-{new Random().Next(1000, 9999)}";
            ViewBag.InvoiceDate = DateTime.Now.ToString("dd MMM yyyy, hh:mm tt");

            HttpContext.Session.Remove("CartId");

            return View("Invoice", cartItems);
        }


    }
}