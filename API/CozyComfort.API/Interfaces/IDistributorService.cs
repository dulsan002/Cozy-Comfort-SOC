using CozyComfort.Common.DTOs;

namespace CozyComfort.API.Interfaces;

/// <summary>
/// Defines the service contract for distributor-related operations.
/// This service manages distributor information, inventory, and order
/// processing between sellers and the manufacturer.
/// 
/// SOA Principle: Acts as an intermediary service in the supply chain,
/// coordinating between seller requests and manufacturer capabilities.
/// </summary>
public interface IDistributorService
{

    /// <summary>
    /// Retrieves all distributors.
    /// </summary>
    Task<IEnumerable<DistributorDto>> GetAllDistributorsAsync();

    /// <summary>
    /// Retrieves a specific distributor by ID.
    /// </summary>
    Task<DistributorDto?> GetDistributorByIdAsync(int distributorId);

    /// <summary>
    /// Creates a new distributor.
    /// </summary>
    Task<DistributorDto> CreateDistributorAsync(CreateDistributorDto dto);

    /// <summary>
    /// Updates an existing distributor.
    /// </summary>
    Task<DistributorDto?> UpdateDistributorAsync(int distributorId, UpdateDistributorDto dto);

    /// <summary>
    /// Soft-deletes a distributor.
    /// </summary>
    Task<bool> DeleteDistributorAsync(int distributorId);

    /// <summary>
    /// Retrieves all stock levels for a distributor.
    /// </summary>
    Task<IEnumerable<StockLevelDto>> GetStockLevelsAsync(int distributorId);

    /// <summary>
    /// Retrieves stock level for a specific model held by a distributor.
    /// </summary>
    Task<StockLevelDto?> GetStockLevelAsync(int distributorId, int modelId);

    /// <summary>
    /// Updates stock level for a distributor.
    /// </summary>
    Task<StockLevelDto?> UpdateStockAsync(int distributorId, UpdateStockDto dto);

    /// <summary>
    /// Retrieves all distributor orders (optionally filtered by distributor).
    /// </summary>
    Task<IEnumerable<DistributorOrderDto>> GetAllOrdersAsync(int? distributorId = null);

    /// <summary>
    /// Retrieves a specific distributor order by ID.
    /// </summary>
    Task<DistributorOrderDto?> GetOrderByIdAsync(int orderId);

    /// <summary>
    /// Processes a distributor order (placed by a seller).
    /// Checks distributor stock; if insufficient, escalates to manufacturer.
    /// </summary>
    Task<DistributorOrderDto> ProcessOrderAsync(CreateDistributorOrderDto dto);

    /// <summary>
    /// Updates the status of a distributor order.
    /// </summary>
    Task<DistributorOrderDto?> UpdateOrderStatusAsync(int orderId, UpdateOrderStatusDto dto);

    /// <summary>
    /// Checks stock availability across the supply chain for a model
    /// starting from a specific distributor.
    /// </summary>
    Task<StockAvailabilityDto> CheckAvailabilityAsync(int distributorId, int modelId, int quantity);
}
