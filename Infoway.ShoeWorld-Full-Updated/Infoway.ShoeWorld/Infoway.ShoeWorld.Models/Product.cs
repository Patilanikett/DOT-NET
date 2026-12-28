using System.ComponentModel.DataAnnotations;
using Infoway.ShoeWorld.UI1.Models;
namespace Infoway.ShoeWorld.Models;
public class Product
{
    [Key] public int ProductId { get; set; }
    public int BrandId { get; set; }
    [Required] public int CategoryId { get; set; }
    [Required, StringLength(100)] public string ProductName { get; set; } = "";
    [Required, StringLength(500)] public string Description { get; set; } = "";
    [Range(0.01, 1000000)] public decimal UnitPrice { get; set; }
    public string MadeIn { get; set; } = "India";
    public string Gender { get; set; } = "Unisex";
    public string WarrantyPeriod { get; set; } = "1-Year";
    public string ReturnPolicy { get; set; } = "15-Days";
    [Range(0,10000)] public int ProductQuantity { get; set; } = 1;
    [Range(0,100)] public int Discount { get; set; }
    public string Picture { get; set; } = "https://images.unsplash.com/photo-1542291026-7eec264c27ff?w=900";
    public Category? Category { get; set; }
    public decimal SalePrice => UnitPrice * (100 - Discount) / 100m;
}
