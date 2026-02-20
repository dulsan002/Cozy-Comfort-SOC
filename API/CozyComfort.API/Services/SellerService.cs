using CozyComfort.API.Interfaces;
using CozyComfort.API.Models;
using CozyComfort.Common.DTOs;
using CozyComfort.Common.Utilities;
using Microsoft.EntityFrameworkCore;

namespace CozyComfort.API.Services;

/// <summary>
/// Implements the seller service responsible for managing
/// seller operations, customer orders, and the full supply chain
/// order fulfillment flow.
/// 
/// SOA Implementation: This service acts as the primary entry point
/// for customer interactions. It orchestrates the supply chain flow
/// by composing calls to IDistributorService and IManufacturerService,
/// demonstrating SOA service composition and choreography patterns.
/// </summary>
public class SellerService : ISellerService
{
    private readonly CozyComfortDbContext _context;
    private readonly IDistributorService _distributorService;
    private readonly IManufacturerService _manufacturerService;
    private readonly IAuditService _auditService;
    private readonly ILogger<SellerService> _logger;

    public SellerService(
        CozyComfortDbContext context,
        IDistributorService distributorService,
        IManufacturerService manufacturerService,
        IAuditService auditService,
        ILogger<SellerService> logger)
    {
        _context = context;
        _distributorService = distributorService;
        _manufacturerService = manufacturerService;
        _auditService = auditService;
        _logger = logger;
    }

    /// <inheritdoc />
    public async Task<IEnumerable<SellerDto>> GetAllSellersAsync(int? distributorId = null)
    {
        var query = _context.Sellers
            .Include(s => s.Distributor)
            .Include(s => s.SellerStocks)
                .ThenInclude(ss => ss.BlanketModel)
            .Where(s => s.IsActive)
            .AsQueryable();

        if (distributorId.HasValue)
            query = query.Where(s => s.DistributorId == distributorId.Value);

        var sellers = await query
            .OrderBy(s => s.Name)
            .ToListAsync();

        return sellers.Select(MapToDto);
    }

    /// <inheritdoc />
    public async Task<SellerDto?> GetSellerByIdAsync(int sellerId)
    {
        var seller = await _context.Sellers
            .Include(s => s.Distributor)
            .Include(s => s.SellerStocks)
                .ThenInclude(ss => ss.BlanketModel)
            .FirstOrDefaultAsync(s => s.SellerId == sellerId);

        return seller == null ? null : MapToDto(seller);
    }

