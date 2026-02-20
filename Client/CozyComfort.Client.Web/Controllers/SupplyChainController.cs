using Microsoft.AspNetCore.Mvc;
using CozyComfort.Client.Web.Services;
using CozyComfort.Client.Web.Filters;
using CozyComfort.Common.DTOs;

namespace CozyComfort.Client.Web.Controllers;

/// <summary>
/// MVC controller managing the supply chain network entities (distributors, sellers)
/// and their stock levels. Provides full CRUD for distributors and sellers,
/// plus stock update workflows at all three supply chain tiers.
/// </summary>
[RoleAuthFilter]
public class SupplyChainController : Controller
{
    private readonly ApiService _apiService;

    /// <summary>
    /// Initialises the SupplyChainController with the centralized API service.
    /// </summary>
    /// <param name="apiService">Service for communicating with the supply chain API.</param>
    public SupplyChainController(ApiService apiService)
    {
        _apiService = apiService;
    }

    // ── Distributors ──────────────────────────────────────────

    /// <summary>
    /// Lists all registered distributors in the supply chain network.
    /// </summary>
    /// <returns>Distributor listing view.</returns>
    public async Task<IActionResult> Distributors()
    {
        var distributors = await _apiService.GetDistributorsAsync();
        return View(distributors);
    }

    /// <summary>
    /// Displays detailed information for a specific distributor, including stock levels.
    /// </summary>
    /// <param name="id">The distributor identifier.</param>
    /// <returns>Distributor detail view with stock data, or 404 if not found.</returns>
    public async Task<IActionResult> DistributorDetail(int id)
    {
        var distributor = await _apiService.GetDistributorByIdAsync(id);
        if (distributor == null) return NotFound();
        ViewBag.Stock = await _apiService.GetDistributorStockAsync(id);
        return View(distributor);
    }

    /// <summary>
    /// Displays the form for registering a new distributor (Distributor role only).
    /// </summary>
    /// <returns>Empty distributor creation form.</returns>
    [HttpGet]
    [RoleAuthFilter("Distributor")]
    public IActionResult CreateDistributor()
    {
        return View();
    }

    /// <summary>
    /// Processes the distributor creation form submission.
    /// </summary>
    /// <param name="dto">The new distributor data.</param>
    /// <returns>Redirect to distributors list on success, or form with errors.</returns>
    [HttpPost]
    [RoleAuthFilter("Distributor")]
    public async Task<IActionResult> CreateDistributor(CreateDistributorDto dto)
    {
        if (!ModelState.IsValid) return View(dto);

        try
        {
            await _apiService.CreateDistributorAsync(dto);
            TempData["Success"] = $"Distributor '{dto.Name}' created successfully.";
            return RedirectToAction("Distributors");
        }
        catch (Exception ex)
        {
            TempData["Error"] = $"Failed to create distributor: {ex.Message}";
            return View(dto);
        }
    }

    /// <summary>
    /// Displays the edit form pre-populated with an existing distributor's data.
    /// </summary>
    /// <param name="id">The distributor identifier to edit.</param>
    /// <returns>Pre-filled edit form or 404 if not found.</returns>
    [HttpGet]
    [RoleAuthFilter("Distributor")]
    public async Task<IActionResult> EditDistributor(int id)
    {
        var distributor = await _apiService.GetDistributorByIdAsync(id);
        if (distributor == null) return NotFound();
        return View(distributor);
    }

    /// <summary>
    /// Processes the distributor update form submission.
    /// </summary>
    /// <param name="id">The distributor identifier.</param>
    /// <param name="dto">The updated distributor data.</param>
    /// <returns>Redirect to distributors list on success.</returns>
    [HttpPost]
    [RoleAuthFilter("Distributor")]
    public async Task<IActionResult> EditDistributor(int id, UpdateDistributorDto dto)
    {
        if (!ModelState.IsValid) return RedirectToAction("EditDistributor", new { id });

        try
        {
            await _apiService.UpdateDistributorAsync(id, dto);
            TempData["Success"] = "Distributor updated successfully.";
            return RedirectToAction("Distributors");
        }
        catch (Exception ex)
        {
            TempData["Error"] = $"Failed to update distributor: {ex.Message}";
            return RedirectToAction("EditDistributor", new { id });
        }
    }

    /// <summary>
    /// Permanently removes a distributor from the system.
    /// </summary>
    /// <param name="id">The distributor identifier to delete.</param>
    /// <returns>Redirect to distributors listing.</returns>
    [HttpPost]
    [RoleAuthFilter("Distributor")]
    public async Task<IActionResult> DeleteDistributor(int id)
    {
        try
        {
            await _apiService.DeleteDistributorAsync(id);
            TempData["Success"] = "Distributor deleted successfully.";
        }
        catch (Exception ex)
        {
            TempData["Error"] = $"Failed to delete distributor: {ex.Message}";
        }
        return RedirectToAction("Distributors");
    }

