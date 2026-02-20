namespace CozyComfort.API.Models;

/// <summary>
/// Represents the production capacity for a specific blanket model,
/// including daily capacity and current utilization levels.
/// </summary>
public class ProductionCapacity
{
    public int CapacityId { get; set; }
    public int ModelId { get; set; }
    public int DailyCapacity { get; set; }
    public int CurrentUtilization { get; set; }
    public DateTime EffectiveFrom { get; set; }
    public DateTime? EffectiveTo { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation
    public BlanketModel BlanketModel { get; set; } = null!;
}
