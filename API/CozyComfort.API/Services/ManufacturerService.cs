using CozyComfort.API.Interfaces;
using CozyComfort.API.Models;
using CozyComfort.Common.DTOs;
using CozyComfort.Common.Utilities;
using Microsoft.EntityFrameworkCore;

namespace CozyComfort.API.Services;

/// <summary>
/// Implements the manufacturer service responsible for managing
/// blanket models, materials, production capacity, and stock levels.
/// 
/// SOA Implementation: This service encapsulates all manufacturer
/// domain logic and exposes it through a well-defined interface.
/// It operates independently and can be scaled horizontally.
/// </summary>
public class ManufacturerService : IManufacturerService
{
    private readonly CozyComfortDbContext _context;
    private readonly IAuditService _auditService;
    private readonly ILogger<ManufacturerService> _logger;

    public ManufacturerService(
        CozyComfortDbContext context,
        IAuditService auditService,
        ILogger<ManufacturerService> logger)
    {
        _context = context;
        _auditService = auditService;
        _logger = logger;
    }

    /// <inheritdoc />
    public async Task<IEnumerable<BlanketModelDto>> GetAllBlanketModelsAsync()
    {
        var models = await _context.BlanketModels
            .Include(m => m.BlanketMaterials)
                .ThenInclude(bm => bm.Material)
            .Include(m => m.ManufacturerStock)
            .Where(m => m.IsActive)
            .OrderBy(m => m.Name)
            .ToListAsync();

        return models.Select(MapToDto);
    }

    /// <inheritdoc />
    public async Task<BlanketModelDto?> GetBlanketModelByIdAsync(int modelId)
    {
        var model = await _context.BlanketModels
            .Include(m => m.BlanketMaterials)
                .ThenInclude(bm => bm.Material)
            .Include(m => m.ManufacturerStock)
            .FirstOrDefaultAsync(m => m.ModelId == modelId);

        return model == null ? null : MapToDto(model);
    }

    /// <inheritdoc />
    public async Task<BlanketModelDto?> GetBlanketModelByCodeAsync(string modelCode)
    {
        var model = await _context.BlanketModels
            .Include(m => m.BlanketMaterials)
                .ThenInclude(bm => bm.Material)
            .Include(m => m.ManufacturerStock)
            .FirstOrDefaultAsync(m => m.ModelCode == modelCode);

        return model == null ? null : MapToDto(model);
    }

