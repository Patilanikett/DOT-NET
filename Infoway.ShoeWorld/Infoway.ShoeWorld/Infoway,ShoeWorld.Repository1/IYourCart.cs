using Infoway.ShoeWorld.Models;

namespace Infoway_ShoeWorld.Repository1;

public interface IYourCart
{
    Task<List<YourCartVM>> GetCartItemsAsync(int cartID);

}
