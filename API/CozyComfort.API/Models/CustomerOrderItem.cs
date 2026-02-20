namespace CozyComfort.API.Models;

/// <summary>
/// Represents a line item in a customer order,
/// specifying the blanket model and quantity ordered.
/// </summary>
public class CustomerOrderItem
{
    public int OrderItemId { get; set; }
    public int OrderId { get; set; }
    public int ModelId { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal SubTotal { get; set; }

    // Navigation properties
    public CustomerOrder CustomerOrder { get; set; } = null!;
    public BlanketModel BlanketModel { get; set; } = null!;
}
