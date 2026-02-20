using System.ComponentModel.DataAnnotations;

namespace CozyComfort.Common.DTOs;

/// <summary>
/// DTO for displaying distributor information.
/// </summary>
public class DistributorDto
{
    public int DistributorId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string ContactPerson { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string Region { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public int TotalSellers { get; set; }
    public List<StockLevelDto> StockLevels { get; set; } = new();
}

/// <summary>
/// DTO for creating a new distributor.
/// </summary>
public class CreateDistributorDto
{
    [Required(ErrorMessage = "Distributor name is required.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Name must be 2–100 characters.")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Contact person is required.")]
    [StringLength(100, ErrorMessage = "Contact person cannot exceed 100 characters.")]
    public string ContactPerson { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email is required.")]
    [EmailAddress(ErrorMessage = "Invalid email format.")]
    public string Email { get; set; } = string.Empty;

    [Phone(ErrorMessage = "Invalid phone number format.")]
    public string Phone { get; set; } = string.Empty;

    [StringLength(250, ErrorMessage = "Address cannot exceed 250 characters.")]
    public string Address { get; set; } = string.Empty;

    [Required(ErrorMessage = "Region is required.")]
    [StringLength(100, ErrorMessage = "Region cannot exceed 100 characters.")]
    public string Region { get; set; } = string.Empty;
}

/// <summary>
/// DTO for updating distributor information.
/// </summary>
public class UpdateDistributorDto
{
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Name must be 2–100 characters.")]
    public string? Name { get; set; }

    [StringLength(100, ErrorMessage = "Contact person cannot exceed 100 characters.")]
    public string? ContactPerson { get; set; }

    [EmailAddress(ErrorMessage = "Invalid email format.")]
    public string? Email { get; set; }

    [Phone(ErrorMessage = "Invalid phone number format.")]
    public string? Phone { get; set; }

    [StringLength(250, ErrorMessage = "Address cannot exceed 250 characters.")]
    public string? Address { get; set; }

    [StringLength(100, ErrorMessage = "Region cannot exceed 100 characters.")]
    public string? Region { get; set; }

    public bool? IsActive { get; set; }
}

/// <summary>
/// DTO for updating distributor stock.
/// </summary>
public class UpdateStockDto
{
    [Range(1, int.MaxValue, ErrorMessage = "Model ID must be a positive integer.")]
    public int ModelId { get; set; }

    [Range(0, 1000000, ErrorMessage = "Quantity must be non-negative.")]
    public int Quantity { get; set; }

    [Range(0, 100000, ErrorMessage = "Reorder level must be non-negative.")]
    public int? ReorderLevel { get; set; }
}
