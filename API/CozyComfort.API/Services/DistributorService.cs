using CozyComfort.API.Interfaces;
using CozyComfort.API.Models;
using CozyComfort.Common.DTOs;
using CozyComfort.Common.Utilities;
using Microsoft.EntityFrameworkCore;

namespace CozyComfort.API.Services;

/// <summary>
/// Implements the distributor service responsible for managing
/// distributor operations, inventory, and order processing.
/// 
/// SOA Implementation: This service acts as an intermediary,
/// coordinating between seller demands and manufacturer supply.
/// It uses service composition to call IManufacturerService when needed.
/// </summary>
public class DistributorService : IDistributorService
{
    private readonly CozyComfortDbContext _context;
    private readonly IManufacturerService _manufacturerService;
    private readonly IAuditService _auditService;
    private readonly ILogger<DistributorService> _logger;

    public DistributorService(
        CozyComfortDbContext context,
        IManufacturerService manufacturerService,
        IAuditService auditService,
        ILogger<DistributorService> logger)
    {
        _context = context;
        _manufacturerService = manufacturerService;
        _auditService = auditService;
        _logger = logger;
    }

    /// <inheritdoc />
    public async Task<IEnumerable<DistributorDto>> GetAllDistributorsAsync()
    {
        var distributors = await _context.Distributors
            .Include(d => d.Sellers)
            .Include(d => d.DistributorStocks)
                .ThenInclude(ds => ds.BlanketModel)
            .Where(d => d.IsActive)
            .OrderBy(d => d.Name)
            .ToListAsync();

        return distributors.Select(MapToDto);
    }

    /// <inheritdoc />
    public async Task<DistributorDto?> GetDistributorByIdAsync(int distributorId)
    {
        var distributor = await _context.Distributors
            .Include(d => d.Sellers)
            .Include(d => d.DistributorStocks)
                .ThenInclude(ds => ds.BlanketModel)
            .FirstOrDefaultAsync(d => d.DistributorId == distributorId);

        return distributor == null ? null : MapToDto(distributor);
    }

