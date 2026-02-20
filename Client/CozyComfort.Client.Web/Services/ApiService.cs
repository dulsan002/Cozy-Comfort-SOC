using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using CozyComfort.Common.DTOs;

namespace CozyComfort.Client.Web.Services;

/// <summary>
/// Centralized HTTP client service that consumes all supply chain REST API endpoints.
/// Acts as the service consumer in the SOA pattern — encapsulates HTTP communication,
/// JSON serialization, and <see cref="ApiResponse{T}"/> unwrapping so that MVC
/// controllers work with strongly-typed DTOs only.
/// </summary>
public class ApiService
{
    private readonly HttpClient _httpClient;

    /// <summary>Shared JSON options with case-insensitive property matching.</summary>
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    /// <summary>
    /// Creates an ApiService using the named <c>CozyComfortApi</c> HttpClient.
    /// </summary>
    /// <param name="httpClientFactory">Factory that supplies pre-configured HttpClient instances.</param>
    public ApiService(IHttpClientFactory httpClientFactory)
    {
        _httpClient = httpClientFactory.CreateClient("CozyComfortApi");
    }

    // ── Blankets ──────────────────────────────────────────────

    /// <summary>Retrieves all active blanket models from the manufacturer catalog.</summary>
    /// <returns>List of blanket model DTOs, or empty list on failure.</returns>
    public async Task<List<BlanketModelDto>> GetBlanketsAsync()
    {
        var response = await _httpClient.GetFromJsonAsync<ApiResponse<List<BlanketModelDto>>>(
            "api/manufacturer/blankets", JsonOptions);
        return response?.Data ?? new List<BlanketModelDto>();
    }

    /// <summary>Retrieves a single blanket model by its unique identifier.</summary>
    /// <param name="id">The blanket model identifier.</param>
    /// <returns>The blanket DTO, or <c>null</c> if not found.</returns>
    public async Task<BlanketModelDto?> GetBlanketByIdAsync(int id)
    {
        var response = await _httpClient.GetFromJsonAsync<ApiResponse<BlanketModelDto>>(
            $"api/manufacturer/blankets/{id}", JsonOptions);
        return response?.Data;
    }

    /// <summary>Creates a new blanket model in the manufacturer catalog.</summary>
    /// <param name="dto">The blanket creation data.</param>
    /// <returns>The created blanket DTO with server-assigned identifier.</returns>
    public async Task<BlanketModelDto?> CreateBlanketAsync(CreateBlanketModelDto dto)
    {
        var json = JsonSerializer.Serialize(dto, JsonOptions);
        var content = new StringContent(json, Encoding.UTF8, "application/json");
        var response = await _httpClient.PostAsync("api/manufacturer/blankets", content);
        response.EnsureSuccessStatusCode();
        var result = await response.Content.ReadFromJsonAsync<ApiResponse<BlanketModelDto>>(JsonOptions);
        return result?.Data;
    }

    /// <summary>Updates an existing blanket model (partial update supported).</summary>
    /// <param name="id">The blanket model identifier.</param>
    /// <param name="dto">The fields to update (null fields are skipped).</param>
    /// <returns>The updated blanket DTO.</returns>
    public async Task<BlanketModelDto?> UpdateBlanketAsync(int id, UpdateBlanketModelDto dto)
    {
        var json = JsonSerializer.Serialize(dto, JsonOptions);
        var content = new StringContent(json, Encoding.UTF8, "application/json");
        var response = await _httpClient.PutAsync($"api/manufacturer/blankets/{id}", content);
        response.EnsureSuccessStatusCode();
        var result = await response.Content.ReadFromJsonAsync<ApiResponse<BlanketModelDto>>(JsonOptions);
        return result?.Data;
    }

    /// <summary>Soft-deletes a blanket model from the catalog.</summary>
    /// <param name="id">The blanket model identifier.</param>
    /// <returns><c>true</c> if deletion was successful.</returns>
    public async Task<bool> DeleteBlanketAsync(int id)
    {
        var response = await _httpClient.DeleteAsync($"api/manufacturer/blankets/{id}");
        return response.IsSuccessStatusCode;
    }