    // ── Update Distributor Stock ──────────────────────────────

    /// <summary>
    /// Displays the stock management form for a specific distributor.
    /// </summary>
    /// <param name="id">The distributor identifier.</param>
    /// <returns>Stock update form with current levels and blanket selection.</returns>
    [HttpGet]
    [RoleAuthFilter("Distributor")]
    public async Task<IActionResult> UpdateDistributorStock(int id)
    {
        var distributor = await _apiService.GetDistributorByIdAsync(id);
        if (distributor == null) return NotFound();
        ViewBag.Distributor = distributor;
        ViewBag.Stock = await _apiService.GetDistributorStockAsync(id);
        ViewBag.Blankets = await _apiService.GetBlanketsAsync();
        return View();
    }

    /// <summary>
    /// Processes a distributor stock level update for a specific blanket model.
    /// </summary>
    /// <param name="id">The distributor identifier.</param>
    /// <param name="modelId">The blanket model to update stock for.</param>
    /// <param name="quantity">The new stock quantity.</param>
    /// <returns>Redirect back to the stock update form.</returns>
    [HttpPost]
    [RoleAuthFilter("Distributor")]
    public async Task<IActionResult> UpdateDistributorStock(int id, int modelId, int quantity)
    {
        try
        {
            var dto = new UpdateStockDto { ModelId = modelId, Quantity = quantity };
            await _apiService.UpdateDistributorStockAsync(id, dto);
            TempData["Success"] = "Stock updated successfully.";
        }
        catch (Exception ex)
        {
            TempData["Error"] = $"Failed to update stock: {ex.Message}";
        }
        return RedirectToAction("UpdateDistributorStock", new { id });
    }

    // ── Sellers ───────────────────────────────────────────────

    /// <summary>
    /// Lists all registered sellers in the supply chain network.
    /// </summary>
    /// <returns>Sellers listing view.</returns>
    public async Task<IActionResult> Sellers()
    {
        var sellers = await _apiService.GetSellersAsync();
        return View(sellers);
    }

    /// <summary>
    /// Displays detailed information for a specific seller, including stock levels.
    /// </summary>
    /// <param name="id">The seller identifier.</param>
    /// <returns>Seller detail view with stock data, or 404 if not found.</returns>
    public async Task<IActionResult> SellerDetail(int id)
    {
        var seller = await _apiService.GetSellerByIdAsync(id);
        if (seller == null) return NotFound();
        ViewBag.Stock = await _apiService.GetSellerStockAsync(id);
        return View(seller);
    }

    /// <summary>
    /// Displays the form for registering a new seller (Seller role only).
    /// Pre-loads distributors for the parent distributor selection.
    /// </summary>
    /// <returns>Empty seller creation form with distributor dropdown.</returns>
    [HttpGet]
    [RoleAuthFilter("Seller")]
    public async Task<IActionResult> CreateSeller()
    {
        ViewBag.Distributors = await _apiService.GetDistributorsAsync();
        return View();
    }