    /// <inheritdoc />
    public async Task<BlanketModelDto> CreateBlanketModelAsync(CreateBlanketModelDto dto)
    {
        var model = new BlanketModel
        {
            ModelCode = dto.ModelCode,
            Name = dto.Name,
            Description = dto.Description,
            Size = dto.Size,
            Weight = dto.Weight,
            Color = dto.Color,
            ManufacturingCost = dto.ManufacturingCost,
            WholesalePrice = dto.WholesalePrice,
            RetailPrice = dto.RetailPrice,
            ProductionLeadDays = dto.ProductionLeadDays,
            ImageUrl = dto.ImageUrl,
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _context.BlanketModels.Add(model);
        await _context.SaveChangesAsync();

        // Create initial stock record with 0 quantity
        var stock = new ManufacturerStock
        {
            ModelId = model.ModelId,
            Quantity = 0,
            UpdatedAt = DateTime.UtcNow
        };
        _context.ManufacturerStocks.Add(stock);
        await _context.SaveChangesAsync();

        await _auditService.LogAsync("BlanketModel", model.ModelId,
            Constants.AuditAction.Created,
            $"Created blanket model: {model.Name} ({model.ModelCode})");

        _logger.LogInformation("Created blanket model {ModelCode}: {Name}", model.ModelCode, model.Name);

        return MapToDto(model);
    }

    /// <inheritdoc />
    public async Task<BlanketModelDto?> UpdateBlanketModelAsync(int modelId, UpdateBlanketModelDto dto)
    {
        var model = await _context.BlanketModels
            .Include(m => m.BlanketMaterials)
                .ThenInclude(bm => bm.Material)
            .Include(m => m.ManufacturerStock)
            .FirstOrDefaultAsync(m => m.ModelId == modelId);

        if (model == null) return null;

        // Apply partial updates
        if (dto.Name != null) model.Name = dto.Name;
        if (dto.Description != null) model.Description = dto.Description;
        if (dto.Size != null) model.Size = dto.Size;
        if (dto.Weight.HasValue) model.Weight = dto.Weight.Value;
        if (dto.Color != null) model.Color = dto.Color;
        if (dto.ManufacturingCost.HasValue) model.ManufacturingCost = dto.ManufacturingCost.Value;
        if (dto.WholesalePrice.HasValue) model.WholesalePrice = dto.WholesalePrice.Value;
        if (dto.RetailPrice.HasValue) model.RetailPrice = dto.RetailPrice.Value;
        if (dto.ProductionLeadDays.HasValue) model.ProductionLeadDays = dto.ProductionLeadDays.Value;
        if (dto.IsActive.HasValue) model.IsActive = dto.IsActive.Value;
        if (dto.ImageUrl != null) model.ImageUrl = dto.ImageUrl;

        model.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        await _auditService.LogAsync("BlanketModel", model.ModelId,
            Constants.AuditAction.Updated,
            $"Updated blanket model: {model.Name}");

        return MapToDto(model);
    }

    /// <inheritdoc />
    public async Task<bool> DeleteBlanketModelAsync(int modelId)
    {
        var model = await _context.BlanketModels.FindAsync(modelId);
        if (model == null) return false;

        model.IsActive = false;
        model.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        await _auditService.LogAsync("BlanketModel", model.ModelId,
            Constants.AuditAction.Deleted,
            $"Soft-deleted blanket model: {model.Name}");

        return true;
    }

    /// <inheritdoc />
    public async Task<IEnumerable<MaterialDto>> GetAllMaterialsAsync()
    {
        return await _context.Materials
            .OrderBy(m => m.Name)
            .Select(m => new MaterialDto
            {
                MaterialId = m.MaterialId,
                Name = m.Name,
                Description = m.Description,
                UnitCost = m.UnitCost,
                QuantityInStock = m.QuantityInStock,
                Unit = m.Unit,
                ReorderLevel = m.ReorderLevel
            })
            .ToListAsync();
    }

    /// <inheritdoc />
    public async Task<MaterialDto?> GetMaterialByIdAsync(int materialId)
    {
        var material = await _context.Materials.FindAsync(materialId);
        if (material == null) return null;

        return new MaterialDto
        {
            MaterialId = material.MaterialId,
            Name = material.Name,
            Description = material.Description,
            UnitCost = material.UnitCost,
            QuantityInStock = material.QuantityInStock,
            Unit = material.Unit,
            ReorderLevel = material.ReorderLevel
        };
    }

    /// <inheritdoc />
    public async Task<MaterialDto> CreateMaterialAsync(CreateMaterialDto dto)
    {
        var material = new Material
        {
            Name = dto.Name,
            Description = dto.Description,
            UnitCost = dto.UnitCost,
            QuantityInStock = dto.QuantityInStock,
            Unit = dto.Unit,
            ReorderLevel = dto.ReorderLevel,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _context.Materials.Add(material);
        await _context.SaveChangesAsync();

        await _auditService.LogAsync("Material", material.MaterialId,
            Constants.AuditAction.Created,
            $"Created material: {material.Name}");

        return new MaterialDto
        {
            MaterialId = material.MaterialId,
            Name = material.Name,
            Description = material.Description,
            UnitCost = material.UnitCost,
            QuantityInStock = material.QuantityInStock,
            Unit = material.Unit,
            ReorderLevel = material.ReorderLevel
        };
    }

    /// <inheritdoc />
    public async Task<MaterialDto?> UpdateMaterialAsync(int materialId, UpdateMaterialDto dto)
    {
        var material = await _context.Materials.FindAsync(materialId);
        if (material == null) return null;

        if (dto.Name != null) material.Name = dto.Name;
        if (dto.Description != null) material.Description = dto.Description;
        if (dto.UnitCost.HasValue) material.UnitCost = dto.UnitCost.Value;
        if (dto.QuantityInStock.HasValue) material.QuantityInStock = dto.QuantityInStock.Value;
        if (dto.Unit != null) material.Unit = dto.Unit;
        if (dto.ReorderLevel.HasValue) material.ReorderLevel = dto.ReorderLevel.Value;
        material.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        await _auditService.LogAsync("Material", material.MaterialId,
            Constants.AuditAction.Updated,
            $"Updated material: {material.Name}");

        return new MaterialDto
        {
            MaterialId = material.MaterialId,
            Name = material.Name,
            Description = material.Description,
            UnitCost = material.UnitCost,
            QuantityInStock = material.QuantityInStock,
            Unit = material.Unit,
            ReorderLevel = material.ReorderLevel
        };
    }

    /// <inheritdoc />
    public async Task<bool> DeleteMaterialAsync(int materialId)
    {
        var material = await _context.Materials.FindAsync(materialId);
        if (material == null) return false;

        _context.Materials.Remove(material);
        await _context.SaveChangesAsync();

        await _auditService.LogAsync("Material", material.MaterialId,
            Constants.AuditAction.Deleted,
            $"Deleted material: {material.Name}");

        return true;
    }

    /// <inheritdoc />
    public async Task<IEnumerable<ProductionCapacityDto>> GetProductionCapacityAsync()
    {
        return await _context.ProductionCapacities
            .Include(pc => pc.BlanketModel)
            .Where(pc => pc.EffectiveTo == null || pc.EffectiveTo >= DateTime.UtcNow)
            .Select(pc => new ProductionCapacityDto
            {
                ModelId = pc.ModelId,
                ModelName = pc.BlanketModel.Name,
                DailyCapacity = pc.DailyCapacity,
                CurrentUtilization = pc.CurrentUtilization,
                EffectiveFrom = pc.EffectiveFrom,
                EffectiveTo = pc.EffectiveTo
            })
            .ToListAsync();
    }

    /// <inheritdoc />
    public async Task<ProductionCapacityDto?> GetProductionCapacityByModelAsync(int modelId)
    {
        var capacity = await _context.ProductionCapacities
            .Include(pc => pc.BlanketModel)
            .Where(pc => pc.ModelId == modelId && (pc.EffectiveTo == null || pc.EffectiveTo >= DateTime.UtcNow))
            .OrderByDescending(pc => pc.EffectiveFrom)
            .FirstOrDefaultAsync();

        if (capacity == null) return null;

        return new ProductionCapacityDto
        {
            ModelId = capacity.ModelId,
            ModelName = capacity.BlanketModel.Name,
            DailyCapacity = capacity.DailyCapacity,
            CurrentUtilization = capacity.CurrentUtilization,
            EffectiveFrom = capacity.EffectiveFrom,
            EffectiveTo = capacity.EffectiveTo
        };
    }

    /// <inheritdoc />
    public async Task<IEnumerable<StockLevelDto>> GetAllStockLevelsAsync()
    {
        return await _context.ManufacturerStocks
            .Include(s => s.BlanketModel)
            .Select(s => new StockLevelDto
            {
                ModelId = s.ModelId,
                ModelCode = s.BlanketModel.ModelCode,
                ModelName = s.BlanketModel.Name,
                Quantity = s.Quantity,
                Level = Constants.SupplyChainLevel.Manufacturer
            })
            .ToListAsync();
    }

    /// <inheritdoc />
    public async Task<StockLevelDto?> GetStockLevelAsync(int modelId)
    {
        var stock = await _context.ManufacturerStocks
            .Include(s => s.BlanketModel)
            .FirstOrDefaultAsync(s => s.ModelId == modelId);

        if (stock == null) return null;

        return new StockLevelDto
        {
            ModelId = stock.ModelId,
            ModelCode = stock.BlanketModel.ModelCode,
            ModelName = stock.BlanketModel.Name,
            Quantity = stock.Quantity,
            Level = Constants.SupplyChainLevel.Manufacturer
        };
    }

    /// <inheritdoc />
    public async Task<StockLevelDto?> UpdateStockLevelAsync(int modelId, int quantity)
    {
        var stock = await _context.ManufacturerStocks
            .Include(s => s.BlanketModel)
            .FirstOrDefaultAsync(s => s.ModelId == modelId);

        if (stock == null) return null;

        var oldQuantity = stock.Quantity;
        stock.Quantity = quantity;
        stock.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        await _auditService.LogAsync("ManufacturerStock", stock.StockId,
            Constants.AuditAction.StockUpdated,
            $"Stock updated for {stock.BlanketModel.Name}: {oldQuantity} -> {quantity}");

        return new StockLevelDto
        {
            ModelId = stock.ModelId,
            ModelCode = stock.BlanketModel.ModelCode,
            ModelName = stock.BlanketModel.Name,
            Quantity = stock.Quantity,
            Level = Constants.SupplyChainLevel.Manufacturer
        };
    }

    /// <inheritdoc />
    public async Task<IEnumerable<ManufacturerOrderDto>> GetAllOrdersAsync()
    {
        return await _context.ManufacturerOrders
            .Include(o => o.Distributor)
            .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.BlanketModel)
            .OrderByDescending(o => o.OrderDate)
            .ToListAsync()
            .ContinueWith(t => t.Result.Select(MapOrderToDto));
    }

    /// <inheritdoc />
    public async Task<ManufacturerOrderDto?> GetOrderByIdAsync(int orderId)
    {
        var order = await _context.ManufacturerOrders
            .Include(o => o.Distributor)
            .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.BlanketModel)
            .FirstOrDefaultAsync(o => o.OrderId == orderId);

        return order == null ? null : MapOrderToDto(order);
    }

