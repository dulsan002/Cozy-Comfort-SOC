namespace CozyComfort.Common.Utilities;

/// <summary>
/// Centralized constants used across the application.
/// Ensures consistency in status values and other magic strings.
/// </summary>
public static class Constants
{
    /// <summary>
    /// Order status values used across all order types.
    /// </summary>
    public static class OrderStatus
    {
        public const string Pending = "Pending";
        public const string Confirmed = "Confirmed";
        public const string Processing = "Processing";
        public const string Shipped = "Shipped";
        public const string Delivered = "Delivered";
        public const string Cancelled = "Cancelled";
        public const string PartiallyFulfilled = "PartiallyFulfilled";

        public static readonly string[] AllStatuses = { Pending, Confirmed, Processing, Shipped, Delivered, Cancelled, PartiallyFulfilled };

        public static bool IsValid(string status) => AllStatuses.Contains(status);
    }

    /// <summary>
    /// Store types for sellers.
    /// </summary>
    public static class StoreType
    {
        public const string Online = "Online";
        public const string Physical = "Physical";

        public static readonly string[] AllTypes = { Online, Physical };

        public static bool IsValid(string type) => AllTypes.Contains(type);
    }

    /// <summary>
    /// Blanket size options.
    /// </summary>
    public static class BlanketSize
    {
        public const string Single = "Single";
        public const string Double = "Double";
        public const string Queen = "Queen";
        public const string King = "King";

        public static readonly string[] AllSizes = { Single, Double, Queen, King };

        public static bool IsValid(string size) => AllSizes.Contains(size);
    }

    /// <summary>
    /// Supply chain levels for stock tracking.
    /// </summary>
    public static class SupplyChainLevel
    {
        public const string Manufacturer = "Manufacturer";
        public const string Distributor = "Distributor";
        public const string Seller = "Seller";
    }

    /// <summary>
    /// Audit log action types.
    /// </summary>
    public static class AuditAction
    {
        public const string Created = "Created";
        public const string Updated = "Updated";
        public const string Deleted = "Deleted";
        public const string StatusChanged = "StatusChanged";
        public const string StockUpdated = "StockUpdated";
        public const string OrderPlaced = "OrderPlaced";
        public const string OrderFulfilled = "OrderFulfilled";
    }
}
