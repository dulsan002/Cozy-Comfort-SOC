namespace CozyComfort.API.Models;

/// <summary>
/// Represents a blanket model/product in the Cozy Comfort catalog.
/// Contains product specifications, pricing, and production information.
/// </summary>
public class BlanketModel
{
    public int ModelId { get; set; }
    public string ModelCode { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Size { get; set; } = string.Empty;
    public decimal? Weight { get; set; }
    public string Color { get; set; } = string.Empty;
    public decimal ManufacturingCost { get; set; }
    public decimal WholesalePrice { get; set; }
    public decimal RetailPrice { get; set; }
    public int ProductionLeadDays { get; set; } = 7;
    public bool IsActive { get; set; } = true;
    public string? ImageUrl { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    public ICollection<BlanketMaterial> BlanketMaterials { get; set; } = new List<BlanketMaterial>();
    public ManufacturerStock? ManufacturerStock { get; set; }
    public ICollection<ProductionCapacity> ProductionCapacities { get; set; } = new List<ProductionCapacity>();
}
