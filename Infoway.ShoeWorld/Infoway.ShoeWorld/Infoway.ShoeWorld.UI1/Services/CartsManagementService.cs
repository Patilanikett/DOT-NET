
using Infoway.ShoeWorld.Models;
using Infoway_ShoeWorld.Repository;
namespace Infoway.ShoeWorld.UI.Services;

public class CartsManagementService
{
    private readonly ICommonRepository<Cart> _cartRepository;
    private readonly ICommonRepository<CartItem> _cartItemRepository;
    public CartsManagementService(ICommonRepository<Cart> cartRepository, ICommonRepository<CartItem> cartItemRepository)
    {
        _cartRepository = cartRepository;
        _cartItemRepository = cartItemRepository;
    }

    public async Task<int> CreateNewCart(Cart cart)
    {
        return await _cartRepository.InsertAsync(cart);
    }
    public async Task<int> AddCartItem(CartItem cartitem)
    {
        return await _cartItemRepository.InsertAsync(cartitem);
    }
}