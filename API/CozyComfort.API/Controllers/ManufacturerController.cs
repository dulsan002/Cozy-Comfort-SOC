using CozyComfort.API.Interfaces;
using CozyComfort.Common.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace CozyComfort.API.Controllers;

/// <summary>
/// API controller exposing manufacturer service operations as RESTful endpoints.
/// Handles blanket catalog management, materials, production capacity, and stock.
/// 
/// SOA Endpoint: This controller acts as the service endpoint for the
/// Manufacturer Service, providing standardized HTTP-based access.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class ManufacturerController : ControllerBase
{
    private readonly IManufacturerService _manufacturerService;
    private readonly ILogger<ManufacturerController> _logger;

    public ManufacturerController(IManufacturerService manufacturerService, ILogger<ManufacturerController> logger)
    {
        _manufacturerService = manufacturerService;
        _logger = logger;
    }

    /// <summary>
    /// Retrieves all active blanket models in the catalog.
    /// </summary>
    /// <returns>List of blanket models with materials and stock info</returns>
    [HttpGet("blankets")]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<BlanketModelDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<IEnumerable<BlanketModelDto>>>> GetAllBlankets()
    {
        var blankets = await _manufacturerService.GetAllBlanketModelsAsync();
        return Ok(ApiResponse<IEnumerable<BlanketModelDto>>.SuccessResponse(blankets, "Blanket models retrieved successfully"));
    }

    /// <summary>
    /// Retrieves a specific blanket model by ID.
    /// </summary>
    [HttpGet("blankets/{modelId:int}")]
    [ProducesResponseType(typeof(ApiResponse<BlanketModelDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<BlanketModelDto>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<BlanketModelDto>>> GetBlanketById(int modelId)
    {
        var blanket = await _manufacturerService.GetBlanketModelByIdAsync(modelId);
        if (blanket == null)
            return NotFound(ApiResponse<BlanketModelDto>.ErrorResponse($"Blanket model #{modelId} not found"));

        return Ok(ApiResponse<BlanketModelDto>.SuccessResponse(blanket));
    }

    /// <summary>
    /// Retrieves a specific blanket model by its unique code.
    /// </summary>
    [HttpGet("blankets/code/{modelCode}")]
    [ProducesResponseType(typeof(ApiResponse<BlanketModelDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<BlanketModelDto>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<BlanketModelDto>>> GetBlanketByCode(string modelCode)
    {
        var blanket = await _manufacturerService.GetBlanketModelByCodeAsync(modelCode);
        if (blanket == null)
            return NotFound(ApiResponse<BlanketModelDto>.ErrorResponse($"Blanket model with code '{modelCode}' not found"));

        return Ok(ApiResponse<BlanketModelDto>.SuccessResponse(blanket));
    }

    /// <summary>
    /// Creates a new blanket model.
    /// </summary>
    [HttpPost("blankets")]
    [ProducesResponseType(typeof(ApiResponse<BlanketModelDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<BlanketModelDto>), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiResponse<BlanketModelDto>>> CreateBlanket([FromBody] CreateBlanketModelDto dto)
    {
        try
        {
            var blanket = await _manufacturerService.CreateBlanketModelAsync(dto);
            return CreatedAtAction(nameof(GetBlanketById), new { modelId = blanket.ModelId },
                ApiResponse<BlanketModelDto>.SuccessResponse(blanket, "Blanket model created successfully"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating blanket model");
            return BadRequest(ApiResponse<BlanketModelDto>.ErrorResponse(ex.Message));
        }
    }

    /// <summary>
    /// Updates an existing blanket model.
    /// </summary>
    [HttpPut("blankets/{modelId:int}")]
    [ProducesResponseType(typeof(ApiResponse<BlanketModelDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<BlanketModelDto>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<BlanketModelDto>>> UpdateBlanket(int modelId, [FromBody] UpdateBlanketModelDto dto)
    {
        var blanket = await _manufacturerService.UpdateBlanketModelAsync(modelId, dto);
        if (blanket == null)
            return NotFound(ApiResponse<BlanketModelDto>.ErrorResponse($"Blanket model #{modelId} not found"));

        return Ok(ApiResponse<BlanketModelDto>.SuccessResponse(blanket, "Blanket model updated successfully"));
    }

    /// <summary>
    /// Soft-deletes a blanket model.
    /// </summary>
    [HttpDelete("blankets/{modelId:int}")]
    [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<bool>>> DeleteBlanket(int modelId)
    {
        var result = await _manufacturerService.DeleteBlanketModelAsync(modelId);
        if (!result)
            return NotFound(ApiResponse<bool>.ErrorResponse($"Blanket model #{modelId} not found"));

        return Ok(ApiResponse<bool>.SuccessResponse(true, "Blanket model deleted successfully"));
    }

    /// <summary>
    /// Retrieves all manufacturing materials.
    /// </summary>
    [HttpGet("materials")]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<MaterialDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<IEnumerable<MaterialDto>>>> GetAllMaterials()
    {
        var materials = await _manufacturerService.GetAllMaterialsAsync();
        return Ok(ApiResponse<IEnumerable<MaterialDto>>.SuccessResponse(materials));
    }

    /// <summary>
    /// Retrieves a specific material by ID.
    /// </summary>
    [HttpGet("materials/{materialId:int}")]
    [ProducesResponseType(typeof(ApiResponse<MaterialDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<MaterialDto>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<MaterialDto>>> GetMaterialById(int materialId)
    {
        var material = await _manufacturerService.GetMaterialByIdAsync(materialId);
        if (material == null)
            return NotFound(ApiResponse<MaterialDto>.ErrorResponse($"Material #{materialId} not found"));

        return Ok(ApiResponse<MaterialDto>.SuccessResponse(material));
    }

    /// <summary>
    /// Creates a new raw material.
    /// </summary>
    [HttpPost("materials")]
    [ProducesResponseType(typeof(ApiResponse<MaterialDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<MaterialDto>), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiResponse<MaterialDto>>> CreateMaterial([FromBody] CreateMaterialDto dto)
    {
        try
        {
            var material = await _manufacturerService.CreateMaterialAsync(dto);
            return CreatedAtAction(nameof(GetMaterialById), new { materialId = material.MaterialId },
                ApiResponse<MaterialDto>.SuccessResponse(material, "Material created successfully"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating material");
            return BadRequest(ApiResponse<MaterialDto>.ErrorResponse(ex.Message));
        }
    }

    /// <summary>
    /// Updates an existing raw material.
    /// </summary>
    [HttpPut("materials/{materialId:int}")]
    [ProducesResponseType(typeof(ApiResponse<MaterialDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<MaterialDto>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<MaterialDto>>> UpdateMaterial(int materialId, [FromBody] UpdateMaterialDto dto)
    {
        var material = await _manufacturerService.UpdateMaterialAsync(materialId, dto);
        if (material == null)
            return NotFound(ApiResponse<MaterialDto>.ErrorResponse($"Material #{materialId} not found"));

        return Ok(ApiResponse<MaterialDto>.SuccessResponse(material, "Material updated successfully"));
    }

    /// <summary>
    /// Deletes a raw material.
    /// </summary>
    [HttpDelete("materials/{materialId:int}")]
    [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<bool>>> DeleteMaterial(int materialId)
    {
        var result = await _manufacturerService.DeleteMaterialAsync(materialId);
        if (!result)
            return NotFound(ApiResponse<bool>.ErrorResponse($"Material #{materialId} not found"));

        return Ok(ApiResponse<bool>.SuccessResponse(true, "Material deleted successfully"));
    }

    /// <summary>
    /// Retrieves production capacity for all models.
    /// </summary>
    [HttpGet("capacity")]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<ProductionCapacityDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<IEnumerable<ProductionCapacityDto>>>> GetProductionCapacity()
    {
        var capacity = await _manufacturerService.GetProductionCapacityAsync();
        return Ok(ApiResponse<IEnumerable<ProductionCapacityDto>>.SuccessResponse(capacity));
    }

    /// <summary>
    /// Retrieves production capacity for a specific model.
    /// </summary>
    [HttpGet("capacity/{modelId:int}")]
    [ProducesResponseType(typeof(ApiResponse<ProductionCapacityDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<ProductionCapacityDto>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<ProductionCapacityDto>>> GetProductionCapacityByModel(int modelId)
    {
        var capacity = await _manufacturerService.GetProductionCapacityByModelAsync(modelId);
        if (capacity == null)
            return NotFound(ApiResponse<ProductionCapacityDto>.ErrorResponse($"Production capacity for model #{modelId} not found"));

        return Ok(ApiResponse<ProductionCapacityDto>.SuccessResponse(capacity));
    }

    /// <summary>
    /// Retrieves all manufacturer stock levels.
    /// </summary>
    [HttpGet("stock")]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<StockLevelDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<IEnumerable<StockLevelDto>>>> GetAllStockLevels()
    {
        var stock = await _manufacturerService.GetAllStockLevelsAsync();
        return Ok(ApiResponse<IEnumerable<StockLevelDto>>.SuccessResponse(stock));
    }

    /// <summary>
    /// Retrieves manufacturer stock level for a specific model.
    /// </summary>
    [HttpGet("stock/{modelId:int}")]
    [ProducesResponseType(typeof(ApiResponse<StockLevelDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<StockLevelDto>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<StockLevelDto>>> GetStockLevel(int modelId)
    {
        var stock = await _manufacturerService.GetStockLevelAsync(modelId);
        if (stock == null)
            return NotFound(ApiResponse<StockLevelDto>.ErrorResponse($"Stock for model #{modelId} not found"));

        return Ok(ApiResponse<StockLevelDto>.SuccessResponse(stock));
    }

    /// <summary>
    /// Updates manufacturer stock level for a model.
    /// </summary>
    [HttpPut("stock/{modelId:int}")]
    [ProducesResponseType(typeof(ApiResponse<StockLevelDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<StockLevelDto>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<StockLevelDto>>> UpdateStockLevel(int modelId, [FromBody] int quantity)
    {
        var stock = await _manufacturerService.UpdateStockLevelAsync(modelId, quantity);
        if (stock == null)
            return NotFound(ApiResponse<StockLevelDto>.ErrorResponse($"Stock for model #{modelId} not found"));

        return Ok(ApiResponse<StockLevelDto>.SuccessResponse(stock, "Stock level updated successfully"));
    }

    /// <summary>
    /// Retrieves all manufacturer orders.
    /// </summary>
    [HttpGet("orders")]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<ManufacturerOrderDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<IEnumerable<ManufacturerOrderDto>>>> GetAllOrders()
    {
        var orders = await _manufacturerService.GetAllOrdersAsync();
        return Ok(ApiResponse<IEnumerable<ManufacturerOrderDto>>.SuccessResponse(orders));
    }

    /// <summary>
    /// Retrieves a specific manufacturer order.
    /// </summary>
    [HttpGet("orders/{orderId:int}")]
    [ProducesResponseType(typeof(ApiResponse<ManufacturerOrderDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<ManufacturerOrderDto>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<ManufacturerOrderDto>>> GetOrderById(int orderId)
    {
        var order = await _manufacturerService.GetOrderByIdAsync(orderId);
        if (order == null)
            return NotFound(ApiResponse<ManufacturerOrderDto>.ErrorResponse($"Manufacturer order #{orderId} not found"));

        return Ok(ApiResponse<ManufacturerOrderDto>.SuccessResponse(order));
    }

    /// <summary>
    /// Creates a new manufacturer order (from distributor).
    /// </summary>
    [HttpPost("orders")]
    [ProducesResponseType(typeof(ApiResponse<ManufacturerOrderDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<ManufacturerOrderDto>), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiResponse<ManufacturerOrderDto>>> CreateOrder([FromBody] CreateManufacturerOrderDto dto)
    {
        try
        {
            var order = await _manufacturerService.ProcessOrderAsync(dto);
            return CreatedAtAction(nameof(GetOrderById), new { orderId = order.OrderId },
                ApiResponse<ManufacturerOrderDto>.SuccessResponse(order, "Manufacturer order created successfully"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing manufacturer order");
            return BadRequest(ApiResponse<ManufacturerOrderDto>.ErrorResponse(ex.Message));
        }
    }

    /// <summary>
    /// Updates the status of a manufacturer order.
    /// </summary>
    [HttpPatch("orders/{orderId:int}/status")]
    [ProducesResponseType(typeof(ApiResponse<ManufacturerOrderDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<ManufacturerOrderDto>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<ManufacturerOrderDto>>> UpdateOrderStatus(int orderId, [FromBody] UpdateOrderStatusDto dto)
    {
        var order = await _manufacturerService.UpdateOrderStatusAsync(orderId, dto);
        if (order == null)
            return NotFound(ApiResponse<ManufacturerOrderDto>.ErrorResponse($"Manufacturer order #{orderId} not found"));

        return Ok(ApiResponse<ManufacturerOrderDto>.SuccessResponse(order, "Order status updated successfully"));
    }
}