    /// <inheritdoc />
    public async Task<DistributorDto> CreateDistributorAsync(CreateDistributorDto dto)
    {
        var distributor = new Distributor
        {
            Name = dto.Name,
            ContactPerson = dto.ContactPerson,
            Email = dto.Email,
            Phone = dto.Phone,
            Address = dto.Address,
            Region = dto.Region,
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _context.Distributors.Add(distributor);
        await _context.SaveChangesAsync();

        await _auditService.LogAsync("Distributor", distributor.DistributorId,
            Constants.AuditAction.Created,
            $"Created distributor: {distributor.Name}");

        return MapToDto(distributor);
    }

    /// <inheritdoc />
    public async Task<DistributorDto?> UpdateDistributorAsync(int distributorId, UpdateDistributorDto dto)
    {
        var distributor = await _context.Distributors
            .Include(d => d.Sellers)
            .Include(d => d.DistributorStocks)
                .ThenInclude(ds => ds.BlanketModel)
            .FirstOrDefaultAsync(d => d.DistributorId == distributorId);

        if (distributor == null) return null;

        if (dto.Name != null) distributor.Name = dto.Name;
        if (dto.ContactPerson != null) distributor.ContactPerson = dto.ContactPerson;
        if (dto.Email != null) distributor.Email = dto.Email;
        if (dto.Phone != null) distributor.Phone = dto.Phone;
        if (dto.Address != null) distributor.Address = dto.Address;
        if (dto.Region != null) distributor.Region = dto.Region;
        if (dto.IsActive.HasValue) distributor.IsActive = dto.IsActive.Value;

        distributor.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        await _auditService.LogAsync("Distributor", distributor.DistributorId,
            Constants.AuditAction.Updated,
            $"Updated distributor: {distributor.Name}");

        return MapToDto(distributor);
    }

    /// <inheritdoc />
    public async Task<bool> DeleteDistributorAsync(int distributorId)
    {
        var distributor = await _context.Distributors.FindAsync(distributorId);
        if (distributor == null) return false;

        distributor.IsActive = false;
        distributor.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        await _auditService.LogAsync("Distributor", distributor.DistributorId,
            Constants.AuditAction.Deleted,
            $"Soft-deleted distributor: {distributor.Name}");

        return true;
    }

    /// <inheritdoc />
    public async Task<IEnumerable<StockLevelDto>> GetStockLevelsAsync(int distributorId)
    {
        return await _context.DistributorStocks
            .Include(ds => ds.BlanketModel)
            .Include(ds => ds.Distributor)
            .Where(ds => ds.DistributorId == distributorId)
            .Select(ds => new StockLevelDto
            {
                ModelId = ds.ModelId,
                ModelCode = ds.BlanketModel.ModelCode,
                ModelName = ds.BlanketModel.Name,
                Quantity = ds.Quantity,
                Level = Constants.SupplyChainLevel.Distributor,
                EntityId = ds.DistributorId,
                EntityName = ds.Distributor.Name
            })
            .ToListAsync();
    }

    /// <inheritdoc />
    public async Task<StockLevelDto?> GetStockLevelAsync(int distributorId, int modelId)
    {
        var stock = await _context.DistributorStocks
            .Include(ds => ds.BlanketModel)
            .Include(ds => ds.Distributor)
            .FirstOrDefaultAsync(ds => ds.DistributorId == distributorId && ds.ModelId == modelId);

        if (stock == null) return null;

        return new StockLevelDto
        {
            ModelId = stock.ModelId,
            ModelCode = stock.BlanketModel.ModelCode,
            ModelName = stock.BlanketModel.Name,
            Quantity = stock.Quantity,
            Level = Constants.SupplyChainLevel.Distributor,
            EntityId = stock.DistributorId,
            EntityName = stock.Distributor.Name
        };
    }

    /// <inheritdoc />
    public async Task<StockLevelDto?> UpdateStockAsync(int distributorId, UpdateStockDto dto)
    {
        var stock = await _context.DistributorStocks
            .Include(ds => ds.BlanketModel)
            .Include(ds => ds.Distributor)
            .FirstOrDefaultAsync(ds => ds.DistributorId == distributorId && ds.ModelId == dto.ModelId);

        if (stock == null)
        {
            // Create new stock entry
            var blanket = await _context.BlanketModels.FindAsync(dto.ModelId);
            var distributor = await _context.Distributors.FindAsync(distributorId);
            if (blanket == null || distributor == null) return null;

            stock = new DistributorStock
            {
                DistributorId = distributorId,
                ModelId = dto.ModelId,
                Quantity = dto.Quantity,
                ReorderLevel = dto.ReorderLevel ?? 10,
                UpdatedAt = DateTime.UtcNow
            };
            _context.DistributorStocks.Add(stock);
            await _context.SaveChangesAsync();

            await _auditService.LogAsync("DistributorStock", stock.StockId,
                Constants.AuditAction.StockUpdated,
                $"New stock entry created for model #{dto.ModelId} at distributor #{distributorId}: {dto.Quantity} units");

            // Reload with navigation properties
            stock = await _context.DistributorStocks
                .Include(ds => ds.BlanketModel)
                .Include(ds => ds.Distributor)
                .FirstAsync(ds => ds.StockId == stock.StockId);
        }
        else
        {
            var oldQty = stock.Quantity;
            stock.Quantity = dto.Quantity;
            if (dto.ReorderLevel.HasValue) stock.ReorderLevel = dto.ReorderLevel.Value;
            stock.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            await _auditService.LogAsync("DistributorStock", stock.StockId,
                Constants.AuditAction.StockUpdated,
                $"Stock updated for {stock.BlanketModel.Name} at {stock.Distributor.Name}: {oldQty} -> {dto.Quantity}");
        }

        return new StockLevelDto
        {
            ModelId = stock.ModelId,
            ModelCode = stock.BlanketModel.ModelCode,
            ModelName = stock.BlanketModel.Name,
            Quantity = stock.Quantity,
            Level = Constants.SupplyChainLevel.Distributor,
            EntityId = stock.DistributorId,
            EntityName = stock.Distributor.Name
        };
    }

    /// <inheritdoc />
    public async Task<IEnumerable<DistributorOrderDto>> GetAllOrdersAsync(int? distributorId = null)
    {
        var query = _context.DistributorOrders
            .Include(o => o.Seller)
            .Include(o => o.Distributor)
            .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.BlanketModel)
            .AsQueryable();

        if (distributorId.HasValue)
            query = query.Where(o => o.DistributorId == distributorId.Value);

        var orders = await query
            .OrderByDescending(o => o.OrderDate)
            .ToListAsync();

        return orders.Select(MapOrderToDto);
    }

