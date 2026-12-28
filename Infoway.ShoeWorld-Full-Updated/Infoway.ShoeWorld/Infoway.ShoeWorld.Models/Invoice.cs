namespace Infoway.ShoeWorld.Models;
public class Invoice
{
    public int InvoiceId { get; set; }
    public DateTime InvoiceDate { get; set; } = DateTime.UtcNow;
    public int CartId { get; set; }
    public Cart? Cart { get; set; }
}
