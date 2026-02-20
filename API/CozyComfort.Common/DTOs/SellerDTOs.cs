using System.ComponentModel.DataAnnotations;

namespace CozyComfort.Common.DTOs;

/// <summary>
/// DTO for displaying seller information.
/// </summary>
public class SellerDto
{
    public int SellerId { get; set; }
    public int DistributorId { get; set; }
    public string DistributorName { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string ContactPerson { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string StoreType { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public List<StockLevelDto> StockLevels { get; set; } = new();
}

/// <summary>
/// DTO for creating a new seller.
/// </summary>
public class CreateSellerDto
{
    [Range(1, int.MaxValue, ErrorMessage = "Distributor ID must be a positive integer.")]
    public int DistributorId { get; set; }

    [Required(ErrorMessage = "Seller name is required.")]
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

    [Required(ErrorMessage = "Store type is required.")]
    [StringLength(50, ErrorMessage = "Store type cannot exceed 50 characters.")]
    public string StoreType { get; set; } = "Physical";
}

/// <summary>
/// DTO for updating seller information.
/// </summary>
public class UpdateSellerDto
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

    [StringLength(50, ErrorMessage = "Store type cannot exceed 50 characters.")]
    public string? StoreType { get; set; }

    public bool? IsActive { get; set; }
}