    // ── Materials ─────────────────────────────────────────────

    /// <summary>Retrieves all raw materials from the manufacturer inventory.</summary>
    /// <returns>List of material DTOs.</returns>
    public async Task<List<MaterialDto>> GetMaterialsAsync()
    {
        var response = await _httpClient.GetFromJsonAsync<ApiResponse<List<MaterialDto>>>(
            "api/manufacturer/materials", JsonOptions);
        return response?.Data ?? new List<MaterialDto>();
    }

    /// <summary>Retrieves a single raw material by identifier.</summary>
    /// <param name="id">The material identifier.</param>
    /// <returns>The material DTO, or <c>null</c> if not found.</returns>
    public async Task<MaterialDto?> GetMaterialByIdAsync(int id)
    {
        var response = await _httpClient.GetFromJsonAsync<ApiResponse<MaterialDto>>(
            $"api/manufacturer/materials/{id}", JsonOptions);
        return response?.Data;
    }

    /// <summary>Creates a new raw material in the manufacturer inventory.</summary>
    /// <param name="dto">The material creation data.</param>
    /// <returns>The created material DTO.</returns>
    public async Task<MaterialDto?> CreateMaterialAsync(CreateMaterialDto dto)
    {
        var response = await _httpClient.PostAsJsonAsync("api/manufacturer/materials", dto);
        response.EnsureSuccessStatusCode();
        var result = await response.Content.ReadFromJsonAsync<ApiResponse<MaterialDto>>(JsonOptions);
        return result?.Data;
    }

    /// <summary>Updates an existing raw material (partial update supported).</summary>
    /// <param name="id">The material identifier.</param>
    /// <param name="dto">The fields to update.</param>
    /// <returns>The updated material DTO.</returns>
    public async Task<MaterialDto?> UpdateMaterialAsync(int id, UpdateMaterialDto dto)
    {
        var response = await _httpClient.PutAsJsonAsync($"api/manufacturer/materials/{id}", dto);
        response.EnsureSuccessStatusCode();
        var result = await response.Content.ReadFromJsonAsync<ApiResponse<MaterialDto>>(JsonOptions);
        return result?.Data;
    }

    /// <summary>Permanently deletes a raw material from the system.</summary>
    /// <param name="id">The material identifier.</param>
    /// <returns><c>true</c> if deletion was successful.</returns>
    public async Task<bool> DeleteMaterialAsync(int id)
    {
        var response = await _httpClient.DeleteAsync($"api/manufacturer/materials/{id}");
        return response.IsSuccessStatusCode;
    }

    // ── Production Capacity ───────────────────────────────────

    /// <summary>Retrieves current production capacity across all blanket models.</summary>
    /// <returns>List of production capacity DTOs.</returns>
    public async Task<List<ProductionCapacityDto>> GetProductionCapacityAsync()
    {
        var response = await _httpClient.GetFromJsonAsync<ApiResponse<List<ProductionCapacityDto>>>(
            "api/manufacturer/capacity", JsonOptions);
        return response?.Data ?? new List<ProductionCapacityDto>();
    }

    // ── Manufacturer Stock ────────────────────────────────────

    /// <summary>Retrieves stock levels at the manufacturer warehouse.</summary>
    /// <returns>List of stock level DTOs for each blanket model.</returns>
    public async Task<List<StockLevelDto>> GetManufacturerStockAsync()
    {
        var response = await _httpClient.GetFromJsonAsync<ApiResponse<List<StockLevelDto>>>(
            "api/manufacturer/stock", JsonOptions);
        return response?.Data ?? new List<StockLevelDto>();
    }

