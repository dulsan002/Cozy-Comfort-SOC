using System.ComponentModel.DataAnnotations;

namespace CozyComfort.Common.DTOs;


/// <summary>
/// DTO for displaying customer order information.
/// </summary>
public class CustomerOrderDto
{
    public int OrderId { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public int SellerId { get; set; }
    public string SellerName { get; set; } = string.Empty;
    public string CustomerName { get; set; } = string.Empty;
    public string? CustomerEmail { get; set; }
    public string? CustomerPhone { get; set; }
    public string ShippingAddress { get; set; } = string.Empty;
    public DateTime OrderDate { get; set; }
    public string Status { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
    public string? Notes { get; set; }
    public List<OrderItemDto> Items { get; set; } = new();
}

/// <summary>
/// DTO for creating a new customer order.
/// </summary>
public class CreateCustomerOrderDto
{
    [Range(1, int.MaxValue, ErrorMessage = "Seller ID must be a positive integer.")]
    public int SellerId { get; set; }

    [Required(ErrorMessage = "Customer name is required.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Customer name must be 2–100 characters.")]
    public string CustomerName { get; set; } = string.Empty;

    [EmailAddress(ErrorMessage = "Invalid email format.")]
    public string? CustomerEmail { get; set; }

    [Phone(ErrorMessage = "Invalid phone number format.")]
    public string? CustomerPhone { get; set; }

    [Required(ErrorMessage = "Shipping address is required.")]
    [StringLength(250, ErrorMessage = "Shipping address cannot exceed 250 characters.")]
    public string ShippingAddress { get; set; } = string.Empty;

    [StringLength(500, ErrorMessage = "Notes cannot exceed 500 characters.")]
    public string? Notes { get; set; }

    [Required(ErrorMessage = "At least one order item is required.")]
    [MinLength(1, ErrorMessage = "At least one order item is required.")]
    public List<CreateOrderItemDto> Items { get; set; } = new();
}


/// <summary>
/// DTO for displaying distributor order information.
/// </summary>
public class DistributorOrderDto
{
    public int OrderId { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public int SellerId { get; set; }
    public string SellerName { get; set; } = string.Empty;
    public int DistributorId { get; set; }
    public string DistributorName { get; set; } = string.Empty;
    public int? CustomerOrderId { get; set; }
    public DateTime OrderDate { get; set; }
    public string Status { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
    public string? Notes { get; set; }
    public List<OrderItemDto> Items { get; set; } = new();
}

/// <summary>
/// DTO for creating a distributor order (seller to distributor).
/// </summary>
public class CreateDistributorOrderDto
{
    [Range(1, int.MaxValue, ErrorMessage = "Seller ID must be a positive integer.")]
    public int SellerId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Distributor ID must be a positive integer.")]
    public int DistributorId { get; set; }

    public int? CustomerOrderId { get; set; }

    [StringLength(500, ErrorMessage = "Notes cannot exceed 500 characters.")]
    public string? Notes { get; set; }

    [Required(ErrorMessage = "At least one order item is required.")]
    [MinLength(1, ErrorMessage = "At least one order item is required.")]
    public List<CreateOrderItemDto> Items { get; set; } = new();
}


/// <summary>
/// DTO for displaying manufacturer order information.
/// </summary>
public class ManufacturerOrderDto
{
    public int OrderId { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public int DistributorId { get; set; }
    public string DistributorName { get; set; } = string.Empty;
    public int? DistributorOrderId { get; set; }
    public DateTime OrderDate { get; set; }
    public DateTime? ExpectedDelivery { get; set; }
    public string Status { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
    public string? Notes { get; set; }
    public List<OrderItemDto> Items { get; set; } = new();
}

/// <summary>
/// DTO for creating a manufacturer order (distributor to manufacturer).
/// </summary>
public class CreateManufacturerOrderDto
{
    [Range(1, int.MaxValue, ErrorMessage = "Distributor ID must be a positive integer.")]
    public int DistributorId { get; set; }

    public int? DistributorOrderId { get; set; }

    [StringLength(500, ErrorMessage = "Notes cannot exceed 500 characters.")]
    public string? Notes { get; set; }

    [Required(ErrorMessage = "At least one order item is required.")]
    [MinLength(1, ErrorMessage = "At least one order item is required.")]
    public List<CreateOrderItemDto> Items { get; set; } = new();
}


/// <summary>
/// DTO for displaying order item information.
/// </summary>
public class OrderItemDto
{
    public int OrderItemId { get; set; }
    public int ModelId { get; set; }
    public string ModelCode { get; set; } = string.Empty;
    public string ModelName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal SubTotal { get; set; }
}

/// <summary>
/// DTO for creating an order item.
/// </summary>
public class CreateOrderItemDto
{
    [Range(1, int.MaxValue, ErrorMessage = "Model ID must be a positive integer.")]
    public int ModelId { get; set; }

    [Range(1, 10000, ErrorMessage = "Quantity must be between 1 and 10,000.")]
    public int Quantity { get; set; }
}

/// <summary>
/// DTO for updating order status.
/// </summary>
public class UpdateOrderStatusDto
{
    [Required(ErrorMessage = "Status is required.")]
    [StringLength(50, ErrorMessage = "Status cannot exceed 50 characters.")]
    public string Status { get; set; } = string.Empty;

    [StringLength(500, ErrorMessage = "Notes cannot exceed 500 characters.")]
    public string? Notes { get; set; }
}

/// <summary>
/// DTO for the complete order fulfillment flow result.
/// Shows what happened at each supply chain level when processing an order.
/// </summary>
public class OrderFulfillmentResultDto
{
    public CustomerOrderDto CustomerOrder { get; set; } = null!;
    public List<StockAvailabilityDto> StockChecks { get; set; } = new();
    public DistributorOrderDto? DistributorOrder { get; set; }
    public ManufacturerOrderDto? ManufacturerOrder { get; set; }
    public string FulfillmentStatus { get; set; } = string.Empty;
    public string FulfillmentMessage { get; set; } = string.Empty;
}
