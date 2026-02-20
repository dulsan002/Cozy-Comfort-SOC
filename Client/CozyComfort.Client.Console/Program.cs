using CozyComfort.Client.Console;
using CozyComfort.Common.DTOs;

Console.Title = "Cozy Comfort - Console Client";
const string API_BASE_URL = "http://localhost:5000";

var httpClient = new HttpClient { BaseAddress = new Uri(API_BASE_URL) };
var apiClient = new ApiClient(httpClient);

bool running = true;
while (running)
{
    Console.Clear();
    PrintHeader();
    PrintMainMenu();

    var choice = Console.ReadLine()?.Trim();
    try
    {
        switch (choice)
        {
            case "1": await ViewBlanketCatalog(apiClient); break;
            case "2": await ViewMaterials(apiClient); break;
            case "3": await ViewProductionCapacity(apiClient); break;
            case "4": await ViewManufacturerStock(apiClient); break;
            case "5": await ViewDistributors(apiClient); break;
            case "6": await ViewDistributorStock(apiClient); break;
            case "7": await ViewSellers(apiClient); break;
            case "8": await ViewSellerStock(apiClient); break;
            case "9": await CheckAvailability(apiClient); break;
            case "10": await PlaceCustomerOrder(apiClient); break;
            case "11": await ViewCustomerOrders(apiClient); break;
            case "12": await ViewDistributorOrders(apiClient); break;
            case "13": await ViewManufacturerOrders(apiClient); break;
            case "14": await RunFullDemo(apiClient); break;
            case "0":
                running = false;
                PrintColored("\n  Goodbye! Thank you for using Cozy Comfort.\n", ConsoleColor.Cyan);
                break;
            default:
                PrintColored("\n  Invalid option. Please try again.\n", ConsoleColor.Red);
                break;
        }
    }
    catch (HttpRequestException ex)
    {
        PrintColored($"\n  ERROR: Cannot connect to API at {API_BASE_URL}", ConsoleColor.Red);
        PrintColored($"  Make sure the API is running. Details: {ex.Message}\n", ConsoleColor.Red);
    }
    catch (Exception ex)
    {
        PrintColored($"\n  ERROR: {ex.Message}\n", ConsoleColor.Red);
    }

    if (running)
    {
        PrintColored("\n  Press any key to continue...", ConsoleColor.DarkGray);
        Console.ReadKey();
    }
}

