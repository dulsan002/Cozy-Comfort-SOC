using CozyComfort.Common.DTOs;

namespace CozyComfort.API.Interfaces;

/// <summary>
/// Defines the service contract for audit logging operations.
/// Cross-cutting concern service that tracks all significant
/// operations across the supply chain.
/// </summary>
public interface IAuditService
{
    /// <summary>
    /// Logs an audit entry for a specific entity operation.
    /// </summary>
    Task LogAsync(string entityType, int entityId, string action, string? details = null, string? performedBy = null);

    /// <summary>
    /// Retrieves audit logs for a specific entity.
    /// </summary>
    Task<IEnumerable<AuditLogDto>> GetLogsForEntityAsync(string entityType, int entityId);

    /// <summary>
    /// Retrieves recent audit logs across all entities.
    /// </summary>
    Task<IEnumerable<AuditLogDto>> GetRecentLogsAsync(int count = 50);
}
