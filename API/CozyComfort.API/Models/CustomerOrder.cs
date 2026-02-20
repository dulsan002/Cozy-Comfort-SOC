namespace CozyComfort.API.Models;

/// <summary>
/// Represents an order placed by an end customer with a seller.
/// This initiates the supply chain flow from seller -> distributor -> manufacturer.
/// </summary>
public class CustomerOrder
{
    public int OrderId { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public int SellerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string? CustomerEmail { get; set; }
    public string? CustomerPhone { get; set; }
    public string ShippingAddress { get; set; } = string.Empty;
    public DateTime OrderDate { get; set; } = DateTime.UtcNow;
    public string Status { get; set; } = "Pending";
    public decimal TotalAmount { get; set; }
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    public Seller Seller { get; set; } = null!;
    public ICollection<CustomerOrderItem> OrderItems { get; set; } = new List<CustomerOrderItem>();
}
