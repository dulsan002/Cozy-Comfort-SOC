namespace CozyComfort.API.Models;

/// <summary>
/// Represents an order placed by a seller to a distributor
/// to fulfill customer demand when seller stock is insufficient.
/// </summary>
public class DistributorOrder
{
    public int OrderId { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public int SellerId { get; set; }
    public int DistributorId { get; set; }
    public int? CustomerOrderId { get; set; }
    public DateTime OrderDate { get; set; } = DateTime.UtcNow;
    public string Status { get; set; } = "Pending";
    public decimal TotalAmount { get; set; }
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    public Seller Seller { get; set; } = null!;
    public Distributor Distributor { get; set; } = null!;
    public CustomerOrder? CustomerOrder { get; set; }
    public ICollection<DistributorOrderItem> OrderItems { get; set; } = new List<DistributorOrderItem>();
}
