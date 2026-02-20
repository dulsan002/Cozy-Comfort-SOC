using System.Net.Http.Json;
using System.Text.Json;
using CozyComfort.Common.DTOs;

namespace CozyComfort.Client.Console;

/// <summary>
/// HTTP client wrapper for consuming the Cozy Comfort REST API.
/// Demonstrates SOA service consumption from a client application.
/// Uses HttpClient with typed JSON serialization/deserialization.
/// </summary>
public class ApiClient
{
    private readonly HttpClient _httpClient;
    private readonly JsonSerializerOptions _jsonOptions;

    public ApiClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
        _jsonOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            PropertyNameCaseInsensitive = true
        };
    }

    /// <summary>
    /// Retrieves all blanket models from the Manufacturer Service.
    /// </summary>
    public async Task<List<BlanketModelDto>> GetAllBlanketsAsync()
    {
        var response = await _httpClient.GetFromJsonAsync<ApiResponse<List<BlanketModelDto>>>(
            "api/manufacturer/blankets", _jsonOptions);
        return response?.Data ?? new List<BlanketModelDto>();
    }

    /// <summary>
    /// Retrieves a specific blanket model by ID.
    /// </summary>
    public async Task<BlanketModelDto?> GetBlanketByIdAsync(int modelId)
    {
        var response = await _httpClient.GetFromJsonAsync<ApiResponse<BlanketModelDto>>(
            $"api/manufacturer/blankets/{modelId}", _jsonOptions);
        return response?.Data;
    }

    /// <summary>
    /// Retrieves all materials.
    /// </summary>
    public async Task<List<MaterialDto>> GetAllMaterialsAsync()
    {
        var response = await _httpClient.GetFromJsonAsync<ApiResponse<List<MaterialDto>>>(
            "api/manufacturer/materials", _jsonOptions);
        return response?.Data ?? new List<MaterialDto>();
    }

    /// <summary>
    /// Retrieves production capacity information.
    /// </summary>
    public async Task<List<ProductionCapacityDto>> GetProductionCapacityAsync()
    {
        var response = await _httpClient.GetFromJsonAsync<ApiResponse<List<ProductionCapacityDto>>>(
            "api/manufacturer/capacity", _jsonOptions);
        return response?.Data ?? new List<ProductionCapacityDto>();
    }

    /// <summary>
    /// Retrieves manufacturer stock levels.
    /// </summary>
    public async Task<List<StockLevelDto>> GetManufacturerStockAsync()
    {
        var response = await _httpClient.GetFromJsonAsync<ApiResponse<List<StockLevelDto>>>(
            "api/manufacturer/stock", _jsonOptions);
        return response?.Data ?? new List<StockLevelDto>();
    }

    /// <summary>
    /// Retrieves manufacturer orders.
    /// </summary>
    public async Task<List<ManufacturerOrderDto>> GetManufacturerOrdersAsync()
    {
        var response = await _httpClient.GetFromJsonAsync<ApiResponse<List<ManufacturerOrderDto>>>(
            "api/manufacturer/orders", _jsonOptions);
        return response?.Data ?? new List<ManufacturerOrderDto>();
    }

    /// <summary>
    /// Retrieves all distributors.
    /// </summary>
    public async Task<List<DistributorDto>> GetAllDistributorsAsync()
    {
        var response = await _httpClient.GetFromJsonAsync<ApiResponse<List<DistributorDto>>>(
            "api/distributor", _jsonOptions);
        return response?.Data ?? new List<DistributorDto>();
    }

    /// <summary>
    /// Retrieves a specific distributor by ID.
    /// </summary>
    public async Task<DistributorDto?> GetDistributorByIdAsync(int distributorId)
    {
        var response = await _httpClient.GetFromJsonAsync<ApiResponse<DistributorDto>>(
            $"api/distributor/{distributorId}", _jsonOptions);
        return response?.Data;
    }

    /// <summary>
    /// Retrieves distributor stock levels.
    /// </summary>
    public async Task<List<StockLevelDto>> GetDistributorStockAsync(int distributorId)
    {
        var response = await _httpClient.GetFromJsonAsync<ApiResponse<List<StockLevelDto>>>(
            $"api/distributor/{distributorId}/stock", _jsonOptions);
        return response?.Data ?? new List<StockLevelDto>();
    }

    /// <summary>
    /// Checks stock availability at distributor level.
    /// </summary>
    public async Task<StockAvailabilityDto?> CheckDistributorAvailabilityAsync(int distributorId, int modelId, int quantity)
    {
        var response = await _httpClient.GetFromJsonAsync<ApiResponse<StockAvailabilityDto>>(
            $"api/distributor/{distributorId}/availability/{modelId}?quantity={quantity}", _jsonOptions);
        return response?.Data;
    }

    /// <summary>
    /// Retrieves distributor orders.
    /// </summary>
    public async Task<List<DistributorOrderDto>> GetDistributorOrdersAsync(int? distributorId = null)
    {
        var url = distributorId.HasValue
            ? $"api/distributor/orders?distributorId={distributorId}"
            : "api/distributor/orders";
        var response = await _httpClient.GetFromJsonAsync<ApiResponse<List<DistributorOrderDto>>>(url, _jsonOptions);
        return response?.Data ?? new List<DistributorOrderDto>();
    }

    /// <summary>
    /// Retrieves all sellers.
    /// </summary>
    public async Task<List<SellerDto>> GetAllSellersAsync(int? distributorId = null)
    {
        var url = distributorId.HasValue
            ? $"api/seller?distributorId={distributorId}"
            : "api/seller";
        var response = await _httpClient.GetFromJsonAsync<ApiResponse<List<SellerDto>>>(url, _jsonOptions);
        return response?.Data ?? new List<SellerDto>();
    }

    /// <summary>
    /// Retrieves a specific seller by ID.
    /// </summary>
    public async Task<SellerDto?> GetSellerByIdAsync(int sellerId)
    {
        var response = await _httpClient.GetFromJsonAsync<ApiResponse<SellerDto>>(
            $"api/seller/{sellerId}", _jsonOptions);
        return response?.Data;
    }

    /// <summary>
    /// Retrieves seller stock levels.
    /// </summary>
    public async Task<List<StockLevelDto>> GetSellerStockAsync(int sellerId)
    {
        var response = await _httpClient.GetFromJsonAsync<ApiResponse<List<StockLevelDto>>>(
            $"api/seller/{sellerId}/stock", _jsonOptions);
        return response?.Data ?? new List<StockLevelDto>();
    }

    /// <summary>
    /// Checks stock availability across the full supply chain from a seller.
    /// </summary>
    public async Task<StockAvailabilityDto?> CheckSellerAvailabilityAsync(int sellerId, int modelId, int quantity)
    {
        var response = await _httpClient.GetFromJsonAsync<ApiResponse<StockAvailabilityDto>>(
            $"api/seller/{sellerId}/availability/{modelId}?quantity={quantity}", _jsonOptions);
        return response?.Data;
    }

    /// <summary>
    /// Places a customer order, triggering the full supply chain fulfillment.
    /// </summary>
    public async Task<OrderFulfillmentResultDto?> PlaceCustomerOrderAsync(CreateCustomerOrderDto dto)
    {
        var httpResponse = await _httpClient.PostAsJsonAsync("api/seller/orders", dto, _jsonOptions);
        var content = await httpResponse.Content.ReadAsStringAsync();
        var response = JsonSerializer.Deserialize<ApiResponse<OrderFulfillmentResultDto>>(content, _jsonOptions);
        return response?.Data;
    }

    /// <summary>
    /// Retrieves customer orders, optionally filtered by seller.
    /// </summary>
    public async Task<List<CustomerOrderDto>> GetCustomerOrdersAsync(int? sellerId = null)
    {
        var url = sellerId.HasValue
            ? $"api/seller/orders?sellerId={sellerId}"
            : "api/seller/orders";
        var response = await _httpClient.GetFromJsonAsync<ApiResponse<List<CustomerOrderDto>>>(url, _jsonOptions);
        return response?.Data ?? new List<CustomerOrderDto>();
    }
}