    /// <summary>Updates the manufacturer stock quantity for a specific blanket model.</summary>
    /// <param name="modelId">The blanket model identifier.</param>
    /// <param name="quantity">The new stock quantity.</param>
    /// <returns>The updated stock level DTO.</returns>
    public async Task<StockLevelDto?> UpdateManufacturerStockAsync(int modelId, int quantity)
    {
        var json = JsonSerializer.Serialize(quantity, JsonOptions);
        var content = new StringContent(json, Encoding.UTF8, "application/json");
        var response = await _httpClient.PutAsync($"api/manufacturer/stock/{modelId}", content);
        response.EnsureSuccessStatusCode();
        var result = await response.Content.ReadFromJsonAsync<ApiResponse<StockLevelDto>>(JsonOptions);
        return result?.Data;
    }

    // ── Manufacturer Orders ───────────────────────────────────

    /// <summary>Retrieves all orders placed with the manufacturer.</summary>
    /// <returns>List of manufacturer order DTOs.</returns>
    public async Task<List<ManufacturerOrderDto>> GetManufacturerOrdersAsync()
    {
        var response = await _httpClient.GetFromJsonAsync<ApiResponse<List<ManufacturerOrderDto>>>(
            "api/manufacturer/orders", JsonOptions);
        return response?.Data ?? new List<ManufacturerOrderDto>();
    }

    // ── Distributors ──────────────────────────────────────────

    /// <summary>Retrieves all distributors in the supply chain network.</summary>
    /// <returns>List of distributor DTOs.</returns>
    public async Task<List<DistributorDto>> GetDistributorsAsync()
    {
        var response = await _httpClient.GetFromJsonAsync<ApiResponse<List<DistributorDto>>>(
            "api/distributor", JsonOptions);
        return response?.Data ?? new List<DistributorDto>();
    }

    /// <summary>Retrieves a single distributor by identifier.</summary>
    /// <param name="id">The distributor identifier.</param>
    /// <returns>The distributor DTO, or <c>null</c> if not found.</returns>
    public async Task<DistributorDto?> GetDistributorByIdAsync(int id)
    {
        var response = await _httpClient.GetFromJsonAsync<ApiResponse<DistributorDto>>(
            $"api/distributor/{id}", JsonOptions);
        return response?.Data;
    }

    /// <summary>Registers a new distributor in the supply chain.</summary>
    /// <param name="dto">The distributor creation data.</param>
    /// <returns>The created distributor DTO.</returns>
    public async Task<DistributorDto?> CreateDistributorAsync(CreateDistributorDto dto)
    {
        var json = JsonSerializer.Serialize(dto, JsonOptions);
        var content = new StringContent(json, Encoding.UTF8, "application/json");
        var response = await _httpClient.PostAsync("api/distributor", content);
        response.EnsureSuccessStatusCode();
        var result = await response.Content.ReadFromJsonAsync<ApiResponse<DistributorDto>>(JsonOptions);
        return result?.Data;
    }

    /// <summary>Updates an existing distributor's information.</summary>
    /// <param name="id">The distributor identifier.</param>
    /// <param name="dto">The fields to update.</param>
    /// <returns>The updated distributor DTO.</returns>
    public async Task<DistributorDto?> UpdateDistributorAsync(int id, UpdateDistributorDto dto)
    {
        var json = JsonSerializer.Serialize(dto, JsonOptions);
        var content = new StringContent(json, Encoding.UTF8, "application/json");
        var response = await _httpClient.PutAsync($"api/distributor/{id}", content);
        response.EnsureSuccessStatusCode();
        var result = await response.Content.ReadFromJsonAsync<ApiResponse<DistributorDto>>(JsonOptions);
        return result?.Data;
    }

    /// <summary>Removes a distributor from the system.</summary>
    /// <param name="id">The distributor identifier.</param>
    /// <returns><c>true</c> if deletion was successful.</returns>
    public async Task<bool> DeleteDistributorAsync(int id)
    {
        var response = await _httpClient.DeleteAsync($"api/distributor/{id}");
        return response.IsSuccessStatusCode;
    }

    // ── Distributor Stock ─────────────────────────────────────

    /// <summary>Retrieves stock levels for a specific distributor.</summary>
    /// <param name="distributorId">The distributor identifier.</param>
    /// <returns>List of stock level DTOs held by this distributor.</returns>
    public async Task<List<StockLevelDto>> GetDistributorStockAsync(int distributorId)
    {
        var response = await _httpClient.GetFromJsonAsync<ApiResponse<List<StockLevelDto>>>(
            $"api/distributor/{distributorId}/stock", JsonOptions);
        return response?.Data ?? new List<StockLevelDto>();
    }

