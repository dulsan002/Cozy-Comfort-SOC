using Microsoft.AspNetCore.Mvc;
using CozyComfort.Client.Web.Services;
using CozyComfort.Client.Web.Filters;

namespace CozyComfort.Client.Web.Controllers;

/// <summary>
/// Main dashboard controller that renders role-specific views.
/// Each supply chain role (Manufacturer, Distributor, Seller) receives
/// a tailored dashboard with relevant data from the API services.
/// </summary>
[RoleAuthFilter]
public class HomeController : Controller
{
    private readonly ApiService _apiService;
    private readonly ILogger<HomeController> _logger;

    /// <summary>
    /// Initialises the HomeController with required dependencies.
    /// </summary>
    /// <param name="apiService">Centralized API service for consuming supply chain REST endpoints.</param>
    /// <param name="logger">Logger for capturing diagnostic information.</param>
    public HomeController(ApiService apiService, ILogger<HomeController> logger)
    {
        _apiService = apiService;
        _logger = logger;
    }

    /// <summary>
    /// Renders the appropriate role-specific dashboard.
    /// Loads blankets, orders, stock, materials, and capacity data
    /// depending on the authenticated user's role.
    /// </summary>
    /// <returns>Role-specific dashboard view with populated ViewBag data.</returns>
    public async Task<IActionResult> Index()
    {
        var role = HttpContext.Session.GetString("UserRole");

        try
        {
            switch (role)
            {
                case "Manufacturer":
                    ViewBag.Blankets = await _apiService.GetBlanketsAsync();
                    ViewBag.ManufacturerOrders = await _apiService.GetManufacturerOrdersAsync();
                    ViewBag.ManufacturerStocks = await _apiService.GetManufacturerStockAsync();
                    ViewBag.Materials = await _apiService.GetMaterialsAsync();
                    ViewBag.Capacities = await _apiService.GetProductionCapacityAsync();
                    return View("ManufacturerDashboard");

                case "Distributor":
                    ViewBag.Blankets = await _apiService.GetBlanketsAsync();
                    ViewBag.Distributors = await _apiService.GetDistributorsAsync();
                    ViewBag.DistributorOrders = await _apiService.GetDistributorOrdersAsync();
                    return View("DistributorDashboard");

                case "Seller":
                    ViewBag.Blankets = await _apiService.GetBlanketsAsync();
                    ViewBag.Sellers = await _apiService.GetSellersAsync();
                    ViewBag.Orders = await _apiService.GetCustomerOrdersAsync();
                    return View("SellerDashboard");

                default:
                    return RedirectToAction("Login", "Account");
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to load dashboard data for role '{Role}'. " +
                "Verify that the API is running on http://localhost:5000", role);

            ViewBag.Error = "Unable to connect to the API. Please ensure the API is running on http://localhost:5000";
            ViewBag.Blankets = new List<CozyComfort.Common.DTOs.BlanketModelDto>();
            ViewBag.Distributors = new List<CozyComfort.Common.DTOs.DistributorDto>();
            ViewBag.Sellers = new List<CozyComfort.Common.DTOs.SellerDto>();
            ViewBag.Orders = new List<CozyComfort.Common.DTOs.CustomerOrderDto>();
            ViewBag.ManufacturerOrders = new List<CozyComfort.Common.DTOs.ManufacturerOrderDto>();
            ViewBag.DistributorOrders = new List<CozyComfort.Common.DTOs.DistributorOrderDto>();
            ViewBag.ManufacturerStocks = new List<CozyComfort.Common.DTOs.StockLevelDto>();
            ViewBag.Materials = new List<CozyComfort.Common.DTOs.MaterialDto>();
            ViewBag.Capacities = new List<CozyComfort.Common.DTOs.ProductionCapacityDto>();

            return role switch
            {
                "Manufacturer" => View("ManufacturerDashboard"),
                "Distributor" => View("DistributorDashboard"),
                _ => View("SellerDashboard"),
            };
        }
    }

    /// <summary>
    /// Renders the global error page for unhandled exceptions.
    /// </summary>
    /// <returns>Generic error view.</returns>
    public IActionResult Error()
    {
        return View();
    }
}
