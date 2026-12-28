using Infoway.ShoeWorld.UI1.Models;
namespace Infoway.ShoeWorld.Models;
public class Cart
{
    public int CartId { get; set; }
    public DateTime CartDate { get; set; } = DateTime.UtcNow;
    public int? CustomerId { get; set; }
    public ICollection<CartItem> CartItems { get; set; } = new List<CartItem>();
    public Invoice? Invoice { get; set; }
}
