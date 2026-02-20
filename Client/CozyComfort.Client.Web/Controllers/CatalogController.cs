using Microsoft.AspNetCore.Mvc;
using CozyComfort.Client.Web.Services;
using CozyComfort.Client.Web.Filters;
using CozyComfort.Common.DTOs;

namespace CozyComfort.Client.Web.Controllers;

/// <summary>
/// MVC controller for managing the product catalog (blankets and materials).
/// Provides full CRUD operations for blanket models and raw materials,
/// consuming the ManufacturerService API endpoints.
/// </summary>
[RoleAuthFilter]
public class CatalogController : Controller
{
    private readonly ApiService _apiService;

    /// <summary>
    /// Initialises the CatalogController with the centralized API service.
    /// </summary>
    /// <param name="apiService">Service for communicating with the supply chain API.</param>
    public CatalogController(ApiService apiService)
    {
        _apiService = apiService;
    }

    /// <summary>
    /// Displays the blanket catalog listing all active blanket models.
    /// </summary>
    /// <returns>View containing the list of blanket models.</returns>
    public async Task<IActionResult> Index()
    {
        var blankets = await _apiService.GetBlanketsAsync();
        return View(blankets);
    }

    /// <summary>
    /// Displays detailed information for a specific blanket model.
    /// </summary>
    /// <param name="id">The unique identifier of the blanket model.</param>
    /// <returns>Detail view or 404 if not found.</returns>
    public async Task<IActionResult> Details(int id)
    {
        var blanket = await _apiService.GetBlanketByIdAsync(id);
        if (blanket == null) return NotFound();
        return View(blanket);
    }

    // ── Create Blanket ────────────────────────────────────────

    /// <summary>
    /// Displays the form for creating a new blanket model (Manufacturer only).
    /// </summary>
    /// <returns>Empty create form view.</returns>
    [HttpGet]
    [RoleAuthFilter("Manufacturer")]
    public IActionResult Create()
    {
        return View();
    }

    /// <summary>
    /// Processes the blanket creation form submission.
    /// Validates model state and forwards data to the API.
    /// </summary>
    /// <param name="dto">The blanket model creation data.</param>
    /// <returns>Redirect to catalog on success, or form with errors on failure.</returns>
    [HttpPost]
    [RoleAuthFilter("Manufacturer")]
    public async Task<IActionResult> Create(CreateBlanketModelDto dto)
    {
        if (!ModelState.IsValid) return View(dto);

        try
        {
            await _apiService.CreateBlanketAsync(dto);
            TempData["Success"] = $"Blanket '{dto.Name}' created successfully.";
            return RedirectToAction("Index");
        }
        catch (Exception ex)
        {
            TempData["Error"] = $"Failed to create blanket: {ex.Message}";
            return View(dto);
        }
    }

    // ── Edit Blanket ──────────────────────────────────────────

    /// <summary>
    /// Displays the edit form pre-populated with an existing blanket's data.
    /// </summary>
    /// <param name="id">The blanket model identifier to edit.</param>
    /// <returns>Pre-filled edit form or 404 if not found.</returns>
    [HttpGet]
    [RoleAuthFilter("Manufacturer")]
    public async Task<IActionResult> Edit(int id)
    {
        var blanket = await _apiService.GetBlanketByIdAsync(id);
        if (blanket == null) return NotFound();
        return View(blanket);
    }

    /// <summary>
    /// Processes the blanket update form submission.
    /// </summary>
    /// <param name="id">The blanket model identifier.</param>
    /// <param name="dto">The updated blanket data.</param>
    /// <returns>Redirect to catalog on success.</returns>
    [HttpPost]
    [RoleAuthFilter("Manufacturer")]
    public async Task<IActionResult> Edit(int id, UpdateBlanketModelDto dto)
    {
        if (!ModelState.IsValid) return RedirectToAction("Edit", new { id });

        try
        {
            await _apiService.UpdateBlanketAsync(id, dto);
            TempData["Success"] = "Blanket updated successfully.";
            return RedirectToAction("Index");
        }
        catch (Exception ex)
        {
            TempData["Error"] = $"Failed to update blanket: {ex.Message}";
            return RedirectToAction("Edit", new { id });
        }
    }

    // ── Delete Blanket ────────────────────────────────────────

