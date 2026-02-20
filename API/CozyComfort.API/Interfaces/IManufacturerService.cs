using CozyComfort.Common.DTOs;

namespace CozyComfort.API.Interfaces;

/// <summary>
/// Defines the service contract for manufacturer-related operations.
/// This service manages blanket models, materials, production capacity,
/// and manufacturer stock levels.
/// 
/// SOA Principle: This interface acts as a well-defined service contract,
/// enabling loose coupling between the service implementation and consumers.
/// </summary>
public interface IManufacturerService
{

    /// <summary>
    /// Retrieves all active blanket models in the catalog.
    /// </summary>
    Task<IEnumerable<BlanketModelDto>> GetAllBlanketModelsAsync();

    /// <summary>
    /// Retrieves a specific blanket model by its ID.
    /// </summary>
    Task<BlanketModelDto?> GetBlanketModelByIdAsync(int modelId);

    /// <summary>
    /// Retrieves a specific blanket model by its unique code.
    /// </summary>
    Task<BlanketModelDto?> GetBlanketModelByCodeAsync(string modelCode);

    /// <summary>
    /// Creates a new blanket model in the catalog.
    /// </summary>
    Task<BlanketModelDto> CreateBlanketModelAsync(CreateBlanketModelDto dto);

    /// <summary>
    /// Updates an existing blanket model.
    /// </summary>
    Task<BlanketModelDto?> UpdateBlanketModelAsync(int modelId, UpdateBlanketModelDto dto);

    /// <summary>
    /// Soft-deletes a blanket model (sets IsActive = false).
    /// </summary>
    Task<bool> DeleteBlanketModelAsync(int modelId);

    /// <summary>
    /// Retrieves all materials used in manufacturing.
    /// </summary>
    Task<IEnumerable<MaterialDto>> GetAllMaterialsAsync();

    /// <summary>
    /// Retrieves a specific material by ID.
    /// </summary>
    Task<MaterialDto?> GetMaterialByIdAsync(int materialId);

    /// <summary>
    /// Creates a new raw material.
    /// </summary>
    Task<MaterialDto> CreateMaterialAsync(CreateMaterialDto dto);

    /// <summary>
    /// Updates an existing raw material.
    /// </summary>
    Task<MaterialDto?> UpdateMaterialAsync(int materialId, UpdateMaterialDto dto);

    /// <summary>
    /// Deletes a raw material.
    /// </summary>
    Task<bool> DeleteMaterialAsync(int materialId);

    /// <summary>
    /// Retrieves production capacity information for all models.
    /// </summary>
    Task<IEnumerable<ProductionCapacityDto>> GetProductionCapacityAsync();

    /// <summary>
    /// Retrieves production capacity for a specific model.
    /// </summary>
    Task<ProductionCapacityDto?> GetProductionCapacityByModelAsync(int modelId);

    /// <summary>
    /// Retrieves all manufacturer stock levels.
    /// </summary>
    Task<IEnumerable<StockLevelDto>> GetAllStockLevelsAsync();

    /// <summary>
    /// Retrieves manufacturer stock level for a specific model.
    /// </summary>
    Task<StockLevelDto?> GetStockLevelAsync(int modelId);

    /// <summary>
    /// Updates manufacturer stock level for a model.
    /// </summary>
    Task<StockLevelDto?> UpdateStockLevelAsync(int modelId, int quantity);

    /// <summary>
    /// Retrieves all manufacturer orders.
    /// </summary>
    Task<IEnumerable<ManufacturerOrderDto>> GetAllOrdersAsync();

    /// <summary>
    /// Retrieves a specific manufacturer order by ID.
    /// </summary>
    Task<ManufacturerOrderDto?> GetOrderByIdAsync(int orderId);

    /// <summary>
    /// Processes a manufacturer order (placed by a distributor).
    /// Checks stock availability and production capacity.
    /// </summary>
    Task<ManufacturerOrderDto> ProcessOrderAsync(CreateManufacturerOrderDto dto);

    /// <summary>
    /// Updates the status of a manufacturer order.
    /// </summary>
    Task<ManufacturerOrderDto?> UpdateOrderStatusAsync(int orderId, UpdateOrderStatusDto dto);
}