    /// <inheritdoc />
    public async Task<ManufacturerOrderDto> ProcessOrderAsync(CreateManufacturerOrderDto dto)
    {
        _logger.LogInformation("Processing manufacturer order from Distributor #{DistributorId}", dto.DistributorId);

        var order = new ManufacturerOrder
        {
            OrderNumber = OrderNumberGenerator.GenerateManufacturerOrderNumber(),
            DistributorId = dto.DistributorId,
            DistributorOrderId = dto.DistributorOrderId,
            OrderDate = DateTime.UtcNow,
            Status = Constants.OrderStatus.Pending,
            Notes = dto.Notes,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        decimal totalAmount = 0;
        int maxLeadDays = 0;
        var orderItems = new List<ManufacturerOrderItem>();

        foreach (var item in dto.Items)
        {
            var blanket = await _context.BlanketModels.FindAsync(item.ModelId);
            if (blanket == null)
                throw new ArgumentException($"Blanket model #{item.ModelId} not found");

            var unitPrice = blanket.WholesalePrice;
            var subTotal = unitPrice * item.Quantity;
            totalAmount += subTotal;

            if (blanket.ProductionLeadDays > maxLeadDays)
                maxLeadDays = blanket.ProductionLeadDays;

            orderItems.Add(new ManufacturerOrderItem
            {
                ModelId = item.ModelId,
                Quantity = item.Quantity,
                UnitPrice = unitPrice,
                SubTotal = subTotal
            });

            // Deduct from manufacturer stock if available
            var stock = await _context.ManufacturerStocks
                .FirstOrDefaultAsync(s => s.ModelId == item.ModelId);

            if (stock != null && stock.Quantity > 0)
            {
                var deduction = Math.Min(stock.Quantity, item.Quantity);
                stock.Quantity -= deduction;
                stock.UpdatedAt = DateTime.UtcNow;
            }
        }

        order.TotalAmount = totalAmount;
        order.ExpectedDelivery = DateTime.UtcNow.AddDays(maxLeadDays);
        order.Status = Constants.OrderStatus.Confirmed;

        _context.ManufacturerOrders.Add(order);
        await _context.SaveChangesAsync();

        // Add order items with the generated OrderId
        foreach (var item in orderItems)
        {
            item.OrderId = order.OrderId;
            _context.ManufacturerOrderItems.Add(item);
        }
        await _context.SaveChangesAsync();

        await _auditService.LogAsync("ManufacturerOrder", order.OrderId,
            Constants.AuditAction.OrderPlaced,
            $"Manufacturer order {order.OrderNumber} placed by Distributor #{dto.DistributorId}, Total: {totalAmount:C}");

        // Reload with navigation properties
        var result = await GetOrderByIdAsync(order.OrderId);
        return result!;
    }

    /// <inheritdoc />
    public async Task<ManufacturerOrderDto?> UpdateOrderStatusAsync(int orderId, UpdateOrderStatusDto dto)
    {
        var order = await _context.ManufacturerOrders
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

        await _auditService.LogAsync("ManufacturerOrder", order.OrderId,
            Constants.AuditAction.StatusChanged,
            $"Status changed: {oldStatus} -> {dto.Status}");

        return MapOrderToDto(order);
    }

    private static BlanketModelDto MapToDto(BlanketModel model)
    {
        return new BlanketModelDto
        {
            ModelId = model.ModelId,
            ModelCode = model.ModelCode,
            Name = model.Name,
            Description = model.Description,
            Size = model.Size,
            Weight = model.Weight,
            Color = model.Color,
            ManufacturingCost = model.ManufacturingCost,
            WholesalePrice = model.WholesalePrice,
            RetailPrice = model.RetailPrice,
            ProductionLeadDays = model.ProductionLeadDays,
            IsActive = model.IsActive,
            ImageUrl = model.ImageUrl,
            ManufacturerStockQuantity = model.ManufacturerStock?.Quantity ?? 0,
            Materials = model.BlanketMaterials.Select(bm => new MaterialDto
            {
                MaterialId = bm.Material.MaterialId,
                Name = bm.Material.Name,
                Description = bm.Material.Description,
                UnitCost = bm.Material.UnitCost,
                QuantityInStock = bm.Material.QuantityInStock,
                Unit = bm.Material.Unit,
                ReorderLevel = bm.Material.ReorderLevel
            }).ToList()
        };
    }

    private static ManufacturerOrderDto MapOrderToDto(ManufacturerOrder order)
    {
        return new ManufacturerOrderDto
        {
            OrderId = order.OrderId,
            OrderNumber = order.OrderNumber,
            DistributorId = order.DistributorId,
            DistributorName = order.Distributor?.Name ?? string.Empty,
            DistributorOrderId = order.DistributorOrderId,
            OrderDate = order.OrderDate,
            ExpectedDelivery = order.ExpectedDelivery,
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