    /// <summary>Updates a distributor's stock level for a specific blanket model.</summary>
    /// <param name="distributorId">The distributor identifier.</param>
    /// <param name="dto">Stock update data containing model ID and quantity.</param>
    /// <returns>The updated stock level DTO.</returns>
    public async Task<StockLevelDto?> UpdateDistributorStockAsync(int distributorId, UpdateStockDto dto)
    {
        var json = JsonSerializer.Serialize(dto, JsonOptions);
        var content = new StringContent(json, Encoding.UTF8, "application/json");
        var response = await _httpClient.PutAsync($"api/distributor/{distributorId}/stock", content);
        response.EnsureSuccessStatusCode();
        var result = await response.Content.ReadFromJsonAsync<ApiResponse<StockLevelDto>>(JsonOptions);
        return result?.Data;
    }

    // ── Distributor Orders ────────────────────────────────────

    /// <summary>Retrieves all orders between sellers and distributors.</summary>
    /// <returns>List of distributor order DTOs.</returns>
    public async Task<List<DistributorOrderDto>> GetDistributorOrdersAsync()
    {
        var response = await _httpClient.GetFromJsonAsync<ApiResponse<List<DistributorOrderDto>>>(
            "api/distributor/orders", JsonOptions);
        return response?.Data ?? new List<DistributorOrderDto>();
    }

    // ── Sellers ───────────────────────────────────────────────

    /// <summary>Retrieves all sellers in the supply chain network.</summary>
    /// <returns>List of seller DTOs.</returns>
    public async Task<List<SellerDto>> GetSellersAsync()
    {
        var response = await _httpClient.GetFromJsonAsync<ApiResponse<List<SellerDto>>>(
            "api/seller", JsonOptions);
        return response?.Data ?? new List<SellerDto>();
    }

    /// <summary>Retrieves a single seller by identifier.</summary>
    /// <param name="id">The seller identifier.</param>
    /// <returns>The seller DTO, or <c>null</c> if not found.</returns>
    public async Task<SellerDto?> GetSellerByIdAsync(int id)
    {
        var response = await _httpClient.GetFromJsonAsync<ApiResponse<SellerDto>>(
            $"api/seller/{id}", JsonOptions);
        return response?.Data;
    }

    /// <summary>Registers a new seller under a distributor.</summary>
    /// <param name="dto">The seller creation data including parent distributor.</param>
    /// <returns>The created seller DTO.</returns>
    public async Task<SellerDto?> CreateSellerAsync(CreateSellerDto dto)
    {
        var json = JsonSerializer.Serialize(dto, JsonOptions);
        var content = new StringContent(json, Encoding.UTF8, "application/json");
        var response = await _httpClient.PostAsync("api/seller", content);
        response.EnsureSuccessStatusCode();
        var result = await response.Content.ReadFromJsonAsync<ApiResponse<SellerDto>>(JsonOptions);
        return result?.Data;
    }

    /// <summary>Updates an existing seller's information.</summary>
    /// <param name="id">The seller identifier.</param>
    /// <param name="dto">The fields to update.</param>
    /// <returns>The updated seller DTO.</returns>
    public async Task<SellerDto?> UpdateSellerAsync(int id, UpdateSellerDto dto)
    {
        var json = JsonSerializer.Serialize(dto, JsonOptions);
        var content = new StringContent(json, Encoding.UTF8, "application/json");
        var response = await _httpClient.PutAsync($"api/seller/{id}", content);
        response.EnsureSuccessStatusCode();
        var result = await response.Content.ReadFromJsonAsync<ApiResponse<SellerDto>>(JsonOptions);
        return result?.Data;
    }