    /// <summary>
    /// Soft-deletes a blanket model from the catalog.
    /// </summary>
    /// <param name="id">The blanket model identifier to delete.</param>
    /// <returns>Redirect to catalog listing.</returns>
    [HttpPost]
    [RoleAuthFilter("Manufacturer")]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            await _apiService.DeleteBlanketAsync(id);
            TempData["Success"] = "Blanket deleted successfully.";
        }
        catch (Exception ex)
        {
            TempData["Error"] = $"Failed to delete blanket: {ex.Message}";
        }
        return RedirectToAction("Index");
    }

    /// <summary>
    /// Displays the list of all raw materials used in blanket production.
    /// </summary>
    /// <returns>Materials listing view.</returns>
    public async Task<IActionResult> Materials()
    {
        var materials = await _apiService.GetMaterialsAsync();
        return View(materials);
    }

    // ── Material Details ──────────────────────────────────────

    /// <summary>
    /// Displays detailed information for a specific raw material.
    /// </summary>
    /// <param name="id">The material identifier.</param>
    /// <returns>Material detail view or 404 if not found.</returns>
    public async Task<IActionResult> MaterialDetails(int id)
    {
        var material = await _apiService.GetMaterialByIdAsync(id);
        if (material == null) return NotFound();
        return View(material);
    }

    // ── Create Material ───────────────────────────────────────

    /// <summary>
    /// Displays the form for adding a new raw material (Manufacturer only).
    /// </summary>
    /// <returns>Empty material creation form.</returns>
    [HttpGet]
    [RoleAuthFilter("Manufacturer")]
    public IActionResult CreateMaterial()
    {
        return View();
    }

    /// <summary>
    /// Processes the material creation form submission.
    /// Validates model state before forwarding to the API.
    /// </summary>
    /// <param name="dto">The new material data.</param>
    /// <returns>Redirect to materials list on success, or form with errors.</returns>
    [HttpPost]
    [RoleAuthFilter("Manufacturer")]
    public async Task<IActionResult> CreateMaterial(CreateMaterialDto dto)
    {
        if (!ModelState.IsValid) return View(dto);

        try
        {
            await _apiService.CreateMaterialAsync(dto);
            TempData["Success"] = $"Material '{dto.Name}' created successfully.";
            return RedirectToAction("Materials");
        }
        catch (Exception ex)
        {
            TempData["Error"] = $"Failed to create material: {ex.Message}";
            return View(dto);
        }
    }

    // ── Edit Material ─────────────────────────────────────────

    /// <summary>
    /// Displays the edit form pre-populated with an existing material's data.
    /// </summary>
    /// <param name="id">The material identifier to edit.</param>
    /// <returns>Pre-filled edit form or 404 if not found.</returns>
    [HttpGet]
    [RoleAuthFilter("Manufacturer")]
    public async Task<IActionResult> EditMaterial(int id)
    {
        var material = await _apiService.GetMaterialByIdAsync(id);
        if (material == null) return NotFound();
        return View(material);
    }

    /// <summary>
    /// Processes the material update form submission.
    /// </summary>
    /// <param name="id">The material identifier.</param>
    /// <param name="dto">The updated material data.</param>
    /// <returns>Redirect to materials list on success.</returns>
    [HttpPost]
    [RoleAuthFilter("Manufacturer")]
    public async Task<IActionResult> EditMaterial(int id, UpdateMaterialDto dto)
    {
        if (!ModelState.IsValid) return RedirectToAction("EditMaterial", new { id });

        try
        {
            await _apiService.UpdateMaterialAsync(id, dto);
            TempData["Success"] = "Material updated successfully.";
            return RedirectToAction("Materials");
        }
        catch (Exception ex)
        {
            TempData["Error"] = $"Failed to update material: {ex.Message}";
            return RedirectToAction("EditMaterial", new { id });
        }
    }

    // ── Delete Material ───────────────────────────────────────

    /// <summary>
    /// Permanently deletes a raw material from the system.
    /// </summary>
    /// <param name="id">The material identifier to delete.</param>
    /// <returns>Redirect to materials listing.</returns>
    [HttpPost]
    [RoleAuthFilter("Manufacturer")]
    public async Task<IActionResult> DeleteMaterial(int id)
    {
        try
        {
            await _apiService.DeleteMaterialAsync(id);
            TempData["Success"] = "Material deleted successfully.";
        }
        catch (Exception ex)
        {
            TempData["Error"] = $"Failed to delete material: {ex.Message}";
        }
        return RedirectToAction("Materials");
    }

    /// <summary>
    /// Displays the production capacity overview for all blanket models.
    /// </summary>
    /// <returns>Production capacity listing view.</returns>
    public async Task<IActionResult> Capacity()
    {
        var capacity = await _apiService.GetProductionCapacityAsync();
        return View(capacity);
    }
}
