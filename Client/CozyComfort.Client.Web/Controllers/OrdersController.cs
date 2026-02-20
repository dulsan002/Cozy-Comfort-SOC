using Microsoft.AspNetCore.Mvc;
using CozyComfort.Client.Web.Services;
using CozyComfort.Common.DTOs;
using CozyComfort.Client.Web.Filters;

namespace CozyComfort.Client.Web.Controllers;

/// <summary>
/// MVC controller for managing orders at all supply chain levels.
/// Handles customer orders (Seller), distributor orders, and manufacturer orders,
/// as well as order placement with stock validation and status updates.
/// </summary>
[RoleAuthFilter]
public class OrdersController : Controller
{
    private readonly ApiService _apiService;

    /// <summary>
    /// Initialises the OrdersController with the centralized API service.
    /// </summary>
    /// <param name="apiService">Service for communicating with the supply chain API.</param>
    public OrdersController(ApiService apiService)
    {
        _apiService = apiService;
    }

    /// <summary>
    /// Lists all customer orders placed through sellers.
    /// </summary>
    /// <returns>Customer orders listing view.</returns>
    public async Task<IActionResult> Index()
    {
        var orders = await _apiService.GetCustomerOrdersAsync();
        return View(orders);
    }

    /// <summary>
    /// Lists all orders between sellers and distributors.
    /// </summary>
    /// <returns>Distributor orders listing view.</returns>
    public async Task<IActionResult> DistributorOrders()
    {
        var orders = await _apiService.GetDistributorOrdersAsync();
        return View(orders);
    }

    /// <summary>
    /// Lists all orders between distributors and the manufacturer.
    /// </summary>
    /// <returns>Manufacturer orders listing view.</returns>
    public async Task<IActionResult> ManufacturerOrders()
    {
        var orders = await _apiService.GetManufacturerOrdersAsync();
        return View(orders);
    }

    // ── Update Order Status ───────────────────────────────────

    /// <summary>
    /// Updates the status of a customer order (Seller role only).
    /// </summary>
    /// <param name="orderId">The customer order identifier.</param>
    /// <param name="status">The new status value (e.g., Confirmed, Shipped, Delivered).</param>
    /// <returns>Redirect to customer orders listing.</returns>
    [HttpPost]
    [RoleAuthFilter("Seller")]
    public async Task<IActionResult> UpdateCustomerOrderStatus(int orderId, string status)
    {
        try
        {
            var dto = new UpdateOrderStatusDto { Status = status };
            await _apiService.UpdateCustomerOrderStatusAsync(orderId, dto);
            TempData["Success"] = $"Order status updated to '{status}'.";
        }
        catch (Exception ex)
        {
            TempData["Error"] = $"Failed to update status: {ex.Message}";
        }
        return RedirectToAction("Index");
    }

    /// <summary>
    /// Updates the status of a distributor order (Distributor role only).
    /// </summary>
    /// <param name="orderId">The distributor order identifier.</param>
    /// <param name="status">The new status value.</param>
    /// <returns>Redirect to distributor orders listing.</returns>
    [HttpPost]
    [RoleAuthFilter("Distributor")]
    public async Task<IActionResult> UpdateDistributorOrderStatus(int orderId, string status)
    {
        try
        {
            var dto = new UpdateOrderStatusDto { Status = status };
            await _apiService.UpdateDistributorOrderStatusAsync(orderId, dto);
            TempData["Success"] = $"Order status updated to '{status}'.";
        }
        catch (Exception ex)
        {
            TempData["Error"] = $"Failed to update status: {ex.Message}";
        }
        return RedirectToAction("DistributorOrders");
    }

