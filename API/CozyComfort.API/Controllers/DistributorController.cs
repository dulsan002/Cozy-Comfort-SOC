using CozyComfort.API.Interfaces;
using CozyComfort.Common.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace CozyComfort.API.Controllers;

/// <summary>
/// API controller exposing distributor service operations as RESTful endpoints.
/// Handles distributor CRUD, stock management, order processing, and supply chain queries.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class DistributorController : ControllerBase
{
    private readonly IDistributorService _distributorService;
    private readonly ILogger<DistributorController> _logger;

    public DistributorController(IDistributorService distributorService, ILogger<DistributorController> logger)
    {
        _distributorService = distributorService;
        _logger = logger;
    }

    /// <summary>
    /// Retrieves all active distributors.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<DistributorDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<IEnumerable<DistributorDto>>>> GetAll()
    {
        var distributors = await _distributorService.GetAllDistributorsAsync();
        return Ok(ApiResponse<IEnumerable<DistributorDto>>.SuccessResponse(distributors));
    }

    /// <summary>
    /// Retrieves a specific distributor by ID.
    /// </summary>
    [HttpGet("{distributorId:int}")]
    [ProducesResponseType(typeof(ApiResponse<DistributorDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<DistributorDto>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<DistributorDto>>> GetById(int distributorId)
    {
        var distributor = await _distributorService.GetDistributorByIdAsync(distributorId);
        if (distributor == null)
            return NotFound(ApiResponse<DistributorDto>.ErrorResponse($"Distributor #{distributorId} not found"));

        return Ok(ApiResponse<DistributorDto>.SuccessResponse(distributor));
    }

    /// <summary>
    /// Creates a new distributor.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<DistributorDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<DistributorDto>), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiResponse<DistributorDto>>> Create([FromBody] CreateDistributorDto dto)
    {
        try
        {
            var distributor = await _distributorService.CreateDistributorAsync(dto);
            return CreatedAtAction(nameof(GetById), new { distributorId = distributor.DistributorId },
                ApiResponse<DistributorDto>.SuccessResponse(distributor, "Distributor created successfully"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating distributor");
            return BadRequest(ApiResponse<DistributorDto>.ErrorResponse(ex.Message));
        }
    }

    /// <summary>
    /// Updates an existing distributor.
    /// </summary>
    [HttpPut("{distributorId:int}")]
    [ProducesResponseType(typeof(ApiResponse<DistributorDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<DistributorDto>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<DistributorDto>>> Update(int distributorId, [FromBody] UpdateDistributorDto dto)
    {
        var distributor = await _distributorService.UpdateDistributorAsync(distributorId, dto);
        if (distributor == null)
            return NotFound(ApiResponse<DistributorDto>.ErrorResponse($"Distributor #{distributorId} not found"));

        return Ok(ApiResponse<DistributorDto>.SuccessResponse(distributor, "Distributor updated successfully"));
    }

    /// <summary>
    /// Soft-deletes a distributor.
    /// </summary>
    [HttpDelete("{distributorId:int}")]
    [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<bool>>> Delete(int distributorId)
    {
        var result = await _distributorService.DeleteDistributorAsync(distributorId);
        if (!result)
            return NotFound(ApiResponse<bool>.ErrorResponse($"Distributor #{distributorId} not found"));

        return Ok(ApiResponse<bool>.SuccessResponse(true, "Distributor deleted successfully"));
    }

    /// <summary>
    /// Retrieves all stock levels for a distributor.
    /// </summary>
    [HttpGet("{distributorId:int}/stock")]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<StockLevelDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<IEnumerable<StockLevelDto>>>> GetStockLevels(int distributorId)
    {
        var stock = await _distributorService.GetStockLevelsAsync(distributorId);
        return Ok(ApiResponse<IEnumerable<StockLevelDto>>.SuccessResponse(stock));
    }

    /// <summary>
    /// Retrieves stock level for a specific model at a distributor.
    /// </summary>
    [HttpGet("{distributorId:int}/stock/{modelId:int}")]
    [ProducesResponseType(typeof(ApiResponse<StockLevelDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<StockLevelDto>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<StockLevelDto>>> GetStockLevel(int distributorId, int modelId)
    {
        var stock = await _distributorService.GetStockLevelAsync(distributorId, modelId);
        if (stock == null)
            return NotFound(ApiResponse<StockLevelDto>.ErrorResponse("Stock record not found"));

        return Ok(ApiResponse<StockLevelDto>.SuccessResponse(stock));
    }

    /// <summary>
    /// Updates stock for a distributor.
    /// </summary>
    [HttpPut("{distributorId:int}/stock")]
    [ProducesResponseType(typeof(ApiResponse<StockLevelDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<StockLevelDto>>> UpdateStock(int distributorId, [FromBody] UpdateStockDto dto)
    {
        var stock = await _distributorService.UpdateStockAsync(distributorId, dto);
        if (stock == null)
            return NotFound(ApiResponse<StockLevelDto>.ErrorResponse("Cannot update stock"));

        return Ok(ApiResponse<StockLevelDto>.SuccessResponse(stock, "Stock updated successfully"));
    }

    /// <summary>
    /// Retrieves all distributor orders, optionally filtered by distributor.
    /// </summary>
    [HttpGet("orders")]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<DistributorOrderDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<IEnumerable<DistributorOrderDto>>>> GetAllOrders([FromQuery] int? distributorId = null)
    {
        var orders = await _distributorService.GetAllOrdersAsync(distributorId);
        return Ok(ApiResponse<IEnumerable<DistributorOrderDto>>.SuccessResponse(orders));
    }

    /// <summary>
    /// Retrieves a specific distributor order.
    /// </summary>
    [HttpGet("orders/{orderId:int}")]
    [ProducesResponseType(typeof(ApiResponse<DistributorOrderDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<DistributorOrderDto>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<DistributorOrderDto>>> GetOrderById(int orderId)
    {
        var order = await _distributorService.GetOrderByIdAsync(orderId);
        if (order == null)
            return NotFound(ApiResponse<DistributorOrderDto>.ErrorResponse($"Distributor order #{orderId} not found"));

        return Ok(ApiResponse<DistributorOrderDto>.SuccessResponse(order));
    }

    /// <summary>
    /// Creates a new distributor order (from seller).
    /// </summary>
    [HttpPost("orders")]
    [ProducesResponseType(typeof(ApiResponse<DistributorOrderDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<DistributorOrderDto>), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiResponse<DistributorOrderDto>>> CreateOrder([FromBody] CreateDistributorOrderDto dto)
    {
        try
        {
            var order = await _distributorService.ProcessOrderAsync(dto);
            return CreatedAtAction(nameof(GetOrderById), new { orderId = order.OrderId },
                ApiResponse<DistributorOrderDto>.SuccessResponse(order, "Distributor order created successfully"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing distributor order");
            return BadRequest(ApiResponse<DistributorOrderDto>.ErrorResponse(ex.Message));
        }
    }

    /// <summary>
    /// Updates the status of a distributor order.
    /// </summary>
    [HttpPatch("orders/{orderId:int}/status")]
    [ProducesResponseType(typeof(ApiResponse<DistributorOrderDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<DistributorOrderDto>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<DistributorOrderDto>>> UpdateOrderStatus(int orderId, [FromBody] UpdateOrderStatusDto dto)
    {
        var order = await _distributorService.UpdateOrderStatusAsync(orderId, dto);
        if (order == null)
            return NotFound(ApiResponse<DistributorOrderDto>.ErrorResponse($"Distributor order #{orderId} not found"));

        return Ok(ApiResponse<DistributorOrderDto>.SuccessResponse(order, "Order status updated successfully"));
    }

    /// <summary>
    /// Checks stock availability across the supply chain.
    /// </summary>
    [HttpGet("{distributorId:int}/availability/{modelId:int}")]
    [ProducesResponseType(typeof(ApiResponse<StockAvailabilityDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<StockAvailabilityDto>>> CheckAvailability(
        int distributorId, int modelId, [FromQuery] int quantity = 1)
    {
        try
        {
            var availability = await _distributorService.CheckAvailabilityAsync(distributorId, modelId, quantity);
            return Ok(ApiResponse<StockAvailabilityDto>.SuccessResponse(availability));
        }
        catch (ArgumentException ex)
        {
            return NotFound(ApiResponse<StockAvailabilityDto>.ErrorResponse(ex.Message));
        }
    }
}
