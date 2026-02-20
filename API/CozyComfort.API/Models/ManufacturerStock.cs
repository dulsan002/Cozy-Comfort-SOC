namespace CozyComfort.API.Models;

/// <summary>
/// Represents the manufacturer's current stock level for a blanket model.
/// Each model has a single stock record tracking quantity available.
/// </summary>
public class ManufacturerStock
{
    public int StockId { get; set; }
    public int ModelId { get; set; }
    public int Quantity { get; set; }
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    // Navigation
    public BlanketModel BlanketModel { get; set; } = null!;
}
