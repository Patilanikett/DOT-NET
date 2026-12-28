using System;
using System.Collections.Generic;
using System.Text;

namespace Infoway.ShoeWorld.Models;

public class YourCartVM
{
    public int CartId { get; set; }
    public string ContactName { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public int Discount { get; set; }
    public decimal SellingPrice { get; set; }
    public string Picture { get; set; } = string.Empty;
    public DateTime CartDate { get; set; }
    public int Quantity { get; set; }
}
