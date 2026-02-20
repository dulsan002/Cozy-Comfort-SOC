using CozyComfort.API.Interfaces;
using CozyComfort.Common.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace CozyComfort.API.Controllers;

/// <summary>
/// Provides endpoints for retrieving audit log entries.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class AuditController : ControllerBase
{
    private readonly IAuditService _auditService;

    public AuditController(IAuditService auditService)
    {
        _auditService = auditService;
    }

    /// <summary>
    /// Gets recent audit log entries.
    /// </summary>
    [HttpGet("recent")]
    public async Task<IActionResult> GetRecentLogs([FromQuery] int count = 50)
    {
        var logs = await _auditService.GetRecentLogsAsync(count);
        return Ok(ApiResponse<object>.SuccessResponse(logs, "Audit logs retrieved successfully"));
    }

    /// <summary>
    /// Gets audit logs for a specific entity.
    /// </summary>
    [HttpGet("{entityType}/{entityId}")]
    public async Task<IActionResult> GetEntityLogs(string entityType, int entityId)
    {
        var logs = await _auditService.GetLogsForEntityAsync(entityType, entityId);
        return Ok(ApiResponse<object>.SuccessResponse(logs, $"Audit logs for {entityType} #{entityId}"));
    }
}