    /// <inheritdoc />
    public async Task<DistributorOrderDto?> GetOrderByIdAsync(int orderId)
    {
        var order = await _context.DistributorOrders
            .Include(o => o.Seller)
            .Include(o => o.Distributor)
            .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.BlanketModel)
            .FirstOrDefaultAsync(o => o.OrderId == orderId);

        return order == null ? null : MapOrderToDto(order);
    }

    /// <inheritdoc />
    public async Task<DistributorOrderDto> ProcessOrderAsync(CreateDistributorOrderDto dto)
    {
        _logger.LogInformation("Processing distributor order from Seller #{SellerId} to Distributor #{DistributorId}",
            dto.SellerId, dto.DistributorId);

        var order = new DistributorOrder
        {
            OrderNumber = OrderNumberGenerator.GenerateDistributorOrderNumber(),
            SellerId = dto.SellerId,
            DistributorId = dto.DistributorId,
            CustomerOrderId = dto.CustomerOrderId,
            OrderDate = DateTime.UtcNow,
            Status = Constants.OrderStatus.Pending,
            Notes = dto.Notes,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        decimal totalAmount = 0;
        var orderItems = new List<DistributorOrderItem>();
        var itemsNeedingManufacturer = new List<CreateOrderItemDto>();

        foreach (var item in dto.Items)
        {
            var blanket = await _context.BlanketModels.FindAsync(item.ModelId);
            if (blanket == null)
                throw new ArgumentException($"Blanket model #{item.ModelId} not found");

            var unitPrice = blanket.WholesalePrice;
            var subTotal = unitPrice * item.Quantity;
            totalAmount += subTotal;

            orderItems.Add(new DistributorOrderItem
            {
                ModelId = item.ModelId,
                Quantity = item.Quantity,
                UnitPrice = unitPrice,
                SubTotal = subTotal
            });

            // Check distributor stock
            var distStock = await _context.DistributorStocks
                .FirstOrDefaultAsync(ds => ds.DistributorId == dto.DistributorId && ds.ModelId == item.ModelId);

            if (distStock != null && distStock.Quantity >= item.Quantity)
            {
                // Sufficient distributor stock - deduct
                distStock.Quantity -= item.Quantity;
                distStock.UpdatedAt = DateTime.UtcNow;
                _logger.LogInformation("Fulfilled {Qty} of model #{ModelId} from distributor stock",
                    item.Quantity, item.ModelId);
            }
            else
            {
                // Insufficient - need to request from manufacturer
                var shortfall = item.Quantity - (distStock?.Quantity ?? 0);
                if (distStock != null)
                {
                    distStock.Quantity = 0;
                    distStock.UpdatedAt = DateTime.UtcNow;
                }

                itemsNeedingManufacturer.Add(new CreateOrderItemDto
                {
                    ModelId = item.ModelId,
                    Quantity = shortfall
                });

                _logger.LogInformation("Shortfall of {Qty} for model #{ModelId} - escalating to manufacturer",
                    shortfall, item.ModelId);
            }
        }

        order.TotalAmount = totalAmount;
        order.Status = Constants.OrderStatus.Confirmed;

        _context.DistributorOrders.Add(order);
        await _context.SaveChangesAsync();

        foreach (var item in orderItems)
        {
            item.OrderId = order.OrderId;
            _context.DistributorOrderItems.Add(item);
        }
        await _context.SaveChangesAsync();

        // If there are shortfalls, create a manufacturer order
        if (itemsNeedingManufacturer.Any())
        {
            var mfgOrderDto = new CreateManufacturerOrderDto
            {
                DistributorId = dto.DistributorId,
                DistributorOrderId = order.OrderId,
                Notes = $"Auto-generated from distributor order {order.OrderNumber}",
                Items = itemsNeedingManufacturer
            };

            await _manufacturerService.ProcessOrderAsync(mfgOrderDto);
            _logger.LogInformation("Created manufacturer order for shortfall items");
        }

        await _auditService.LogAsync("DistributorOrder", order.OrderId,
            Constants.AuditAction.OrderPlaced,
            $"Distributor order {order.OrderNumber} placed, Total: {totalAmount:C}");

        return (await GetOrderByIdAsync(order.OrderId))!;
    }

    /// <inheritdoc />
    public async Task<DistributorOrderDto?> UpdateOrderStatusAsync(int orderId, UpdateOrderStatusDto dto)
    {
        var order = await _context.DistributorOrders
            .Include(o => o.Seller)
            .Include(o => o.Distributor)
            .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.BlanketModel)
            .FirstOrDefaultAsync(o => o.OrderId == orderId);

        if (order == null) return null;

        var oldStatus = order.Status;
        order.Status = dto.Status;
        if (dto.Notes != null) order.Notes = dto.Notes;
        order.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        await _auditService.LogAsync("DistributorOrder", order.OrderId,
            Constants.AuditAction.StatusChanged,
            $"Status changed: {oldStatus} -> {dto.Status}");

        return MapOrderToDto(order);
    }

    /// <inheritdoc />
    public async Task<StockAvailabilityDto> CheckAvailabilityAsync(int distributorId, int modelId, int quantity)
    {
        var blanket = await _context.BlanketModels.FindAsync(modelId);
        if (blanket == null)
            throw new ArgumentException($"Blanket model #{modelId} not found");

        // Check distributor stock
        var distStock = await _context.DistributorStocks
            .FirstOrDefaultAsync(ds => ds.DistributorId == distributorId && ds.ModelId == modelId);
        var distQty = distStock?.Quantity ?? 0;

        // Check manufacturer stock
        var mfgStock = await _manufacturerService.GetStockLevelAsync(modelId);
        var mfgQty = mfgStock?.Quantity ?? 0;

        // Determine source and lead time
        string source;
        int leadDays;
        if (distQty >= quantity)
        {
            source = "Distributor Stock";
            leadDays = 1; // Next day delivery from distributor
        }
        else if (distQty + mfgQty >= quantity)
        {
            source = "Distributor + Manufacturer Stock";
            leadDays = 3; // Manufacturer to distributor shipping
        }
        else
        {
            source = "Requires Production";
            leadDays = blanket.ProductionLeadDays + 3; // Production + shipping
        }

        return new StockAvailabilityDto
        {
            ModelId = modelId,
            ModelCode = blanket.ModelCode,
            ModelName = blanket.Name,
            RequestedQuantity = quantity,
            DistributorStock = distQty,
            ManufacturerStock = mfgQty,
            AvailabilitySource = source,
            EstimatedLeadDays = leadDays
        };
    }

    private static DistributorDto MapToDto(Distributor d)
    {
        return new DistributorDto
        {
            DistributorId = d.DistributorId,
            Name = d.Name,
            ContactPerson = d.ContactPerson,
            Email = d.Email,
            Phone = d.Phone,
            Address = d.Address,
            Region = d.Region,
            IsActive = d.IsActive,
            TotalSellers = d.Sellers.Count(s => s.IsActive),
            StockLevels = d.DistributorStocks.Select(ds => new StockLevelDto
            {
                ModelId = ds.ModelId,
                ModelCode = ds.BlanketModel.ModelCode,
                ModelName = ds.BlanketModel.Name,
                Quantity = ds.Quantity,
                Level = Constants.SupplyChainLevel.Distributor,
                EntityId = ds.DistributorId,
                EntityName = d.Name
            }).ToList()
        };
    }

    private static DistributorOrderDto MapOrderToDto(DistributorOrder order)
    {
        return new DistributorOrderDto
        {
            OrderId = order.OrderId,
            OrderNumber = order.OrderNumber,
            SellerId = order.SellerId,
            SellerName = order.Seller?.Name ?? string.Empty,
            DistributorId = order.DistributorId,
            DistributorName = order.Distributor?.Name ?? string.Empty,
            CustomerOrderId = order.CustomerOrderId,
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
