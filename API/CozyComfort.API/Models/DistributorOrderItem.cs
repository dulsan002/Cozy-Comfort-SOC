namespace CozyComfort.API.Models;

/// <summary>
/// Represents a line item in a distributor order.
/// </summary>
public class DistributorOrderItem
{
    public int OrderItemId { get; set; }
    public int OrderId { get; set; }
    public int ModelId { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal SubTotal { get; set; }

    // Navigation properties
    public DistributorOrder DistributorOrder { get; set; } = null!;
    public BlanketModel BlanketModel { get; set; } = null!;
}