    /// <summary>
    /// Processes the seller creation form submission.
    /// </summary>
    /// <param name="dto">The new seller data including parent distributor.</param>
    /// <returns>Redirect to sellers list on success, or form with errors.</returns>
    [HttpPost]
    [RoleAuthFilter("Seller")]
    public async Task<IActionResult> CreateSeller(CreateSellerDto dto)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.Distributors = await _apiService.GetDistributorsAsync();
            return View(dto);
        }

        try
        {
            await _apiService.CreateSellerAsync(dto);
            TempData["Success"] = $"Seller '{dto.Name}' created successfully.";
            return RedirectToAction("Sellers");
        }
        catch (Exception ex)
        {
            TempData["Error"] = $"Failed to create seller: {ex.Message}";
            ViewBag.Distributors = await _apiService.GetDistributorsAsync();
            return View(dto);
        }
    }

    /// <summary>
    /// Displays the edit form pre-populated with an existing seller's data.
    /// </summary>
    /// <param name="id">The seller identifier to edit.</param>
    /// <returns>Pre-filled edit form or 404 if not found.</returns>
    [HttpGet]
    [RoleAuthFilter("Seller")]
    public async Task<IActionResult> EditSeller(int id)
    {
        var seller = await _apiService.GetSellerByIdAsync(id);
        if (seller == null) return NotFound();
        ViewBag.Distributors = await _apiService.GetDistributorsAsync();
        return View(seller);
    }

    /// <summary>
    /// Processes the seller update form submission.
    /// </summary>
    /// <param name="id">The seller identifier.</param>
    /// <param name="dto">The updated seller data.</param>
    /// <returns>Redirect to sellers list on success.</returns>
    [HttpPost]
    [RoleAuthFilter("Seller")]
    public async Task<IActionResult> EditSeller(int id, UpdateSellerDto dto)
    {
        if (!ModelState.IsValid) return RedirectToAction("EditSeller", new { id });

        try
        {
            await _apiService.UpdateSellerAsync(id, dto);
            TempData["Success"] = "Seller updated successfully.";
            return RedirectToAction("Sellers");
        }
        catch (Exception ex)
        {
            TempData["Error"] = $"Failed to update seller: {ex.Message}";
            return RedirectToAction("EditSeller", new { id });
        }
    }

    /// <summary>
    /// Permanently removes a seller from the system.
    /// </summary>
    /// <param name="id">The seller identifier to delete.</param>
    /// <returns>Redirect to sellers listing.</returns>
    [HttpPost]
    [RoleAuthFilter("Seller")]
    public async Task<IActionResult> DeleteSeller(int id)
    {
        try
        {
            await _apiService.DeleteSellerAsync(id);
            TempData["Success"] = "Seller deleted successfully.";
        }
        catch (Exception ex)
        {
            TempData["Error"] = $"Failed to delete seller: {ex.Message}";
        }
        return RedirectToAction("Sellers");
    }

    // ── Update Seller Stock ───────────────────────────────────

    /// <summary>
    /// Displays the stock management form for a specific seller.
    /// </summary>
    /// <param name="id">The seller identifier.</param>
    /// <returns>Stock update form with current levels and blanket selection.</returns>
    [HttpGet]
    [RoleAuthFilter("Seller")]
    public async Task<IActionResult> UpdateSellerStock(int id)
    {
        var seller = await _apiService.GetSellerByIdAsync(id);
        if (seller == null) return NotFound();
        ViewBag.Seller = seller;
        ViewBag.Stock = await _apiService.GetSellerStockAsync(id);
        ViewBag.Blankets = await _apiService.GetBlanketsAsync();
        return View();
    }

    /// <summary>
    /// Processes a seller stock level update for a specific blanket model.
    /// </summary>
    /// <param name="id">The seller identifier.</param>
    /// <param name="modelId">The blanket model to update stock for.</param>
    /// <param name="quantity">The new stock quantity.</param>
    /// <returns>Redirect back to the stock update form.</returns>
    [HttpPost]
    [RoleAuthFilter("Seller")]
    public async Task<IActionResult> UpdateSellerStock(int id, int modelId, int quantity)
    {
        try
        {
            var dto = new UpdateStockDto { ModelId = modelId, Quantity = quantity };
            await _apiService.UpdateSellerStockAsync(id, dto);
            TempData["Success"] = "Stock updated successfully.";
        }
        catch (Exception ex)
        {
            TempData["Error"] = $"Failed to update stock: {ex.Message}";
        }
        return RedirectToAction("UpdateSellerStock", new { id });
    }

    // ── Update Manufacturer Stock ─────────────────────────────

    /// <summary>
    /// Displays the manufacturer stock management form.
    /// </summary>
    /// <returns>Stock update form with current manufacturer stock and blanket selection.</returns>
    [HttpGet]
    [RoleAuthFilter("Manufacturer")]
    public async Task<IActionResult> UpdateManufacturerStock()
    {
        ViewBag.Stock = await _apiService.GetManufacturerStockAsync();
        ViewBag.Blankets = await _apiService.GetBlanketsAsync();
        return View();
    }

    /// <summary>
    /// Processes a manufacturer stock level update for a specific blanket model.
    /// </summary>
    /// <param name="modelId">The blanket model to update stock for.</param>
    /// <param name="quantity">The new stock quantity.</param>
    /// <returns>Redirect back to the manufacturer stock form.</returns>
    [HttpPost]
    [RoleAuthFilter("Manufacturer")]
    public async Task<IActionResult> UpdateManufacturerStock(int modelId, int quantity)
    {
        try
        {
            await _apiService.UpdateManufacturerStockAsync(modelId, quantity);
            TempData["Success"] = "Manufacturer stock updated successfully.";
        }
        catch (Exception ex)
        {
            TempData["Error"] = $"Failed to update stock: {ex.Message}";
        }
        return RedirectToAction("UpdateManufacturerStock");
    }

    /// <summary>
    /// Displays the consolidated stock overview across all supply chain levels
    /// (manufacturer, distributors, and sellers).
    /// </summary>
    /// <returns>Stock overview view with data from all three tiers.</returns>
    public async Task<IActionResult> Stock()
    {
        ViewBag.ManufacturerStock = await _apiService.GetManufacturerStockAsync();
        ViewBag.Distributors = await _apiService.GetDistributorsAsync();
        ViewBag.Sellers = await _apiService.GetSellersAsync();
        return View();
    }
}
