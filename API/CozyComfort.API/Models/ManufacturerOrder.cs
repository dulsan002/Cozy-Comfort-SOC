namespace CozyComfort.API.Models;

/// <summary>
/// Represents an order placed by a distributor to the manufacturer
/// when distributor stock is insufficient to fulfill seller requests.
/// </summary>
public class ManufacturerOrder
{
    public int OrderId { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public int DistributorId { get; set; }
    public int? DistributorOrderId { get; set; }
    public DateTime OrderDate { get; set; } = DateTime.UtcNow;
    public DateTime? ExpectedDelivery { get; set; }
    public string Status { get; set; } = "Pending";
    public decimal TotalAmount { get; set; }
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    public Distributor Distributor { get; set; } = null!;
    public DistributorOrder? DistributorOrder { get; set; }
    public ICollection<ManufacturerOrderItem> OrderItems { get; set; } = new List<ManufacturerOrderItem>();
}