    /// <summary>
    /// Updates the status of a manufacturer order (Manufacturer role only).
    /// </summary>
    /// <param name="orderId">The manufacturer order identifier.</param>
    /// <param name="status">The new status value.</param>
    /// <returns>Redirect to manufacturer orders listing.</returns>
    [HttpPost]
    [RoleAuthFilter("Manufacturer")]
    public async Task<IActionResult> UpdateManufacturerOrderStatus(int orderId, string status)
    {
        try
        {
            var dto = new UpdateOrderStatusDto { Status = status };
            await _apiService.UpdateManufacturerOrderStatusAsync(orderId, dto);
            TempData["Success"] = $"Order status updated to '{status}'.";
        }
        catch (Exception ex)
        {
            TempData["Error"] = $"Failed to update status: {ex.Message}";
        }
        return RedirectToAction("ManufacturerOrders");
    }

    // ── Place Distributor Order ───────────────────────────────

    /// <summary>
    /// Displays the form for a distributor to place an order with the manufacturer.
    /// </summary>
    /// <returns>Order placement form with distributor and blanket selection.</returns>
    [HttpGet]
    [RoleAuthFilter("Distributor")]
    public async Task<IActionResult> PlaceDistributorOrder()
    {
        ViewBag.Distributors = await _apiService.GetDistributorsAsync();
        ViewBag.Blankets = await _apiService.GetBlanketsAsync();
        return View();
    }

    /// <summary>
    /// Processes a distributor-to-manufacturer order placement.
    /// Builds order items from the submitted arrays and creates the order via API.
    /// </summary>
    /// <param name="distributorId">The distributor placing the order.</param>
    /// <param name="modelIds">Array of blanket model identifiers.</param>
    /// <param name="quantities">Corresponding quantities for each model.</param>
    /// <param name="notes">Optional order notes.</param>
    /// <returns>Redirect to manufacturer orders on success.</returns>
    [HttpPost]
    [RoleAuthFilter("Distributor")]
    public async Task<IActionResult> PlaceDistributorOrder(int distributorId, int[] modelIds, int[] quantities, string? notes)
    {
        var items = new List<CreateOrderItemDto>();
        for (int i = 0; i < modelIds.Length; i++)
        {
            if (modelIds[i] > 0 && quantities[i] > 0)
                items.Add(new CreateOrderItemDto { ModelId = modelIds[i], Quantity = quantities[i] });
        }

        var dto = new CreateManufacturerOrderDto
        {
            DistributorId = distributorId,
            Notes = notes,
            Items = items
        };

        try
        {
            await _apiService.CreateManufacturerOrderAsync(dto);
            TempData["Success"] = "Order placed to manufacturer successfully.";
            return RedirectToAction("ManufacturerOrders");
        }
        catch (Exception ex)
        {
            TempData["Error"] = $"Failed to place order: {ex.Message}";
            return RedirectToAction("PlaceDistributorOrder");
        }
    }

    // ── Place Order (Customer) ────────────────────────────────

    /// <summary>
    /// Displays the customer order placement form.
    /// Pre-loads sellers, blankets, and real-time stock data for validation.
    /// </summary>
    /// <returns>Order form with dynamic stock availability information.</returns>
    [HttpGet]
    public async Task<IActionResult> PlaceOrder()
    {
        var sellers = await _apiService.GetSellersAsync();
        ViewBag.Sellers = sellers;
        ViewBag.Blankets = await _apiService.GetBlanketsAsync();

        // Build a dictionary of seller stock: { sellerId: { modelId: quantity } }
        var sellerStock = new Dictionary<int, Dictionary<int, int>>();
        foreach (var s in sellers)
        {
            var stock = await _apiService.GetSellerStockAsync(s.SellerId);
            sellerStock[s.SellerId] = stock.ToDictionary(x => x.ModelId, x => x.Quantity);
        }
        ViewBag.SellerStock = System.Text.Json.JsonSerializer.Serialize(sellerStock);
        return View();
    }

