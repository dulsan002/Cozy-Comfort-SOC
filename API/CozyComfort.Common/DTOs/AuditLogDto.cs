namespace CozyComfort.Common.DTOs;

/// <summary>
/// DTO for audit log entries recorded by the system.
/// Captures entity changes, user actions, and timestamps for full traceability.
/// </summary>
public class AuditLogDto
{
    /// <summary>Unique identifier for the audit log entry.</summary>
    public int LogId { get; set; }

    /// <summary>Type of entity affected (e.g. "Blanket", "Order", "Distributor").</summary>
    public string EntityType { get; set; } = string.Empty;

    /// <summary>Primary key of the affected entity.</summary>
    public int EntityId { get; set; }

    /// <summary>Action performed (e.g. "Created", "Updated", "Deleted").</summary>
    public string Action { get; set; } = string.Empty;

    /// <summary>Optional JSON details describing what changed.</summary>
    public string? Details { get; set; }

    /// <summary>Username or role that performed the action.</summary>
    public string? PerformedBy { get; set; }

    /// <summary>UTC timestamp when the action was performed.</summary>
    public DateTime PerformedAt { get; set; }
}