    /// <inheritdoc />
    public async Task<SellerDto> CreateSellerAsync(CreateSellerDto dto)
    {
        var seller = new Seller
        {
            DistributorId = dto.DistributorId,
            Name = dto.Name,
            ContactPerson = dto.ContactPerson,
            Email = dto.Email,
            Phone = dto.Phone,
            Address = dto.Address,
            StoreType = dto.StoreType,
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _context.Sellers.Add(seller);
        await _context.SaveChangesAsync();

        await _auditService.LogAsync("Seller", seller.SellerId,
            Constants.AuditAction.Created,
            $"Created seller: {seller.Name} ({seller.StoreType})");

        // Reload with navigation properties
        var result = await GetSellerByIdAsync(seller.SellerId);
        return result!;
    }

    /// <inheritdoc />
    public async Task<SellerDto?> UpdateSellerAsync(int sellerId, UpdateSellerDto dto)
    {
        var seller = await _context.Sellers
            .Include(s => s.Distributor)
            .Include(s => s.SellerStocks)
                .ThenInclude(ss => ss.BlanketModel)
            .FirstOrDefaultAsync(s => s.SellerId == sellerId);

        if (seller == null) return null;

        if (dto.Name != null) seller.Name = dto.Name;
        if (dto.ContactPerson != null) seller.ContactPerson = dto.ContactPerson;
        if (dto.Email != null) seller.Email = dto.Email;
        if (dto.Phone != null) seller.Phone = dto.Phone;
        if (dto.Address != null) seller.Address = dto.Address;
        if (dto.StoreType != null) seller.StoreType = dto.StoreType;
        if (dto.IsActive.HasValue) seller.IsActive = dto.IsActive.Value;

        seller.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        await _auditService.LogAsync("Seller", seller.SellerId,
            Constants.AuditAction.Updated,
            $"Updated seller: {seller.Name}");

        return MapToDto(seller);
    }

    /// <inheritdoc />
    public async Task<bool> DeleteSellerAsync(int sellerId)
    {
        var seller = await _context.Sellers.FindAsync(sellerId);
        if (seller == null) return false;

        seller.IsActive = false;
        seller.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        await _auditService.LogAsync("Seller", seller.SellerId,
            Constants.AuditAction.Deleted,
            $"Soft-deleted seller: {seller.Name}");

        return true;
    }

    /// <inheritdoc />
    public async Task<IEnumerable<StockLevelDto>> GetStockLevelsAsync(int sellerId)
    {
        return await _context.SellerStocks
            .Include(ss => ss.BlanketModel)
            .Include(ss => ss.Seller)
            .Where(ss => ss.SellerId == sellerId)
            .Select(ss => new StockLevelDto
            {
                ModelId = ss.ModelId,
                ModelCode = ss.BlanketModel.ModelCode,
                ModelName = ss.BlanketModel.Name,
                Quantity = ss.Quantity,
                Level = Constants.SupplyChainLevel.Seller,
                EntityId = ss.SellerId,
                EntityName = ss.Seller.Name
            })
            .ToListAsync();
    }

    /// <inheritdoc />
    public async Task<StockLevelDto?> UpdateStockAsync(int sellerId, UpdateStockDto dto)
    {
        var stock = await _context.SellerStocks
            .Include(ss => ss.BlanketModel)
            .Include(ss => ss.Seller)
            .FirstOrDefaultAsync(ss => ss.SellerId == sellerId && ss.ModelId == dto.ModelId);

        if (stock == null)
        {
            // Create new stock entry
            var blanket = await _context.BlanketModels.FindAsync(dto.ModelId);
            var seller = await _context.Sellers.FindAsync(sellerId);
            if (blanket == null || seller == null) return null;

            stock = new SellerStock
            {
                SellerId = sellerId,
                ModelId = dto.ModelId,
                Quantity = dto.Quantity,
                UpdatedAt = DateTime.UtcNow
            };
            _context.SellerStocks.Add(stock);
            await _context.SaveChangesAsync();

            await _auditService.LogAsync("SellerStock", stock.StockId,
                Constants.AuditAction.StockUpdated,
                $"New stock entry created for model #{dto.ModelId} at seller #{sellerId}: {dto.Quantity} units");

            stock = await _context.SellerStocks
                .Include(ss => ss.BlanketModel)
                .Include(ss => ss.Seller)
                .FirstAsync(ss => ss.StockId == stock.StockId);
        }
        else
        {
            var oldQty = stock.Quantity;
            stock.Quantity = dto.Quantity;
            stock.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            await _auditService.LogAsync("SellerStock", stock.StockId,
                Constants.AuditAction.StockUpdated,
                $"Stock updated for {stock.BlanketModel.Name} at {stock.Seller.Name}: {oldQty} -> {dto.Quantity}");
        }

        return new StockLevelDto
        {
            ModelId = stock.ModelId,
            ModelCode = stock.BlanketModel.ModelCode,
            ModelName = stock.BlanketModel.Name,
            Quantity = stock.Quantity,
            Level = Constants.SupplyChainLevel.Seller,
            EntityId = stock.SellerId,
            EntityName = stock.Seller.Name
        };
    }

    /// <inheritdoc />
    public async Task<IEnumerable<CustomerOrderDto>> GetAllOrdersAsync(int? sellerId = null)
    {
        var query = _context.CustomerOrders
            .Include(o => o.Seller)
            .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.BlanketModel)
            .AsQueryable();

        if (sellerId.HasValue)
            query = query.Where(o => o.SellerId == sellerId.Value);

        var orders = await query
            .OrderByDescending(o => o.OrderDate)
            .ToListAsync();

        return orders.Select(MapOrderToDto);
    }

    /// <inheritdoc />
    public async Task<CustomerOrderDto?> GetOrderByIdAsync(int orderId)
    {
        var order = await _context.CustomerOrders
            .Include(o => o.Seller)
            .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.BlanketModel)
            .FirstOrDefaultAsync(o => o.OrderId == orderId);