    /// <summary>
    /// Processes a customer order with server-side stock validation.
    /// Validates that requested quantities do not exceed seller stock before
    /// forwarding the order to the supply chain fulfillment pipeline.
    /// </summary>
    /// <param name="sellerId">The seller fulfilling the order.</param>
    /// <param name="customerName">Customer's full name.</param>
    /// <param name="customerEmail">Customer's email address.</param>
    /// <param name="customerPhone">Customer's phone number.</param>
    /// <param name="shippingAddress">Delivery address.</param>
    /// <param name="modelIds">Array of blanket model identifiers.</param>
    /// <param name="quantities">Corresponding quantities for each model.</param>
    /// <returns>OrderResult view on success, or redirect with error messages.</returns>
    [HttpPost]
    public async Task<IActionResult> PlaceOrder(
        int sellerId, string customerName, string customerEmail,
        string customerPhone, string shippingAddress,
        int[] modelIds, int[] quantities)
    {
        // Server-side stock validation
        var sellerStock = await _apiService.GetSellerStockAsync(sellerId);
        var stockLookup = sellerStock.ToDictionary(x => x.ModelId, x => x.Quantity);
        var validationErrors = new List<string>();

        var items = new List<CreateOrderItemDto>();
        for (int i = 0; i < modelIds.Length; i++)
        {
            if (modelIds[i] > 0 && quantities[i] > 0)
            {
                var available = stockLookup.GetValueOrDefault(modelIds[i], 0);
                if (quantities[i] > available)
                {
                    var blankets = await _apiService.GetBlanketsAsync();
                    var name = blankets.FirstOrDefault(b => b.ModelId == modelIds[i])?.Name ?? $"Model #{modelIds[i]}";
                    validationErrors.Add($"{name}: requested {quantities[i]} but only {available} in stock");
                }
                items.Add(new CreateOrderItemDto
                {
                    ModelId = modelIds[i],
                    Quantity = quantities[i]
                });
            }
        }

        if (validationErrors.Any())
        {
            TempData["Error"] = "Order exceeds available stock: " + string.Join("; ", validationErrors);
            return RedirectToAction("PlaceOrder");
        }

        if (!items.Any())
        {
            TempData["Error"] = "Please select at least one item with quantity > 0.";
            return RedirectToAction("PlaceOrder");
        }

        var orderDto = new CreateCustomerOrderDto
        {
            SellerId = sellerId,
            CustomerName = customerName,
            CustomerEmail = customerEmail,
            CustomerPhone = customerPhone,
            ShippingAddress = shippingAddress,
            Items = items
        };

        try
        {
            var result = await _apiService.PlaceOrderAsync(orderDto);
            return View("OrderResult", result);
        }
        catch (Exception ex)
        {
            TempData["Error"] = $"Order failed: {ex.Message}";
            return RedirectToAction("PlaceOrder");
        }
    }

    /// <summary>
    /// Displays the stock availability checker form.
    /// </summary>
    /// <returns>Availability check form with seller and blanket dropdowns.</returns>
    [HttpGet]
    public async Task<IActionResult> CheckAvailability()
    {
        ViewBag.Sellers = await _apiService.GetSellersAsync();
        ViewBag.Blankets = await _apiService.GetBlanketsAsync();
        return View();
    }

    /// <summary>
    /// Checks stock availability across the entire supply chain
    /// (seller → distributor → manufacturer) for a given product and quantity.
    /// </summary>
    /// <param name="sellerId">The seller to check stock for.</param>
    /// <param name="modelId">The blanket model identifier.</param>
    /// <param name="quantity">The desired quantity.</param>
    /// <returns>Availability check view with results.</returns>
    [HttpPost]
    public async Task<IActionResult> CheckAvailability(int sellerId, int modelId, int quantity)
    {
        ViewBag.Sellers = await _apiService.GetSellersAsync();
        ViewBag.Blankets = await _apiService.GetBlanketsAsync();

        var result = await _apiService.CheckAvailabilityAsync(sellerId, modelId, quantity);
        ViewBag.AvailabilityResult = result;
        return View();
    }
}
