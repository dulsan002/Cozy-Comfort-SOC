namespace CozyComfort.Common.Utilities;

/// <summary>
/// Generates unique, human-readable order numbers with prefixes
/// to identify the order type and ensure traceability.
/// Format: {PREFIX}-{YYYYMMDD}-{RANDOM}
/// </summary>
public static class OrderNumberGenerator
{

    /// <summary>
    /// Generates a customer order number (CO-YYYYMMDD-XXXX).
    /// </summary>
    public static string GenerateCustomerOrderNumber()
    {
        return GenerateOrderNumber("CO");
    }

    /// <summary>
    /// Generates a distributor order number (DO-YYYYMMDD-XXXX).
    /// </summary>
    public static string GenerateDistributorOrderNumber()
    {
        return GenerateOrderNumber("DO");
    }

    /// <summary>
    /// Generates a manufacturer order number (MO-YYYYMMDD-XXXX).
    /// </summary>
    public static string GenerateManufacturerOrderNumber()
    {
        return GenerateOrderNumber("MO");
    }

    private static string GenerateOrderNumber(string prefix)
    {
        var datePart = DateTime.UtcNow.ToString("yyyyMMdd");
        var randomPart = Random.Shared.Next(1000, 9999);
        return $"{prefix}-{datePart}-{randomPart}";
    }
}
