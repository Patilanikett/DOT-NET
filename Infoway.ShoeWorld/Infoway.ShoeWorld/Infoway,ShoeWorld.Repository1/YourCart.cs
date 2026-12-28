using Infoway.ShoeWorld.Dal;
using Infoway.ShoeWorld.Models;
using Microsoft.EntityFrameworkCore;

namespace Infoway_ShoeWorld.Repository1;

public class YourCart : IYourCart
{
    private readonly ShoeWorldDbContext _context;
    public YourCart(ShoeWorldDbContext context)
    {
        _context = context;
    }
    public Task<List<YourCartVM>> GetCartItemsAsync(int cartId)
    {
        var cartItems = from cart in _context.Carts
                        join
                        cartItem in _context.CartItems
                        on cart.CartId equals cartItem.CartId
                        join
                        product in _context.Products
                        on cartItem.ProductId equals product.ProductId
                        join
                        customer in _context.Customers
                        on cart.CustomerId equals customer.CustomerId
                        where cart.CartId == cartId
                        select new YourCartVM
                        {
                            CartId = cartId,
                            CartDate = cart.CartDate,
                            ContactName = customer.ContactName,
                            ProductName = product.ProductName,
                            Picture = product.Picture,
                            Discount = product.Discount,
                            Quantity = cartItem.Quantity,
                            UnitPrice = product.UnitPrice,
                            SellingPrice = (product.UnitPrice - ((product.UnitPrice * product.Discount)) / 100)
                        };
        return cartItems.ToListAsync();
    }
}
