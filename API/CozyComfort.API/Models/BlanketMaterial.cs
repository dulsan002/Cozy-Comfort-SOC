namespace CozyComfort.API.Models;

/// <summary>
/// Represents the many-to-many relationship between blanket models
/// and the materials required for their production.
/// </summary>
public class BlanketMaterial
{
    public int BlanketMaterialId { get; set; }
    public int ModelId { get; set; }
    public int MaterialId { get; set; }
    public decimal QuantityRequired { get; set; }

    // Navigation properties
    public BlanketModel BlanketModel { get; set; } = null!;
    public Material Material { get; set; } = null!;
}
