namespace CozyComfort.API.Models;

/// <summary>
/// Represents a raw material used in blanket manufacturing.
/// Materials are tracked for inventory and cost management.
/// </summary>
public class Material
{
    public int MaterialId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal UnitCost { get; set; }
    public int QuantityInStock { get; set; }
    public string Unit { get; set; } = "meters";
    public int ReorderLevel { get; set; } = 100;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    public ICollection<BlanketMaterial> BlanketMaterials { get; set; } = new List<BlanketMaterial>();
}