    /// <summary>Removes a seller from the system.</summary>
    /// <param name="id">The seller identifier.</param>
    /// <returns><c>true</c> if deletion was successful.</returns>
    public async Task<bool> DeleteSellerAsync(int id)
    {
        var response = await _httpClient.DeleteAsync($"api/seller/{id}");
        return response.IsSuccessStatusCode;
    }

    // ── Seller Stock ──────────────────────────────────────────

    /// <summary>Retrieves stock levels for a specific seller.</summary>
    /// <param name="sellerId">The seller identifier.</param>
    /// <returns>List of stock level DTOs held by this seller.</returns>
    public async Task<List<StockLevelDto>> GetSellerStockAsync(int sellerId)
    {
        var response = await _httpClient.GetFromJsonAsync<ApiResponse<List<StockLevelDto>>>(
            $"api/seller/{sellerId}/stock", JsonOptions);
        return response?.Data ?? new List<StockLevelDto>();
    }

    /// <summary>Updates a seller's stock level for a specific blanket model.</summary>
    /// <param name="sellerId">The seller identifier.</param>
    /// <param name="dto">Stock update data containing model ID and quantity.</param>
    /// <returns>The updated stock level DTO.</returns>
    public async Task<StockLevelDto?> UpdateSellerStockAsync(int sellerId, UpdateStockDto dto)
    {
        var json = JsonSerializer.Serialize(dto, JsonOptions);
        var content = new StringContent(json, Encoding.UTF8, "application/json");
        var response = await _httpClient.PutAsync($"api/seller/{sellerId}/stock", content);
        response.EnsureSuccessStatusCode();
        var result = await response.Content.ReadFromJsonAsync<ApiResponse<StockLevelDto>>(JsonOptions);
        return result?.Data;
    }

    // ── Availability ──────────────────────────────────────────

    /// <summary>
    /// Checks product availability across the entire supply chain
    /// (seller → distributor → manufacturer) for a given quantity.
    /// </summary>
    /// <param name="sellerId">The seller to start the availability check from.</param>
    /// <param name="modelId">The blanket model to check.</param>
    /// <param name="quantity">The desired quantity.</param>
    /// <returns>Availability result showing stock at each supply chain level.</returns>
    public async Task<StockAvailabilityDto?> CheckAvailabilityAsync(int sellerId, int modelId, int quantity)
    {
        var response = await _httpClient.GetFromJsonAsync<ApiResponse<StockAvailabilityDto>>(
            $"api/seller/{sellerId}/availability/{modelId}?quantity={quantity}", JsonOptions);
        return response?.Data;
    }

    // ── Customer Orders ───────────────────────────────────────

    /// <summary>
    /// Places a customer order through the supply chain fulfillment pipeline.
    /// The API automatically cascades through seller → distributor → manufacturer
    /// to fulfil the order based on available stock.
    /// </summary>
    /// <param name="order">The customer order data including items and shipping details.</param>
    /// <returns>Fulfillment result showing orders created at each chain level.</returns>
    public async Task<OrderFulfillmentResultDto?> PlaceOrderAsync(CreateCustomerOrderDto order)
    {
        var json = JsonSerializer.Serialize(order, JsonOptions);
        var content = new StringContent(json, Encoding.UTF8, "application/json");
        var response = await _httpClient.PostAsync("api/seller/orders", content);
        response.EnsureSuccessStatusCode();
        var result = await response.Content.ReadFromJsonAsync<ApiResponse<OrderFulfillmentResultDto>>(JsonOptions);
        return result?.Data;
    }

    /// <summary>Retrieves all customer orders across all sellers.</summary>
    /// <returns>List of customer order DTOs.</returns>
    public async Task<List<CustomerOrderDto>> GetCustomerOrdersAsync()
    {
        var response = await _httpClient.GetFromJsonAsync<ApiResponse<List<CustomerOrderDto>>>(
            "api/seller/orders", JsonOptions);
        return response?.Data ?? new List<CustomerOrderDto>();
    }

    // ── Order Status Updates ──────────────────────────────────

