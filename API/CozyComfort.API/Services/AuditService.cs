using CozyComfort.API.Interfaces;
using CozyComfort.API.Models;
using CozyComfort.Common.DTOs;
using Microsoft.EntityFrameworkCore;

namespace CozyComfort.API.Services;

/// <summary>
/// Implements the audit logging service for tracking all significant
/// operations across the supply chain system.
/// </summary>
public class AuditService : IAuditService
{
    private readonly CozyComfortDbContext _context;
    private readonly ILogger<AuditService> _logger;

    public AuditService(CozyComfortDbContext context, ILogger<AuditService> logger)
    {
        _context = context;
        _logger = logger;
    }

    /// <inheritdoc />
    public async Task LogAsync(string entityType, int entityId, string action, string? details = null, string? performedBy = null)
    {
        var logEntry = new AuditLog
        {
            EntityType = entityType,
            EntityId = entityId,
            Action = action,
            Details = details,
            PerformedBy = performedBy ?? "System",
            PerformedAt = DateTime.UtcNow
        };

        _context.AuditLogs.Add(logEntry);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Audit: {Action} on {EntityType} #{EntityId} - {Details}",
            action, entityType, entityId, details);
    }

    /// <inheritdoc />
    public async Task<IEnumerable<AuditLogDto>> GetLogsForEntityAsync(string entityType, int entityId)
    {
        var logs = await _context.AuditLogs
            .Where(l => l.EntityType == entityType && l.EntityId == entityId)
            .OrderByDescending(l => l.PerformedAt)
            .ToListAsync();

        return logs.Select(MapToDto);
    }

    /// <inheritdoc />
    public async Task<IEnumerable<AuditLogDto>> GetRecentLogsAsync(int count = 50)
    {
        var logs = await _context.AuditLogs
            .OrderByDescending(l => l.PerformedAt)
            .Take(count)
            .ToListAsync();

        return logs.Select(MapToDto);
    }

    private static AuditLogDto MapToDto(AuditLog log)
    {
        return new AuditLogDto
        {
            LogId = log.LogId,
            EntityType = log.EntityType,
            EntityId = log.EntityId,
            Action = log.Action,
            Details = log.Details,
            PerformedBy = log.PerformedBy,
            PerformedAt = log.PerformedAt
        };
    }
}
