namespace CozyComfort.API.Models;

/// <summary>
/// Represents the stock level a seller holds for a specific blanket model.
/// </summary>
public class SellerStock
{
    public int StockId { get; set; }
    public int SellerId { get; set; }
    public int ModelId { get; set; }
    public int Quantity { get; set; }
    public int ReorderLevel { get; set; } = 10;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    public Seller Seller { get; set; } = null!;
    public BlanketModel BlanketModel { get; set; } = null!;
}