static void PrintHeader()
{
    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.WriteLine(@"
  +--------------------------------------------------------------+
  |         COZY COMFORT SUPPLY CHAIN SYSTEM                     |
  |         SOC-Based Console Client Application                 |
  +--------------------------------------------------------------+");
    Console.ResetColor();
}

static void PrintMainMenu()
{
    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.WriteLine("\n  --- MANUFACTURER SERVICE ---");
    Console.ResetColor();
    Console.WriteLine("   1.  View Blanket Catalog");
    Console.WriteLine("   2.  View Materials");
    Console.WriteLine("   3.  View Production Capacity");
    Console.WriteLine("   4.  View Manufacturer Stock");

    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.WriteLine("\n  --- DISTRIBUTOR SERVICE ---");
    Console.ResetColor();
    Console.WriteLine("   5.  View Distributors");
    Console.WriteLine("   6.  View Distributor Stock");

    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.WriteLine("\n  --- SELLER SERVICE ---");
    Console.ResetColor();
    Console.WriteLine("   7.  View Sellers");
    Console.WriteLine("   8.  View Seller Stock");
    Console.WriteLine("   9.  Check Supply Chain Availability");
    Console.WriteLine("  10.  Place Customer Order");

    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.WriteLine("\n  --- ORDER MANAGEMENT ---");
    Console.ResetColor();
    Console.WriteLine("  11.  View Customer Orders");
    Console.WriteLine("  12.  View Distributor Orders");
    Console.WriteLine("  13.  View Manufacturer Orders");

    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine("\n  14.  Run Full Supply Chain Demo");
    Console.ResetColor();

    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine("   0.  Exit");
    Console.ResetColor();

    Console.Write("\n  Select option: ");
}

static void PrintColored(string text, ConsoleColor color)
{
    Console.ForegroundColor = color;
    Console.Write(text);
    Console.ResetColor();
}

static void PrintSectionHeader(string title)
{
    Console.WriteLine();
    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.WriteLine($"  --- {title} ---");
    Console.ResetColor();
}

static void PrintTableHeader(params string[] headers)
{
    Console.ForegroundColor = ConsoleColor.DarkYellow;
    Console.Write("  ");
    foreach (var h in headers)
        Console.Write(h);
    Console.WriteLine();
    Console.Write("  ");
    Console.WriteLine(new string('─', headers.Sum(h => h.Length)));
    Console.ResetColor();
}

static async Task ViewBlanketCatalog(ApiClient client)
{
    PrintSectionHeader("BLANKET CATALOG (Manufacturer Service)");
    var blankets = await client.GetAllBlanketsAsync();

    if (!blankets.Any())
    {
        Console.WriteLine("  No blankets found.");
        return;
    }

    PrintTableHeader(
        "ID".PadRight(5),
        "Code".PadRight(15),
        "Name".PadRight(30),
        "Size".PadRight(10),
        "Color".PadRight(15),
        "Retail".PadRight(10),
        "Stock".PadRight(8));

    foreach (var b in blankets)
    {
        Console.Write("  ");
        Console.Write($"{b.ModelId}".PadRight(5));
        Console.Write($"{b.ModelCode}".PadRight(15));
        Console.Write($"{b.Name}".PadRight(30));
        Console.Write($"{b.Size}".PadRight(10));
        Console.Write($"{b.Color}".PadRight(15));
        Console.Write($"${b.RetailPrice:F2}".PadRight(10));
        var stockColor = b.ManufacturerStockQuantity > 50 ? ConsoleColor.Green :
                         b.ManufacturerStockQuantity > 10 ? ConsoleColor.Yellow : ConsoleColor.Red;
        PrintColored($"{b.ManufacturerStockQuantity}".PadRight(8), stockColor);
        Console.WriteLine();
    }

    Console.WriteLine($"\n  Total: {blankets.Count} blanket models");
}

static async Task ViewMaterials(ApiClient client)
{
    PrintSectionHeader("MATERIALS (Manufacturer Service)");
    var materials = await client.GetAllMaterialsAsync();

    PrintTableHeader(
        "ID".PadRight(5),
        "Name".PadRight(25),
        "Unit Cost".PadRight(12),
        "Stock".PadRight(10),
        "Unit".PadRight(10));

    foreach (var m in materials)
    {
        Console.Write("  ");
        Console.Write($"{m.MaterialId}".PadRight(5));
        Console.Write($"{m.Name}".PadRight(25));
        Console.Write($"${m.UnitCost:F2}".PadRight(12));
        Console.Write($"{m.QuantityInStock}".PadRight(10));
        Console.WriteLine($"{m.Unit}".PadRight(10));
    }
}

static async Task ViewProductionCapacity(ApiClient client)
{
    PrintSectionHeader("PRODUCTION CAPACITY (Manufacturer Service)");
    var capacity = await client.GetProductionCapacityAsync();

    PrintTableHeader(
        "Model".PadRight(30),
        "Daily Cap".PadRight(12),
        "In Use".PadRight(10),
        "Available".PadRight(12));

    foreach (var c in capacity)
    {
        Console.Write("  ");
        Console.Write($"{c.ModelName}".PadRight(30));
        Console.Write($"{c.DailyCapacity}".PadRight(12));
        Console.Write($"{c.CurrentUtilization}".PadRight(10));
        var availColor = c.AvailableCapacity > 30 ? ConsoleColor.Green :
                         c.AvailableCapacity > 10 ? ConsoleColor.Yellow : ConsoleColor.Red;
        PrintColored($"{c.AvailableCapacity}".PadRight(12), availColor);
        Console.WriteLine();
    }
}

static async Task ViewManufacturerStock(ApiClient client)
{
    PrintSectionHeader("MANUFACTURER STOCK LEVELS");
    var stock = await client.GetManufacturerStockAsync();

    PrintTableHeader(
        "Code".PadRight(15),
        "Model".PadRight(30),
        "Quantity".PadRight(10));

    foreach (var s in stock)
    {
        Console.Write("  ");
        Console.Write($"{s.ModelCode}".PadRight(15));
        Console.Write($"{s.ModelName}".PadRight(30));
        var color = s.Quantity > 100 ? ConsoleColor.Green :
                    s.Quantity > 30 ? ConsoleColor.Yellow : ConsoleColor.Red;
        PrintColored($"{s.Quantity}\n", color);
    }
}

static async Task ViewDistributors(ApiClient client)
{
    PrintSectionHeader("DISTRIBUTORS (Distributor Service)");
    var distributors = await client.GetAllDistributorsAsync();

    PrintTableHeader(
        "ID".PadRight(5),
        "Name".PadRight(35),
        "Region".PadRight(15),
        "Contact".PadRight(20),
        "Sellers".PadRight(10));

    foreach (var d in distributors)
    {
        Console.Write("  ");
        Console.Write($"{d.DistributorId}".PadRight(5));
        Console.Write($"{d.Name}".PadRight(35));
        Console.Write($"{d.Region}".PadRight(15));
        Console.Write($"{d.ContactPerson}".PadRight(20));
        Console.WriteLine($"{d.TotalSellers}".PadRight(10));
    }
}

static async Task ViewDistributorStock(ApiClient client)
{
    PrintSectionHeader("DISTRIBUTOR STOCK");

    var distributors = await client.GetAllDistributorsAsync();
    Console.WriteLine("  Available distributors:");
    foreach (var d in distributors)
        Console.WriteLine($"    {d.DistributorId}. {d.Name} ({d.Region})");

    Console.Write("\n  Enter Distributor ID: ");
    if (!int.TryParse(Console.ReadLine(), out int distId))
    {
        PrintColored("  Invalid ID.\n", ConsoleColor.Red);
        return;
    }

    var stock = await client.GetDistributorStockAsync(distId);
    if (!stock.Any())
    {
        Console.WriteLine("  No stock records found.");
        return;
    }

    PrintTableHeader(
        "Code".PadRight(15),
        "Model".PadRight(30),
        "Quantity".PadRight(10));

    foreach (var s in stock)
    {
        Console.Write("  ");
        Console.Write($"{s.ModelCode}".PadRight(15));
        Console.Write($"{s.ModelName}".PadRight(30));
        var color = s.Quantity > 30 ? ConsoleColor.Green :
                    s.Quantity > 10 ? ConsoleColor.Yellow : ConsoleColor.Red;
        PrintColored($"{s.Quantity}\n", color);
    }
}

static async Task ViewSellers(ApiClient client)
{
    PrintSectionHeader("SELLERS (Seller Service)");
    var sellers = await client.GetAllSellersAsync();

    PrintTableHeader(
        "ID".PadRight(5),
        "Name".PadRight(25),
        "Type".PadRight(10),
        "Distributor".PadRight(35),
        "Contact".PadRight(20));

    foreach (var s in sellers)
    {
        Console.Write("  ");
        Console.Write($"{s.SellerId}".PadRight(5));
        Console.Write($"{s.Name}".PadRight(25));
        var typeColor = s.StoreType == "Online" ? ConsoleColor.Cyan : ConsoleColor.Magenta;
        PrintColored($"{s.StoreType}".PadRight(10), typeColor);
        Console.Write($"{s.DistributorName}".PadRight(35));
        Console.WriteLine($"{s.ContactPerson}".PadRight(20));
    }
}

static async Task ViewSellerStock(ApiClient client)
{
    PrintSectionHeader("SELLER STOCK");

    var sellers = await client.GetAllSellersAsync();
    Console.WriteLine("  Available sellers:");
    foreach (var s in sellers)
        Console.WriteLine($"    {s.SellerId}. {s.Name} ({s.StoreType})");

    Console.Write("\n  Enter Seller ID: ");
    if (!int.TryParse(Console.ReadLine(), out int sellerId))
    {
        PrintColored("  Invalid ID.\n", ConsoleColor.Red);
        return;
    }

    var stock = await client.GetSellerStockAsync(sellerId);
    if (!stock.Any())
    {
        Console.WriteLine("  No stock records found.");
        return;
    }

    PrintTableHeader(
        "Code".PadRight(15),
        "Model".PadRight(30),
        "Quantity".PadRight(10));

    foreach (var s in stock)
    {
        Console.Write("  ");
        Console.Write($"{s.ModelCode}".PadRight(15));
        Console.Write($"{s.ModelName}".PadRight(30));
        var color = s.Quantity > 15 ? ConsoleColor.Green :
                    s.Quantity > 5 ? ConsoleColor.Yellow : ConsoleColor.Red;
        PrintColored($"{s.Quantity}\n", color);
    }
}

static async Task CheckAvailability(ApiClient client)
{
    PrintSectionHeader("SUPPLY CHAIN AVAILABILITY CHECK");

    var sellers = await client.GetAllSellersAsync();
    Console.WriteLine("  Available sellers:");
    foreach (var s in sellers)
        Console.WriteLine($"    {s.SellerId}. {s.Name}");

    Console.Write("\n  Enter Seller ID: ");
    if (!int.TryParse(Console.ReadLine(), out int sellerId))
    {
        PrintColored("  Invalid ID.\n", ConsoleColor.Red);
        return;
    }

    var blankets = await client.GetAllBlanketsAsync();
    Console.WriteLine("\n  Available blanket models:");
    foreach (var b in blankets)
        Console.WriteLine($"    {b.ModelId}. {b.Name} ({b.ModelCode}) - ${b.RetailPrice:F2}");

    Console.Write("\n  Enter Model ID: ");
    if (!int.TryParse(Console.ReadLine(), out int modelId))
    {
        PrintColored("  Invalid ID.\n", ConsoleColor.Red);
        return;
    }

    Console.Write("  Enter Quantity: ");
    if (!int.TryParse(Console.ReadLine(), out int quantity) || quantity <= 0)
    {
        PrintColored("  Invalid quantity.\n", ConsoleColor.Red);
        return;
    }

    var availability = await client.CheckSellerAvailabilityAsync(sellerId, modelId, quantity);
    if (availability == null)
    {
        PrintColored("  Could not check availability.\n", ConsoleColor.Red);
        return;
    }

    Console.WriteLine($"\n  ┌─────────────────────────────────────────────┐");
    Console.WriteLine($"  │  AVAILABILITY REPORT                        │");
    Console.WriteLine($"  ├─────────────────────────────────────────────┤");
    Console.WriteLine($"  │  Model:      {availability.ModelName,-30} │");
    Console.WriteLine($"  │  Requested:  {availability.RequestedQuantity,-30} │");
    Console.WriteLine($"  │  ─────────────────────────────────────────  │");
    Console.WriteLine($"  │  Seller Stock:       {availability.SellerStock,-22} │");
    Console.WriteLine($"  │  Distributor Stock:   {availability.DistributorStock,-21} │");
    Console.WriteLine($"  │  Manufacturer Stock:  {availability.ManufacturerStock,-20} │");
    Console.WriteLine($"  │  Total Available:     {availability.TotalAvailable,-20} │");
    Console.WriteLine($"  │  ─────────────────────────────────────────  │");

    var statusColor = availability.IsAvailable ? ConsoleColor.Green : ConsoleColor.Red;
    var statusText = availability.IsAvailable ? "AVAILABLE" : "INSUFFICIENT STOCK";
    Console.Write($"  │  Status: ");
    PrintColored($"{statusText,-33}", statusColor);
    Console.WriteLine("│");

    Console.WriteLine($"  │  Source: {availability.AvailabilitySource,-34} │");
    Console.WriteLine($"  │  Est. Lead Time: {availability.EstimatedLeadDays} day(s)               │");
    Console.WriteLine($"  └─────────────────────────────────────────────┘");
}

static async Task PlaceCustomerOrder(ApiClient client)
{
    PrintSectionHeader("PLACE CUSTOMER ORDER");

    var sellers = await client.GetAllSellersAsync();
    Console.WriteLine("  Available sellers:");
    foreach (var s in sellers)
        Console.WriteLine($"    {s.SellerId}. {s.Name} ({s.StoreType})");

    Console.Write("\n  Enter Seller ID: ");
    if (!int.TryParse(Console.ReadLine(), out int sellerId))
    {
        PrintColored("  Invalid ID.\n", ConsoleColor.Red);
        return;
    }

    Console.Write("  Customer Name: ");
    var customerName = Console.ReadLine()?.Trim() ?? "John Doe";

    Console.Write("  Customer Email: ");
    var customerEmail = Console.ReadLine()?.Trim() ?? "customer@example.com";

    Console.Write("  Customer Phone: ");
    var customerPhone = Console.ReadLine()?.Trim() ?? "+94-77-0000000";

    Console.Write("  Shipping Address: ");
    var shippingAddress = Console.ReadLine()?.Trim() ?? "123 Main Street, Colombo";

    var blankets = await client.GetAllBlanketsAsync();
    var orderItems = new List<CreateOrderItemDto>();

    bool addingItems = true;
    while (addingItems)
    {
        Console.WriteLine("\n  Available blankets:");
        foreach (var b in blankets)
            Console.WriteLine($"    {b.ModelId}. {b.Name} - ${b.RetailPrice:F2} (Stock: {b.ManufacturerStockQuantity})");

        Console.Write("\n  Enter Model ID (0 to finish): ");
        if (!int.TryParse(Console.ReadLine(), out int modelId) || modelId == 0)
        {
            addingItems = false;
            continue;
        }

        Console.Write("  Quantity: ");
        if (!int.TryParse(Console.ReadLine(), out int qty) || qty <= 0)
        {
            PrintColored("  Invalid quantity.\n", ConsoleColor.Red);
            continue;
        }

        orderItems.Add(new CreateOrderItemDto { ModelId = modelId, Quantity = qty });
        PrintColored($"  Added {qty}x Model #{modelId} to order.\n", ConsoleColor.Green);
    }

    if (!orderItems.Any())
    {
        PrintColored("  No items added. Order cancelled.\n", ConsoleColor.Red);
        return;
    }

    var orderDto = new CreateCustomerOrderDto
    {
        SellerId = sellerId,
        CustomerName = customerName,
        CustomerEmail = customerEmail,
        CustomerPhone = customerPhone,
        ShippingAddress = shippingAddress,
        Items = orderItems
    };

    PrintColored("\n  Processing order through supply chain...\n", ConsoleColor.Yellow);

    var result = await client.PlaceCustomerOrderAsync(orderDto);
    if (result == null)
    {
        PrintColored("  Order processing failed.\n", ConsoleColor.Red);
        return;
    }

    // Display results
    PrintColored("\n  ORDER PLACED SUCCESSFULLY!\n", ConsoleColor.Green);
    Console.WriteLine($"\n  Order Number:   {result.CustomerOrder.OrderNumber}");
    Console.WriteLine($"  Customer:       {result.CustomerOrder.CustomerName}");
    Console.WriteLine($"  Total Amount:   ${result.CustomerOrder.TotalAmount:F2}");
    Console.WriteLine($"  Status:         {result.FulfillmentStatus}");
    Console.WriteLine($"\n  {result.FulfillmentMessage}");

    if (result.StockChecks.Any())
    {
        Console.WriteLine("\n  Supply Chain Stock Checks:");
        foreach (var sc in result.StockChecks)
        {
            Console.Write($"    • {sc.ModelName}: ");
            PrintColored($"{sc.AvailabilitySource}\n", sc.IsAvailable ? ConsoleColor.Green : ConsoleColor.Yellow);
        }
    }

    if (result.DistributorOrder != null)
    {
        PrintColored($"\n  -> Distributor Order: {result.DistributorOrder.OrderNumber}\n", ConsoleColor.Yellow);
    }
    if (result.ManufacturerOrder != null)
    {
        PrintColored($"  -> Manufacturer Order: {result.ManufacturerOrder.OrderNumber}\n", ConsoleColor.Yellow);
        Console.WriteLine($"    Expected Delivery: {result.ManufacturerOrder.ExpectedDelivery:yyyy-MM-dd}");
    }
}

static async Task ViewCustomerOrders(ApiClient client)
{
    PrintSectionHeader("CUSTOMER ORDERS");
    var orders = await client.GetCustomerOrdersAsync();

    if (!orders.Any())
    {
        Console.WriteLine("  No customer orders found.");
        return;
    }

    PrintTableHeader(
        "Order#".PadRight(25),
        "Customer".PadRight(20),
        "Seller".PadRight(22),
        "Total".PadRight(12),
        "Status".PadRight(15),
        "Date".PadRight(12));

    foreach (var o in orders)
    {
        Console.Write("  ");
        Console.Write($"{o.OrderNumber}".PadRight(25));
        Console.Write($"{o.CustomerName}".PadRight(20));
        Console.Write($"{o.SellerName}".PadRight(22));
        Console.Write($"${o.TotalAmount:F2}".PadRight(12));
        var statusColor = o.Status switch
        {
            "Confirmed" => ConsoleColor.Green,
            "Pending" => ConsoleColor.Yellow,
            "Cancelled" => ConsoleColor.Red,
            _ => ConsoleColor.White
        };
        PrintColored($"{o.Status}".PadRight(15), statusColor);
        Console.WriteLine($"{o.OrderDate:yyyy-MM-dd}");
    }
}

static async Task ViewDistributorOrders(ApiClient client)
{
    PrintSectionHeader("DISTRIBUTOR ORDERS");
    var orders = await client.GetDistributorOrdersAsync();

    if (!orders.Any())
    {
        Console.WriteLine("  No distributor orders found.");
        return;
    }

    PrintTableHeader(
        "Order#".PadRight(25),
        "Seller".PadRight(22),
        "Distributor".PadRight(30),
        "Total".PadRight(12),
        "Status".PadRight(15));

    foreach (var o in orders)
    {
        Console.Write("  ");
        Console.Write($"{o.OrderNumber}".PadRight(25));
        Console.Write($"{o.SellerName}".PadRight(22));
        Console.Write($"{o.DistributorName}".PadRight(30));
        Console.Write($"${o.TotalAmount:F2}".PadRight(12));
        PrintColored($"{o.Status}\n", ConsoleColor.Cyan);
    }
}

static async Task ViewManufacturerOrders(ApiClient client)
{
    PrintSectionHeader("MANUFACTURER ORDERS");
    var orders = await client.GetManufacturerOrdersAsync();

    if (!orders.Any())
    {
        Console.WriteLine("  No manufacturer orders found.");
        return;
    }

    PrintTableHeader(
        "Order#".PadRight(25),
        "Distributor".PadRight(30),
        "Total".PadRight(12),
        "Status".PadRight(15),
        "Expected".PadRight(12));

    foreach (var o in orders)
    {
        Console.Write("  ");
        Console.Write($"{o.OrderNumber}".PadRight(25));
        Console.Write($"{o.DistributorName}".PadRight(30));
        Console.Write($"${o.TotalAmount:F2}".PadRight(12));
        PrintColored($"{o.Status}".PadRight(15), ConsoleColor.Cyan);
        Console.WriteLine($"{o.ExpectedDelivery:yyyy-MM-dd}");
    }
}

static async Task RunFullDemo(ApiClient client)
{
    PrintSectionHeader("FULL SUPPLY CHAIN DEMONSTRATION");
    PrintColored("\n  This demo simulates the complete supply chain flow:\n", ConsoleColor.Cyan);
    Console.WriteLine("  Customer -> Seller -> Distributor -> Manufacturer\n");
    Console.Write("  Press Enter to start the demo...");
    Console.ReadLine();

    // Step 1: Show initial state
    PrintColored("\n  STEP 1: INITIAL STATE\n", ConsoleColor.Yellow);
    Console.WriteLine("  Checking initial stock levels across the supply chain...\n");

    var blankets = await client.GetAllBlanketsAsync();
    var firstBlanket = blankets.FirstOrDefault();
    if (firstBlanket == null)
    {
        PrintColored("  No blankets available for demo.\n", ConsoleColor.Red);
        return;
    }

    Console.WriteLine($"  Selected blanket: {firstBlanket.Name} ({firstBlanket.ModelCode})");
    Console.WriteLine($"  Retail Price: ${firstBlanket.RetailPrice:F2}");
    Console.WriteLine($"  Manufacturer Stock: {firstBlanket.ManufacturerStockQuantity}");

    // Step 2: Check availability
    PrintColored("\n  STEP 2: AVAILABILITY CHECK\n", ConsoleColor.Yellow);
    Console.WriteLine("  Checking availability at Seller #1 (Comfort Zone Online)...\n");

    var availability = await client.CheckSellerAvailabilityAsync(1, firstBlanket.ModelId, 5);
    if (availability != null)
    {
        Console.WriteLine($"  Seller Stock:        {availability.SellerStock}");
        Console.WriteLine($"  Distributor Stock:   {availability.DistributorStock}");
        Console.WriteLine($"  Manufacturer Stock:  {availability.ManufacturerStock}");
        Console.WriteLine($"  Total Available:     {availability.TotalAvailable}");
        PrintColored($"  Source: {availability.AvailabilitySource}\n", ConsoleColor.Green);
    }

    // Step 3: Place order
    PrintColored("\n  STEP 3: PLACING CUSTOMER ORDER\n", ConsoleColor.Yellow);
    Console.WriteLine("  Customer 'Demo Customer' ordering 5x {0}...\n", firstBlanket.Name);

    var orderDto = new CreateCustomerOrderDto
    {
        SellerId = 1,
        CustomerName = "Demo Customer",
        CustomerEmail = "demo@example.com",
        CustomerPhone = "+94-77-9999999",
        ShippingAddress = "456 Demo Street, Colombo 07",
        Items = new List<CreateOrderItemDto>
        {
            new() { ModelId = firstBlanket.ModelId, Quantity = 5 }
        }
    };

    var result = await client.PlaceCustomerOrderAsync(orderDto);
    if (result != null)
    {
        PrintColored("  Order placed successfully!\n", ConsoleColor.Green);
        Console.WriteLine($"\n  Customer Order:  {result.CustomerOrder.OrderNumber}");
        Console.WriteLine($"  Total:           ${result.CustomerOrder.TotalAmount:F2}");
        Console.WriteLine($"  Status:          {result.FulfillmentStatus}");

        if (result.DistributorOrder != null)
        {
            PrintColored($"\n  -> Distributor Order: {result.DistributorOrder.OrderNumber}\n", ConsoleColor.Yellow);
        }
        if (result.ManufacturerOrder != null)
        {
            PrintColored($"  -> Manufacturer Order: {result.ManufacturerOrder.OrderNumber}\n", ConsoleColor.Yellow);
        }
    }

    // Step 4: Show final state
    PrintColored("\n  STEP 4: FINAL STATE\n", ConsoleColor.Yellow);
    Console.WriteLine("  Updated stock levels after order:\n");

    var updatedBlanket = await client.GetBlanketByIdAsync(firstBlanket.ModelId);
    if (updatedBlanket != null)
    {
        Console.WriteLine($"  Manufacturer Stock: {firstBlanket.ManufacturerStockQuantity} -> {updatedBlanket.ManufacturerStockQuantity}");
    }

    PrintColored("\n  DEMO COMPLETE\n", ConsoleColor.Green);
    Console.WriteLine("  The supply chain flow has been demonstrated successfully.");
    Console.WriteLine("  Orders cascade through Seller -> Distributor -> Manufacturer");
    Console.WriteLine("  when stock is insufficient at any level.");
}
