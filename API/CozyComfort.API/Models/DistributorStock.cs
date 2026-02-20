namespace CozyComfort.API.Models;

/// <summary>
/// Represents the stock level a distributor holds for a specific blanket model.
/// Includes reorder level for inventory management.
/// </summary>
public class DistributorStock
{
    public int StockId { get; set; }
    public int DistributorId { get; set; }
    public int ModelId { get; set; }
    public int Quantity { get; set; }
    public int ReorderLevel { get; set; } = 10;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    public Distributor Distributor { get; set; } = null!;
    public BlanketModel BlanketModel { get; set; } = null!;
}