        return order == null ? null : MapOrderToDto(order);
    }

    /// <inheritdoc />
    public async Task<OrderFulfillmentResultDto> PlaceOrderAsync(CreateCustomerOrderDto dto)
    {
        _logger.LogInformation("Supply chain order fulfillment initiated");
        _logger.LogInformation("Customer: {Customer}, Seller: #{SellerId}", dto.CustomerName, dto.SellerId);

        var seller = await _context.Sellers
            .Include(s => s.Distributor)
            .FirstOrDefaultAsync(s => s.SellerId == dto.SellerId);

        if (seller == null)
            throw new ArgumentException($"Seller #{dto.SellerId} not found");

        // STEP 1: Create the customer order
        var order = new CustomerOrder
        {
            OrderNumber = OrderNumberGenerator.GenerateCustomerOrderNumber(),
            SellerId = dto.SellerId,
            CustomerName = dto.CustomerName,
            CustomerEmail = dto.CustomerEmail,
            CustomerPhone = dto.CustomerPhone,
            ShippingAddress = dto.ShippingAddress,
            Notes = dto.Notes,
            OrderDate = DateTime.UtcNow,
            Status = Constants.OrderStatus.Pending,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        decimal totalAmount = 0;
        var orderItems = new List<CustomerOrderItem>();
        var stockChecks = new List<StockAvailabilityDto>();
        var itemsForDistributor = new List<CreateOrderItemDto>();

        // STEP 2: Check seller stock for each item
        foreach (var item in dto.Items)
        {
            var blanket = await _context.BlanketModels.FindAsync(item.ModelId);
            if (blanket == null)
                throw new ArgumentException($"Blanket model #{item.ModelId} not found");

            var unitPrice = blanket.RetailPrice;
            var subTotal = unitPrice * item.Quantity;
            totalAmount += subTotal;

            orderItems.Add(new CustomerOrderItem
            {
                ModelId = item.ModelId,
                Quantity = item.Quantity,
                UnitPrice = unitPrice,
                SubTotal = subTotal
            });

            // Check seller stock
            var sellerStock = await _context.SellerStocks
                .FirstOrDefaultAsync(ss => ss.SellerId == dto.SellerId && ss.ModelId == item.ModelId);

            var sellerQty = sellerStock?.Quantity ?? 0;

            _logger.LogInformation("Step 2 - Seller stock check for {Model}: {Qty} available, {Required} needed",
                blanket.Name, sellerQty, item.Quantity);

            if (sellerQty >= item.Quantity)
            {
                // Sufficient seller stock
                sellerStock!.Quantity -= item.Quantity;
                sellerStock.UpdatedAt = DateTime.UtcNow;

                stockChecks.Add(new StockAvailabilityDto
                {
                    ModelId = item.ModelId,
                    ModelCode = blanket.ModelCode,
                    ModelName = blanket.Name,
                    RequestedQuantity = item.Quantity,
                    SellerStock = sellerQty,
                    AvailabilitySource = "Seller Stock",
                    EstimatedLeadDays = 0
                });

                _logger.LogInformation("  Fulfilled from seller stock");
            }
            else
            {
                // Insufficient seller stock - need distributor
                if (sellerStock != null && sellerStock.Quantity > 0)
                {
                    sellerStock.Quantity = 0;
                    sellerStock.UpdatedAt = DateTime.UtcNow;
                }

                var shortfall = item.Quantity - sellerQty;
                itemsForDistributor.Add(new CreateOrderItemDto
                {
                    ModelId = item.ModelId,
                    Quantity = shortfall
                });

                // Check full supply chain availability
                var availability = await CheckAvailabilityAsync(dto.SellerId, item.ModelId, item.Quantity);
                stockChecks.Add(availability);

                _logger.LogInformation("  -> Shortfall of {Qty}, escalating to distributor", shortfall);
            }
        }

        order.TotalAmount = totalAmount;
        order.Status = Constants.OrderStatus.Confirmed;

        _context.CustomerOrders.Add(order);
        await _context.SaveChangesAsync();

        foreach (var item in orderItems)
        {
            item.OrderId = order.OrderId;
            _context.CustomerOrderItems.Add(item);
        }
        await _context.SaveChangesAsync();

        // STEP 3: Create distributor order for shortfall items
        DistributorOrderDto? distributorOrderDto = null;
        ManufacturerOrderDto? manufacturerOrderDto = null;

        if (itemsForDistributor.Any())
        {
            _logger.LogInformation("Step 3 - Creating distributor order for {Count} items", itemsForDistributor.Count);

            var distOrderDto = new CreateDistributorOrderDto
            {
                SellerId = dto.SellerId,
                DistributorId = seller.DistributorId,
                CustomerOrderId = order.OrderId,
                Notes = $"Auto-generated from customer order {order.OrderNumber}",
                Items = itemsForDistributor
            };

            distributorOrderDto = await _distributorService.ProcessOrderAsync(distOrderDto);

            // Check if a manufacturer order was also created
            var mfgOrders = await _context.ManufacturerOrders
                .Include(mo => mo.Distributor)
                .Include(mo => mo.OrderItems)
                    .ThenInclude(oi => oi.BlanketModel)
                .Where(mo => mo.DistributorOrderId == distributorOrderDto.OrderId)
                .OrderByDescending(mo => mo.CreatedAt)
                .FirstOrDefaultAsync();

            if (mfgOrders != null)
            {
                manufacturerOrderDto = new ManufacturerOrderDto
                {
                    OrderId = mfgOrders.OrderId,
                    OrderNumber = mfgOrders.OrderNumber,
                    DistributorId = mfgOrders.DistributorId,
                    DistributorName = mfgOrders.Distributor?.Name ?? string.Empty,
                    OrderDate = mfgOrders.OrderDate,
                    ExpectedDelivery = mfgOrders.ExpectedDelivery,
                    Status = mfgOrders.Status,
                    TotalAmount = mfgOrders.TotalAmount,
                    Items = mfgOrders.OrderItems.Select(oi => new OrderItemDto
                    {
                        OrderItemId = oi.OrderItemId,
                        ModelId = oi.ModelId,
                        ModelCode = oi.BlanketModel?.ModelCode ?? string.Empty,
                        ModelName = oi.BlanketModel?.Name ?? string.Empty,
                        Quantity = oi.Quantity,
                        UnitPrice = oi.UnitPrice,
                        SubTotal = oi.SubTotal
                    }).ToList()
                };
            }
        }

        await _auditService.LogAsync("CustomerOrder", order.OrderId,
            Constants.AuditAction.OrderPlaced,
            $"Customer order {order.OrderNumber} placed by {dto.CustomerName}, Total: {totalAmount:C}");

        _logger.LogInformation("Order fulfillment complete: {OrderNumber}", order.OrderNumber);

        // Build fulfillment result
        var fulfillmentStatus = itemsForDistributor.Any()
            ? (manufacturerOrderDto != null ? "Escalated to Manufacturer" : "Fulfilled via Distributor")
            : "Fulfilled from Seller Stock";

        var fulfillmentMessage = BuildFulfillmentMessage(fulfillmentStatus, order.OrderNumber,
            distributorOrderDto, manufacturerOrderDto);

        return new OrderFulfillmentResultDto
        {
            CustomerOrder = (await GetOrderByIdAsync(order.OrderId))!,
            StockChecks = stockChecks,
            DistributorOrder = distributorOrderDto,
            ManufacturerOrder = manufacturerOrderDto,
            FulfillmentStatus = fulfillmentStatus,
            FulfillmentMessage = fulfillmentMessage
        };
    }

    /// <inheritdoc />
    public async Task<CustomerOrderDto?> UpdateOrderStatusAsync(int orderId, UpdateOrderStatusDto dto)
    {
        var order = await _context.CustomerOrders
            .Include(o => o.Seller)
            .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.BlanketModel)
            .FirstOrDefaultAsync(o => o.OrderId == orderId);

        if (order == null) return null;

        var oldStatus = order.Status;
        order.Status = dto.Status;
        if (dto.Notes != null) order.Notes = dto.Notes;
        order.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        await _auditService.LogAsync("CustomerOrder", order.OrderId,
            Constants.AuditAction.StatusChanged,
            $"Status changed: {oldStatus} -> {dto.Status}");

        return MapOrderToDto(order);
    }

    /// <inheritdoc />
    public async Task<StockAvailabilityDto> CheckAvailabilityAsync(int sellerId, int modelId, int quantity)
    {
        var seller = await _context.Sellers.FindAsync(sellerId);
        if (seller == null)
            throw new ArgumentException($"Seller #{sellerId} not found");

        var blanket = await _context.BlanketModels.FindAsync(modelId);
        if (blanket == null)
            throw new ArgumentException($"Blanket model #{modelId} not found");

        // Check seller stock
        var sellerStock = await _context.SellerStocks
            .FirstOrDefaultAsync(ss => ss.SellerId == sellerId && ss.ModelId == modelId);
        var sellerQty = sellerStock?.Quantity ?? 0;

        // Check distributor stock
        var distStock = await _context.DistributorStocks
            .FirstOrDefaultAsync(ds => ds.DistributorId == seller.DistributorId && ds.ModelId == modelId);
        var distQty = distStock?.Quantity ?? 0;

        // Check manufacturer stock
        var mfgStockLevel = await _manufacturerService.GetStockLevelAsync(modelId);
        var mfgQty = mfgStockLevel?.Quantity ?? 0;

        // Determine best fulfillment source
        string source;
        int leadDays;
        if (sellerQty >= quantity)
        {
            source = "Seller Stock";
            leadDays = 0;
        }
        else if (sellerQty + distQty >= quantity)
        {
            source = "Seller + Distributor Stock";
            leadDays = 2;
        }
        else if (sellerQty + distQty + mfgQty >= quantity)
        {
            source = "Full Supply Chain (Seller + Distributor + Manufacturer)";
            leadDays = 5;
        }
        else
        {
            source = "Requires Production - Partial availability";
            leadDays = blanket.ProductionLeadDays + 5;
        }

        return new StockAvailabilityDto
        {
            ModelId = modelId,
            ModelCode = blanket.ModelCode,
            ModelName = blanket.Name,
            RequestedQuantity = quantity,
            SellerStock = sellerQty,
            DistributorStock = distQty,
            ManufacturerStock = mfgQty,
            AvailabilitySource = source,
            EstimatedLeadDays = leadDays
        };
    }

    private static string BuildFulfillmentMessage(string status, string orderNumber,
        DistributorOrderDto? distOrder, ManufacturerOrderDto? mfgOrder)
    {
        var message = $"Customer order {orderNumber} has been processed. Status: {status}. ";

        if (distOrder != null)
            message += $"Distributor order {distOrder.OrderNumber} created. ";

        if (mfgOrder != null)
            message += $"Manufacturer order {mfgOrder.OrderNumber} created (Expected delivery: {mfgOrder.ExpectedDelivery:yyyy-MM-dd}). ";

        return message;
    }

    private static SellerDto MapToDto(Seller s)
    {
        return new SellerDto
        {
            SellerId = s.SellerId,
            DistributorId = s.DistributorId,
            DistributorName = s.Distributor?.Name ?? string.Empty,
            Name = s.Name,
            ContactPerson = s.ContactPerson,
            Email = s.Email,
            Phone = s.Phone,
            Address = s.Address,
            StoreType = s.StoreType,
            IsActive = s.IsActive,
            StockLevels = s.SellerStocks.Select(ss => new StockLevelDto
            {
                ModelId = ss.ModelId,
                ModelCode = ss.BlanketModel.ModelCode,
                ModelName = ss.BlanketModel.Name,
                Quantity = ss.Quantity,
                Level = Constants.SupplyChainLevel.Seller,
                EntityId = ss.SellerId,
                EntityName = s.Name
            }).ToList()
        };
    }

    private static CustomerOrderDto MapOrderToDto(CustomerOrder order)
    {
        return new CustomerOrderDto
        {
            OrderId = order.OrderId,
            OrderNumber = order.OrderNumber,
            SellerId = order.SellerId,
            SellerName = order.Seller?.Name ?? string.Empty,
            CustomerName = order.CustomerName,
            CustomerEmail = order.CustomerEmail,
            CustomerPhone = order.CustomerPhone,
            ShippingAddress = order.ShippingAddress,
            OrderDate = order.OrderDate,
            Status = order.Status,
            TotalAmount = order.TotalAmount,
            Notes = order.Notes,
            Items = order.OrderItems.Select(oi => new OrderItemDto
            {
                OrderItemId = oi.OrderItemId,
                ModelId = oi.ModelId,
                ModelCode = oi.BlanketModel?.ModelCode ?? string.Empty,
                ModelName = oi.BlanketModel?.Name ?? string.Empty,
                Quantity = oi.Quantity,
                UnitPrice = oi.UnitPrice,
                SubTotal = oi.SubTotal
            }).ToList()
        };
    }
}
