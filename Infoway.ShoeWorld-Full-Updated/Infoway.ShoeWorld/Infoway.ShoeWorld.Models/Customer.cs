using System.ComponentModel.DataAnnotations;
namespace Infoway.ShoeWorld.Models;
public class Customer
{
    public int CustomerId { get; set; }
    [Required, StringLength(100)] public string ContactName { get; set; } = "";
    [Required, StringLength(100)] public string Address { get; set; } = "";
    [Required, StringLength(100)] public string City { get; set; } = "";
    public ICollection<Cart>? Carts { get; set; }
}
