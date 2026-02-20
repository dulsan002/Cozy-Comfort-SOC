using CozyComfort.Common.DTOs;

namespace CozyComfort.API.Interfaces;

/// <summary>
/// Defines the service contract for seller-related operations.
/// This service manages seller information, inventory, and customer orders.
/// 
/// SOA Principle: Acts as the entry point service for customer interactions,
/// orchestrating the order fulfillment flow through the supply chain.
/// </summary>
public interface ISellerService
{

    /// <summary>
    /// Retrieves all sellers (optionally filtered by distributor).
    /// </summary>
    Task<IEnumerable<SellerDto>> GetAllSellersAsync(int? distributorId = null);

    /// <summary>
    /// Retrieves a specific seller by ID.
    /// </summary>
    Task<SellerDto?> GetSellerByIdAsync(int sellerId);

    /// <summary>
    /// Creates a new seller.
    /// </summary>
    Task<SellerDto> CreateSellerAsync(CreateSellerDto dto);

    /// <summary>
    /// Updates an existing seller.
    /// </summary>
    Task<SellerDto?> UpdateSellerAsync(int sellerId, UpdateSellerDto dto);

    /// <summary>
    /// Soft-deletes a seller.
    /// </summary>
    Task<bool> DeleteSellerAsync(int sellerId);

    /// <summary>
    /// Retrieves all stock levels for a seller.
    /// </summary>
    Task<IEnumerable<StockLevelDto>> GetStockLevelsAsync(int sellerId);

    /// <summary>
    /// Updates stock level for a seller.
    /// </summary>
    Task<StockLevelDto?> UpdateStockAsync(int sellerId, UpdateStockDto dto);

    /// <summary>
    /// Retrieves all customer orders (optionally filtered by seller).
    /// </summary>
    Task<IEnumerable<CustomerOrderDto>> GetAllOrdersAsync(int? sellerId = null);

    /// <summary>
    /// Retrieves a specific customer order by ID.
    /// </summary>
    Task<CustomerOrderDto?> GetOrderByIdAsync(int orderId);

    /// <summary>
    /// Places a new customer order and initiates the fulfillment process.
    /// This is the main entry point that triggers the SOA supply chain flow:
    /// 1. Check seller stock
    /// 2. If insufficient, check distributor stock via Distributor Service
    /// 3. If still insufficient, check manufacturer via Manufacturer Service
    /// </summary>
    Task<OrderFulfillmentResultDto> PlaceOrderAsync(CreateCustomerOrderDto dto);

    /// <summary>
    /// Updates the status of a customer order.
    /// </summary>
    Task<CustomerOrderDto?> UpdateOrderStatusAsync(int orderId, UpdateOrderStatusDto dto);

    /// <summary>
    /// Checks stock availability across the entire supply chain for a model
    /// starting from a specific seller.
    /// </summary>
    Task<StockAvailabilityDto> CheckAvailabilityAsync(int sellerId, int modelId, int quantity);
}
