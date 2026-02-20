using CozyComfort.API.Interfaces;
using CozyComfort.Common.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace CozyComfort.API.Controllers;

/// <summary>
/// API controller exposing seller service operations as RESTful endpoints.
/// Handles seller CRUD, stock management, customer orders, and supply chain availability checks.
/// This is the primary entry point for the order fulfillment flow.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class SellerController : ControllerBase
{
    private readonly ISellerService _sellerService;
    private readonly ILogger<SellerController> _logger;

    public SellerController(ISellerService sellerService, ILogger<SellerController> logger)
    {
        _sellerService = sellerService;
        _logger = logger;
    }

    /// <summary>
    /// Retrieves all active sellers, optionally filtered by distributor.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<SellerDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<IEnumerable<SellerDto>>>> GetAll([FromQuery] int? distributorId = null)
    {
        var sellers = await _sellerService.GetAllSellersAsync(distributorId);
        return Ok(ApiResponse<IEnumerable<SellerDto>>.SuccessResponse(sellers));
    }

    /// <summary>
    /// Retrieves a specific seller by ID.
    /// </summary>
    [HttpGet("{sellerId:int}")]
    [ProducesResponseType(typeof(ApiResponse<SellerDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<SellerDto>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<SellerDto>>> GetById(int sellerId)
    {
        var seller = await _sellerService.GetSellerByIdAsync(sellerId);
        if (seller == null)
            return NotFound(ApiResponse<SellerDto>.ErrorResponse($"Seller #{sellerId} not found"));

        return Ok(ApiResponse<SellerDto>.SuccessResponse(seller));
    }

    /// <summary>
    /// Creates a new seller.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<SellerDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<SellerDto>), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiResponse<SellerDto>>> Create([FromBody] CreateSellerDto dto)
    {
        try
        {
            var seller = await _sellerService.CreateSellerAsync(dto);
            return CreatedAtAction(nameof(GetById), new { sellerId = seller.SellerId },
                ApiResponse<SellerDto>.SuccessResponse(seller, "Seller created successfully"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating seller");
            return BadRequest(ApiResponse<SellerDto>.ErrorResponse(ex.Message));
        }
    }

    /// <summary>
    /// Updates an existing seller.
    /// </summary>
    [HttpPut("{sellerId:int}")]
    [ProducesResponseType(typeof(ApiResponse<SellerDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<SellerDto>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<SellerDto>>> Update(int sellerId, [FromBody] UpdateSellerDto dto)
    {
        var seller = await _sellerService.UpdateSellerAsync(sellerId, dto);
        if (seller == null)
            return NotFound(ApiResponse<SellerDto>.ErrorResponse($"Seller #{sellerId} not found"));

        return Ok(ApiResponse<SellerDto>.SuccessResponse(seller, "Seller updated successfully"));
    }

    /// <summary>
    /// Soft-deletes a seller.
    /// </summary>
    [HttpDelete("{sellerId:int}")]
    [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<bool>>> Delete(int sellerId)
    {
        var result = await _sellerService.DeleteSellerAsync(sellerId);
        if (!result)
            return NotFound(ApiResponse<bool>.ErrorResponse($"Seller #{sellerId} not found"));

        return Ok(ApiResponse<bool>.SuccessResponse(true, "Seller deleted successfully"));
    }

    /// <summary>
    /// Retrieves all stock levels for a seller.
    /// </summary>
    [HttpGet("{sellerId:int}/stock")]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<StockLevelDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<IEnumerable<StockLevelDto>>>> GetStockLevels(int sellerId)
    {
        var stock = await _sellerService.GetStockLevelsAsync(sellerId);
        return Ok(ApiResponse<IEnumerable<StockLevelDto>>.SuccessResponse(stock));
    }

    /// <summary>
    /// Updates stock for a seller.
    /// </summary>
    [HttpPut("{sellerId:int}/stock")]
    [ProducesResponseType(typeof(ApiResponse<StockLevelDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<StockLevelDto>>> UpdateStock(int sellerId, [FromBody] UpdateStockDto dto)
    {
        var stock = await _sellerService.UpdateStockAsync(sellerId, dto);
        if (stock == null)
            return NotFound(ApiResponse<StockLevelDto>.ErrorResponse("Cannot update stock"));

        return Ok(ApiResponse<StockLevelDto>.SuccessResponse(stock, "Stock updated successfully"));
    }

    /// <summary>
    /// Retrieves all customer orders, optionally filtered by seller.
    /// </summary>
    [HttpGet("orders")]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<CustomerOrderDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<IEnumerable<CustomerOrderDto>>>> GetAllOrders([FromQuery] int? sellerId = null)
    {
        var orders = await _sellerService.GetAllOrdersAsync(sellerId);
        return Ok(ApiResponse<IEnumerable<CustomerOrderDto>>.SuccessResponse(orders));
    }

    /// <summary>
    /// Retrieves a specific customer order.
    /// </summary>
    [HttpGet("orders/{orderId:int}")]
    [ProducesResponseType(typeof(ApiResponse<CustomerOrderDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<CustomerOrderDto>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<CustomerOrderDto>>> GetOrderById(int orderId)
    {
        var order = await _sellerService.GetOrderByIdAsync(orderId);
        if (order == null)
            return NotFound(ApiResponse<CustomerOrderDto>.ErrorResponse($"Customer order #{orderId} not found"));

        return Ok(ApiResponse<CustomerOrderDto>.SuccessResponse(order));
    }

    /// <summary>
    /// Places a new customer order and triggers the SOA supply chain fulfillment flow.
    /// This endpoint demonstrates the complete service orchestration:
    /// Seller -> Distributor -> Manufacturer
    /// </summary>
    [HttpPost("orders")]
    [ProducesResponseType(typeof(ApiResponse<OrderFulfillmentResultDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<OrderFulfillmentResultDto>), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiResponse<OrderFulfillmentResultDto>>> PlaceOrder([FromBody] CreateCustomerOrderDto dto)
    {
        try
        {
            var result = await _sellerService.PlaceOrderAsync(dto);
            return CreatedAtAction(nameof(GetOrderById), new { orderId = result.CustomerOrder.OrderId },
                ApiResponse<OrderFulfillmentResultDto>.SuccessResponse(result,
                    "Order placed and supply chain fulfillment initiated"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error placing customer order");
            return BadRequest(ApiResponse<OrderFulfillmentResultDto>.ErrorResponse(ex.Message));
        }
    }

    /// <summary>
    /// Updates the status of a customer order.
    /// </summary>
    [HttpPatch("orders/{orderId:int}/status")]
    [ProducesResponseType(typeof(ApiResponse<CustomerOrderDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<CustomerOrderDto>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<CustomerOrderDto>>> UpdateOrderStatus(int orderId, [FromBody] UpdateOrderStatusDto dto)
    {
        var order = await _sellerService.UpdateOrderStatusAsync(orderId, dto);
        if (order == null)
            return NotFound(ApiResponse<CustomerOrderDto>.ErrorResponse($"Customer order #{orderId} not found"));

        return Ok(ApiResponse<CustomerOrderDto>.SuccessResponse(order, "Order status updated"));
    }

    /// <summary>
    /// Checks stock availability across the entire supply chain for a specific model.
    /// Returns availability at seller, distributor, and manufacturer levels.
    /// </summary>
    [HttpGet("{sellerId:int}/availability/{modelId:int}")]
    [ProducesResponseType(typeof(ApiResponse<StockAvailabilityDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<StockAvailabilityDto>>> CheckAvailability(
        int sellerId, int modelId, [FromQuery] int quantity = 1)
    {
        try
        {
            var availability = await _sellerService.CheckAvailabilityAsync(sellerId, modelId, quantity);
            return Ok(ApiResponse<StockAvailabilityDto>.SuccessResponse(availability));
        }
        catch (ArgumentException ex)
        {
            return NotFound(ApiResponse<StockAvailabilityDto>.ErrorResponse(ex.Message));
        }
    }
}
