namespace CozyComfort.API.Models;

/// <summary>
/// Represents an audit log entry for tracking changes
/// across the system. Supports compliance and traceability.
/// </summary>
public class AuditLog
{
    public int LogId { get; set; }
    public string EntityType { get; set; } = string.Empty;
    public int EntityId { get; set; }
    public string Action { get; set; } = string.Empty;
    public string? Details { get; set; }
    public string? PerformedBy { get; set; }
    public DateTime PerformedAt { get; set; } = DateTime.UtcNow;
}