    /// <summary>Updates the status of a customer order (seller level).</summary>
    /// <param name="orderId">The customer order identifier.</param>
    /// <param name="dto">The new status and optional notes.</param>
    /// <returns><c>true</c> if the update succeeded.</returns>
    public async Task<bool> UpdateCustomerOrderStatusAsync(int orderId, UpdateOrderStatusDto dto)
    {
        var json = JsonSerializer.Serialize(dto, JsonOptions);
        var content = new StringContent(json, Encoding.UTF8, "application/json");
        var response = await _httpClient.PatchAsync($"api/seller/orders/{orderId}/status", content);
        return response.IsSuccessStatusCode;
    }

    /// <summary>Updates the status of a distributor order.</summary>
    /// <param name="orderId">The distributor order identifier.</param>
    /// <param name="dto">The new status and optional notes.</param>
    /// <returns><c>true</c> if the update succeeded.</returns>
    public async Task<bool> UpdateDistributorOrderStatusAsync(int orderId, UpdateOrderStatusDto dto)
    {
        var json = JsonSerializer.Serialize(dto, JsonOptions);
        var content = new StringContent(json, Encoding.UTF8, "application/json");
        var response = await _httpClient.PatchAsync($"api/distributor/orders/{orderId}/status", content);
        return response.IsSuccessStatusCode;
    }

    /// <summary>Updates the status of a manufacturer order.</summary>
    /// <param name="orderId">The manufacturer order identifier.</param>
    /// <param name="dto">The new status and optional notes.</param>
    /// <returns><c>true</c> if the update succeeded.</returns>
    public async Task<bool> UpdateManufacturerOrderStatusAsync(int orderId, UpdateOrderStatusDto dto)
    {
        var json = JsonSerializer.Serialize(dto, JsonOptions);
        var content = new StringContent(json, Encoding.UTF8, "application/json");
        var response = await _httpClient.PatchAsync($"api/manufacturer/orders/{orderId}/status", content);
        return response.IsSuccessStatusCode;
    }

    // ── Direct Order Creation ─────────────────────────────────

    /// <summary>Creates a distributor order (seller to distributor).</summary>
    /// <param name="dto">The distributor order creation data.</param>
    /// <returns>The created distributor order DTO.</returns>
    public async Task<DistributorOrderDto?> CreateDistributorOrderAsync(CreateDistributorOrderDto dto)
    {
        var json = JsonSerializer.Serialize(dto, JsonOptions);
        var content = new StringContent(json, Encoding.UTF8, "application/json");
        var response = await _httpClient.PostAsync("api/distributor/orders", content);
        response.EnsureSuccessStatusCode();
        var result = await response.Content.ReadFromJsonAsync<ApiResponse<DistributorOrderDto>>(JsonOptions);
        return result?.Data;
    }

    /// <summary>Creates a manufacturer order (distributor to manufacturer).</summary>
    /// <param name="dto">The manufacturer order creation data.</param>
    /// <returns>The created manufacturer order DTO.</returns>
    public async Task<ManufacturerOrderDto?> CreateManufacturerOrderAsync(CreateManufacturerOrderDto dto)
    {
        var json = JsonSerializer.Serialize(dto, JsonOptions);
        var content = new StringContent(json, Encoding.UTF8, "application/json");
        var response = await _httpClient.PostAsync("api/manufacturer/orders", content);
        response.EnsureSuccessStatusCode();
        var result = await response.Content.ReadFromJsonAsync<ApiResponse<ManufacturerOrderDto>>(JsonOptions);
        return result?.Data;
    }

    // ── Audit Logs ────────────────────────────────────────────

    /// <summary>
    /// Retrieves the most recent audit log entries from the API.
    /// Returns an empty list on any communication failure to prevent UI errors.
    /// </summary>
    /// <returns>List of recent audit log entries, or empty list on failure.</returns>
    public async Task<List<AuditLogDto>> GetRecentAuditLogsAsync()
    {
        try
        {
            var response = await _httpClient.GetFromJsonAsync<ApiResponse<List<AuditLogDto>>>(
                "api/audit/recent", JsonOptions);
            return response?.Data ?? new List<AuditLogDto>();
        }
        catch
        {
            return new List<AuditLogDto>();
        }
    }
}
