namespace CozyComfort.API.Models;

/// <summary>
/// Represents a seller who is the point of contact for end customers.
/// Sellers can operate online stores or physical (brick-and-mortar) stores.
/// Each seller is assigned to a specific distributor.
/// </summary>
public class Seller
{
    public int SellerId { get; set; }
    public int DistributorId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string ContactPerson { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string StoreType { get; set; } = "Physical"; // "Online" or "Physical"
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    public Distributor Distributor { get; set; } = null!;
    public ICollection<SellerStock> SellerStocks { get; set; } = new List<SellerStock>();
    public ICollection<CustomerOrder> CustomerOrders { get; set; } = new List<CustomerOrder>();
}
