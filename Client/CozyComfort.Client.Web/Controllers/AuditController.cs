using Microsoft.AspNetCore.Mvc;
using CozyComfort.Client.Web.Services;
using CozyComfort.Client.Web.Filters;

namespace CozyComfort.Client.Web.Controllers;

/// <summary>
/// MVC controller for viewing the system audit trail.
/// Displays a chronological log of all supply chain operations
/// recorded by the cross-cutting AuditService.
/// </summary>
[RoleAuthFilter]
public class AuditController : Controller
{
    private readonly ApiService _apiService;

    /// <summary>
    /// Initialises the AuditController with the centralized API service.
    /// </summary>
    /// <param name="apiService">Service for communicating with the supply chain API.</param>
    public AuditController(ApiService apiService)
    {
        _apiService = apiService;
    }

    /// <summary>
    /// Displays the most recent audit log entries (up to 50).
    /// </summary>
    /// <returns>Audit log listing view.</returns>
    public async Task<IActionResult> Index()
    {
        var logs = await _apiService.GetRecentAuditLogsAsync();
        return View(logs);
    }
}
