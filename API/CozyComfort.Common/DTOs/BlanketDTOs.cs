using System.ComponentModel.DataAnnotations;

namespace CozyComfort.Common.DTOs;

/// <summary>
/// DTO for displaying blanket model information to clients.
/// </summary>
public class BlanketModelDto
{
    public int ModelId { get; set; }
    public string ModelCode { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Size { get; set; } = string.Empty;
    public decimal? Weight { get; set; }
    public string Color { get; set; } = string.Empty;
    public decimal ManufacturingCost { get; set; }
    public decimal WholesalePrice { get; set; }
    public decimal RetailPrice { get; set; }
    public int ProductionLeadDays { get; set; }
    public bool IsActive { get; set; }
    public string? ImageUrl { get; set; }
    public int ManufacturerStockQuantity { get; set; }
    public List<MaterialDto> Materials { get; set; } = new();
}

/// <summary>
/// DTO for creating a new blanket model.
/// </summary>
public class CreateBlanketModelDto
{
    [Required(ErrorMessage = "Model code is required.")]
    [StringLength(20, MinimumLength = 2, ErrorMessage = "Model code must be 2–20 characters.")]
    public string ModelCode { get; set; } = string.Empty;

    [Required(ErrorMessage = "Name is required.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Name must be 2–100 characters.")]
    public string Name { get; set; } = string.Empty;

    [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters.")]
    public string? Description { get; set; }

    [Required(ErrorMessage = "Size is required.")]
    [StringLength(50, ErrorMessage = "Size cannot exceed 50 characters.")]
    public string Size { get; set; } = string.Empty;

    [Range(0.01, 100, ErrorMessage = "Weight must be between 0.01 and 100 kg.")]
    public decimal? Weight { get; set; }

    [Required(ErrorMessage = "Colour is required.")]
    [StringLength(50, ErrorMessage = "Colour cannot exceed 50 characters.")]
    public string Color { get; set; } = string.Empty;

    [Range(0.01, 100000, ErrorMessage = "Manufacturing cost must be positive.")]
    public decimal ManufacturingCost { get; set; }

    [Range(0.01, 100000, ErrorMessage = "Wholesale price must be positive.")]
    public decimal WholesalePrice { get; set; }

    [Range(0.01, 100000, ErrorMessage = "Retail price must be positive.")]
    public decimal RetailPrice { get; set; }

    [Range(1, 365, ErrorMessage = "Production lead days must be 1–365.")]
    public int ProductionLeadDays { get; set; } = 7;

    public string? ImageUrl { get; set; }
}

/// <summary>
/// DTO for updating an existing blanket model.
/// </summary>
public class UpdateBlanketModelDto
{
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Name must be 2–100 characters.")]
    public string? Name { get; set; }

    [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters.")]
    public string? Description { get; set; }

    [StringLength(50, ErrorMessage = "Size cannot exceed 50 characters.")]
    public string? Size { get; set; }

    [Range(0.01, 100, ErrorMessage = "Weight must be between 0.01 and 100 kg.")]
    public decimal? Weight { get; set; }

    [StringLength(50, ErrorMessage = "Colour cannot exceed 50 characters.")]
    public string? Color { get; set; }

    [Range(0.01, 100000, ErrorMessage = "Manufacturing cost must be positive.")]
    public decimal? ManufacturingCost { get; set; }

    [Range(0.01, 100000, ErrorMessage = "Wholesale price must be positive.")]
    public decimal? WholesalePrice { get; set; }

    [Range(0.01, 100000, ErrorMessage = "Retail price must be positive.")]
    public decimal? RetailPrice { get; set; }

    [Range(1, 365, ErrorMessage = "Production lead days must be 1–365.")]
    public int? ProductionLeadDays { get; set; }

    public bool? IsActive { get; set; }
    public string? ImageUrl { get; set; }
}

/// <summary>
/// DTO for material information.
/// </summary>
public class MaterialDto
{
    public int MaterialId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal UnitCost { get; set; }
    public int QuantityInStock { get; set; }
    public string Unit { get; set; } = string.Empty;
    public int ReorderLevel { get; set; }
}

/// <summary>
/// DTO for creating a new material.
/// </summary>
public class CreateMaterialDto
{
    [Required(ErrorMessage = "Material name is required.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Name must be 2–100 characters.")]
    public string Name { get; set; } = string.Empty;

    [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters.")]
    public string? Description { get; set; }

    [Range(0.01, 100000, ErrorMessage = "Unit cost must be positive.")]
    public decimal UnitCost { get; set; }

    [Range(0, 1000000, ErrorMessage = "Quantity must be non-negative.")]
    public int QuantityInStock { get; set; }

    [Required(ErrorMessage = "Unit of measurement is required.")]
    [StringLength(20, ErrorMessage = "Unit cannot exceed 20 characters.")]
    public string Unit { get; set; } = "meters";

    [Range(0, 100000, ErrorMessage = "Reorder level must be non-negative.")]
    public int ReorderLevel { get; set; } = 100;
}

/// <summary>
/// DTO for updating an existing material.
/// </summary>
public class UpdateMaterialDto
{
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Name must be 2–100 characters.")]
    public string? Name { get; set; }

    [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters.")]
    public string? Description { get; set; }

    [Range(0.01, 100000, ErrorMessage = "Unit cost must be positive.")]
    public decimal? UnitCost { get; set; }

    [Range(0, 1000000, ErrorMessage = "Quantity must be non-negative.")]
    public int? QuantityInStock { get; set; }

    [StringLength(20, ErrorMessage = "Unit cannot exceed 20 characters.")]
    public string? Unit { get; set; }

    [Range(0, 100000, ErrorMessage = "Reorder level must be non-negative.")]
    public int? ReorderLevel { get; set; }
}

/// <summary>
/// DTO for production capacity information.
/// </summary>
public class ProductionCapacityDto
{
    public int ModelId { get; set; }
    public string ModelName { get; set; } = string.Empty;
    public int DailyCapacity { get; set; }
    public int CurrentUtilization { get; set; }
    public int AvailableCapacity => DailyCapacity - CurrentUtilization;
    public DateTime EffectiveFrom { get; set; }
    public DateTime? EffectiveTo { get; set; }
}

/// <summary>
/// DTO for stock level information at any level of the supply chain.
/// </summary>
public class StockLevelDto
{
    public int ModelId { get; set; }
    public string ModelCode { get; set; } = string.Empty;
    public string ModelName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public string Level { get; set; } = string.Empty; // "Manufacturer", "Distributor", "Seller"
    public int? EntityId { get; set; } // DistributorId or SellerId
    public string? EntityName { get; set; }
}

/// <summary>
/// DTO for stock availability check results across the supply chain.
/// </summary>
public class StockAvailabilityDto
{
    public int ModelId { get; set; }
    public string ModelCode { get; set; } = string.Empty;
    public string ModelName { get; set; } = string.Empty;
    public int RequestedQuantity { get; set; }
    public int SellerStock { get; set; }
    public int DistributorStock { get; set; }
    public int ManufacturerStock { get; set; }
    public int TotalAvailable => SellerStock + DistributorStock + ManufacturerStock;
    public bool IsAvailable => TotalAvailable >= RequestedQuantity;
    public string AvailabilitySource { get; set; } = string.Empty;
    public int EstimatedLeadDays { get; set; }
}
