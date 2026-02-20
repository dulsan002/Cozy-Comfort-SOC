namespace CozyComfort.API.Models;

/// <summary>
/// Represents a line item in a manufacturer order.
/// </summary>
public class ManufacturerOrderItem
{
    public int OrderItemId { get; set; }
    public int OrderId { get; set; }
    public int ModelId { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal SubTotal { get; set; }

    // Navigation properties
    public ManufacturerOrder ManufacturerOrder { get; set; } = null!;
    public BlanketModel BlanketModel { get; set; } = null!;
}
