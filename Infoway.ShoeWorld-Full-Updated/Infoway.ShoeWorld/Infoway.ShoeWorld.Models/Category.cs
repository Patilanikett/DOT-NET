using System.ComponentModel.DataAnnotations;
using Infoway.ShoeWorld.Models;
namespace Infoway.ShoeWorld.UI1.Models;
public class Category
{
    public int CategoryId { get; set; }
    [Required, StringLength(100)] public string CategoryName { get; set; } = "";
    [Required, StringLength(400)] public string Description { get; set; } = "";
    public ICollection<Product>? Products { get; set; }
}
