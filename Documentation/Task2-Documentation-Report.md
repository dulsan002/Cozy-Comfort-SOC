# Task 2 — Code Documentation Report

## Cozy Comfort: Blanket Manufacturing Supply Chain System

**Module:** Service-Oriented Computing (SOC)  
**Student:** _[Your Name]_  
**Date:** February 2026

---

## Table of Contents

1. [Introduction](#1-introduction)
2. [System Overview](#2-system-overview)
3. [Architecture & Design Decisions](#3-architecture--design-decisions)
4. [SOA Principles Mapping](#4-soa-principles-mapping)
5. [Service Contracts & Interfaces](#5-service-contracts--interfaces)
6. [Service Composition & Dependency Injection](#6-service-composition--dependency-injection)
7. [Data Transfer Objects & Validation](#7-data-transfer-objects--validation)
8. [Middleware Pipeline](#8-middleware-pipeline)
9. [Client Applications](#9-client-applications)
10. [Database Configuration](#10-database-configuration)
11. [API Documentation](#11-api-documentation)
12. [Design Diagrams](#12-design-diagrams)
13. [Technology Justification](#13-technology-justification)
14. [Testing & Validation](#14-testing--validation)
15. [Challenges & Future Improvements](#15-challenges--future-improvements)
16. [Conclusion](#16-conclusion)

---

## 1. Introduction

Cozy Comfort is a comprehensive supply chain management system designed for a blanket manufacturing company. It models the complete chain from raw material procurement and blanket production through regional distribution to final retail sales.

The system was designed and built using **Service-Oriented Architecture (SOA)** principles, exposing discrete business capabilities as loosely coupled services that communicate through well-defined contracts. This report documents the codebase, explaining the design decisions, architectural patterns, and SOA principle adherence.

### Problem Statement

A blanket manufacturer needs a unified system to manage:

- A **catalog** of blanket models and raw materials.
- **Stock levels** at three tiers: manufacturer, distributor, and seller.
- An **order fulfillment flow** that automatically cascades from customer → seller → distributor → manufacturer when stock is insufficient.
- **Audit logging** for traceability of all operations.

---

## 2. System Overview

### Supply Chain Flow

```
Customer → Seller → Distributor → Manufacturer
```

When a customer places an order, the system checks seller stock first. If insufficient, it escalates to the distributor. If the distributor also lacks stock, a manufacturer order is created. This multi-tier order fulfillment flow is the core business logic.

### Project Structure

| Layer | Project | Purpose |
|-------|---------|---------|
| **API / Services** | `CozyComfort.API` | ASP.NET Core 8 Web API — hosts all SOA services |
| **Shared Library** | `CozyComfort.Common` | DTOs, constants, and utilities shared across all projects |
| **Web Client** | `CozyComfort.Client.Web` | ASP.NET MVC + Bootstrap 5 — role-based UI |
| **Console Client** | `CozyComfort.Client.Console` | .NET Console App — interactive menu-driven client |

The **API project** is the composition root where all services are assembled, following the SOA pattern of a central service host.

---

## 3. Architecture & Design Decisions

### 3.1 Why Service-Oriented Architecture?

SOA was chosen because the supply chain domain naturally decomposes into independent business services:

- **ManufacturerService** — manages product catalog, materials, production capacity, and stock.
- **DistributorService** — manages regional distribution, stock, and order fulfilment.
- **SellerService** — manages retail operations, customer orders, and supply chain orchestration.
- **AuditService** — cross-cutting concern for traceability.

Each service encapsulates its own business logic and can be developed, tested, and maintained independently.

### 3.2 Key Design Patterns

| Pattern | Where Used | Benefit |
|---------|-----------|---------|
| **Service Interface Contracts** | `IManufacturerService`, `IDistributorService`, `ISellerService`, `IAuditService` | Defines clear boundaries; consumers depend on abstractions |
| **Dependency Injection** | `Program.cs` — `AddScoped<>()` | Loose coupling; services can be swapped without code changes |
| **Service Composition** | `SellerService` → `DistributorService` → `ManufacturerService` | Builds complex business flows from simpler services |
| **Repository Pattern** | EF Core `DbContext` | Data access is abstracted from business logic |
| **DTO Pattern** | `CozyComfort.Common/DTOs/` | Decouples internal models from external contracts |
| **Middleware Pipeline** | `ExceptionHandlingMiddleware`, `RequestLoggingMiddleware` | Cross-cutting concerns handled uniformly |
| **API Response Wrapper** | `ApiResponse<T>` | Standardised response format across all endpoints |

---

## 4. SOA Principles Mapping

### 4.1 Service Contract

Each service has a well-defined C# interface that acts as its contract. Consumers only depend on the interface, never the implementation.

```csharp
/// <summary>
/// Defines the service contract for manufacturer-related operations.
/// SOA Principle: This interface acts as a well-defined service contract,
/// enabling loose coupling between the service implementation and consumers.
/// </summary>
public interface IManufacturerService
{
    Task<IEnumerable<BlanketModelDto>> GetAllBlanketModelsAsync();
    Task<BlanketModelDto?> GetBlanketModelByIdAsync(int id);
    Task<BlanketModelDto> CreateBlanketModelAsync(CreateBlanketModelDto dto);
    // ... additional operations
}
```

### 4.2 Loose Coupling

Services are registered via .NET's built-in Dependency Injection container. Controllers and other services never reference concrete implementations — only interfaces:

```csharp
// Program.cs — Composition Root
builder.Services.AddScoped<IAuditService, AuditService>();
builder.Services.AddScoped<IManufacturerService, ManufacturerService>();
builder.Services.AddScoped<IDistributorService, DistributorService>();
builder.Services.AddScoped<ISellerService, SellerService>();
```

This means any service implementation can be replaced (e.g. for testing or migration) without modifying consumers.

### 4.3 Service Abstraction

Implementation details (database queries, EF Core usage, stock algorithms) are hidden behind interfaces. External clients only see DTOs — never domain entities:

- Internal model: `BlanketModel` (entity with navigation properties, DB columns)
- External contract: `BlanketModelDto` (flat DTO with only display-relevant fields)

### 4.4 Service Reusability

The `CozyComfort.Common` shared library is referenced by all four projects (API, Web Client, Console Client, Common). DTOs like `BlanketModelDto`, `DistributorDto`, and `OrderFulfillmentResultDto` are defined once and reused everywhere.

### 4.5 Service Composability

This is the most important SOA principle demonstrated. Services compose each other to build complex business flows:

```csharp
// SellerService constructor — composes DistributorService and ManufacturerService
public SellerService(
    CozyComfortDbContext context,
    IDistributorService distributorService,
    IManufacturerService manufacturerService,
    IAuditService auditService,
    ILogger<SellerService> logger)
{
    _distributorService = distributorService;
    _manufacturerService = manufacturerService;
    // ...
}
```

```csharp
// DistributorService constructor — composes ManufacturerService
public DistributorService(
    CozyComfortDbContext context,
    IManufacturerService manufacturerService,
    IAuditService auditService,
    ILogger<DistributorService> logger)
{
    _manufacturerService = manufacturerService;
    // ...
}
```

**Composition chain:** `SellerService` → `DistributorService` → `ManufacturerService`

When a customer places an order, `SellerService` checks local stock. If insufficient, it calls `DistributorService`, which in turn may call `ManufacturerService`. This demonstrates the **service choreography** pattern.

### 4.6 Service Autonomy

Each service manages its own data operations independently. `ManufacturerService` owns all blanket and material logic; `DistributorService` owns distributor stock and order logic. They do not share internal state.

### 4.7 Service Statelessness

The REST API is fully stateless — no server-side session state between requests. Each HTTP request contains all the information needed to process it. The Web Client uses local session cookies for the role (Manufacturer/Distributor/Seller), but the API itself has no session awareness.

### 4.8 Service Discoverability

The API is self-documented via **Swagger/OpenAPI**. Visiting `/swagger` provides:

- All available endpoints grouped by controller
- Request/response schemas with data types
- Try-it-out functionality for testing
- XML documentation from code comments

---

## 5. Service Contracts & Interfaces

All service contracts are defined in `API/CozyComfort.API/Interfaces/`:

| Interface | Responsibility | Methods |
|-----------|---------------|---------|
| `IManufacturerService` | Blanket catalog, materials, capacity, stock | CRUD for blankets & materials, stock queries, order management |
| `IDistributorService` | Distributor management, stock, order fulfilment | CRUD for distributors, stock updates, order processing |
| `ISellerService` | Seller management, customer orders, supply chain orchestration | CRUD for sellers, order placement, availability checks |
| `IAuditService` | Cross-cutting audit logging | `LogAsync()`, `GetRecentLogsAsync()`, `GetLogsForEntityAsync()` |

Each interface uses `Task<T>` return types for asynchronous operations, following modern .NET best practices.

---

## 6. Service Composition & Dependency Injection

### 6.1 Composition Root

The `Program.cs` file in the API project acts as the **Composition Root** — the single location where all services are assembled:

```csharp
// Register services with Dependency Injection container.
// Each service maps to its interface for loose coupling.
builder.Services.AddScoped<IAuditService, AuditService>();
builder.Services.AddScoped<IManufacturerService, ManufacturerService>();
builder.Services.AddScoped<IDistributorService, DistributorService>();
builder.Services.AddScoped<ISellerService, SellerService>();
```

Services are registered as **scoped** — one instance per HTTP request — which ensures thread safety and proper EF Core `DbContext` lifetime management.

### 6.2 Service Composition Chain

The services form a composition chain that mirrors the supply chain:

```
SellerService
  ├── IDistributorService (injected)
  │     └── IManufacturerService (injected)
  ├── IManufacturerService (injected)
  └── IAuditService (injected)
```

This allows `SellerService` to orchestrate the entire order fulfilment flow without knowing implementation details of downstream services.

---

## 7. Data Transfer Objects & Validation

### 7.1 DTO Architecture

DTOs are defined in `CozyComfort.Common/DTOs/` and shared across all projects:

| File | DTOs | Purpose |
|------|------|---------|
| `BlanketDTOs.cs` | `BlanketModelDto`, `CreateBlanketModelDto`, `UpdateBlanketModelDto`, `MaterialDto`, `CreateMaterialDto`, `UpdateMaterialDto`, `ProductionCapacityDto`, `StockLevelDto`, `StockAvailabilityDto` | Blanket catalog & stock |
| `DistributorDTOs.cs` | `DistributorDto`, `CreateDistributorDto`, `UpdateDistributorDto`, `UpdateStockDto` | Distributor management |
| `SellerDTOs.cs` | `SellerDto`, `CreateSellerDto`, `UpdateSellerDto` | Seller management |
| `OrderDTOs.cs` | `CustomerOrderDto`, `CreateCustomerOrderDto`, `DistributorOrderDto`, `ManufacturerOrderDto`, `OrderItemDto`, `UpdateOrderStatusDto`, `OrderFulfillmentResultDto` | Order processing |
| `AuditLogDto.cs` | `AuditLogDto` | Audit trail |
| `ApiResponse.cs` | `ApiResponse<T>` | Standardised API response wrapper |

### 7.2 Data Validation Annotations

All Create/Update DTOs use `System.ComponentModel.DataAnnotations` for server-side validation:

```csharp
public class CreateBlanketModelDto
{
    [Required(ErrorMessage = "Model code is required.")]
    [StringLength(20, MinimumLength = 2, ErrorMessage = "Model code must be 2–20 characters.")]
    public string ModelCode { get; set; } = string.Empty;

    [Required(ErrorMessage = "Name is required.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Name must be 2–100 characters.")]
    public string Name { get; set; } = string.Empty;

    [Range(0.01, 100000, ErrorMessage = "Retail price must be positive.")]
    public decimal RetailPrice { get; set; }
    // ...
}
```

Validation attributes used include:

| Attribute | Purpose | Example |
|-----------|---------|---------|
| `[Required]` | Ensures the field is not null or empty | Customer name, model code |
| `[StringLength]` | Limits string length with min/max | Names (2–100), descriptions (max 500) |
| `[Range]` | Validates numeric range | Prices (0.01–100000), quantities (0–1000000) |
| `[EmailAddress]` | Validates email format | Distributor/seller contact email |
| `[Phone]` | Validates phone format | Contact phone numbers |
| `[MinLength]` | Ensures collection has items | Order items list (min 1) |

### 7.3 ModelState Validation in Controllers

Web controllers check `ModelState.IsValid` before processing POST requests:

```csharp
[HttpPost]
public async Task<IActionResult> Create(CreateBlanketModelDto model)
{
    if (!ModelState.IsValid)
        return View(model);

    await _apiService.CreateBlanketAsync(model);
    return RedirectToAction(nameof(Index));
}
```

---

## 8. Middleware Pipeline

Two custom middleware components handle cross-cutting concerns:

### 8.1 Exception Handling Middleware

`ExceptionHandlingMiddleware` catches all unhandled exceptions and returns standardised JSON error responses:

```csharp
public async Task InvokeAsync(HttpContext context)
{
    try
    {
        await _next(context);
    }
    catch (ArgumentException ex)
    {
        _logger.LogWarning(ex, "Validation error: {Message}", ex.Message);
        await HandleExceptionAsync(context, HttpStatusCode.BadRequest, ex.Message);
    }
    catch (KeyNotFoundException ex)
    {
        _logger.LogWarning(ex, "Resource not found: {Message}", ex.Message);
        await HandleExceptionAsync(context, HttpStatusCode.NotFound, ex.Message);
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, "Unhandled exception: {Message}", ex.Message);
        await HandleExceptionAsync(context, HttpStatusCode.InternalServerError,
            "An unexpected error occurred. Please try again later.");
    }
}
```

This ensures clients always receive a consistent `ApiResponse<T>` format, even during errors.

### 8.2 Request Logging Middleware

`RequestLoggingMiddleware` logs every incoming HTTP request with method, path, status code, and response time:

```csharp
_logger.LogInformation("-> {Method} {Path} started", requestMethod, requestPath);
// ... execute next middleware ...
_logger.LogInformation("<- {Method} {Path} completed with {StatusCode} in {ElapsedMs}ms",
    requestMethod, requestPath, statusCode, stopwatch.ElapsedMilliseconds);
```

This provides full observability of API traffic for monitoring and debugging.

---

## 9. Client Applications

### 9.1 Web Client (MVC)

The Web Client is an ASP.NET MVC application that consumes the REST API. It features:

- **Role-based dashboards** — users log in as Manufacturer, Distributor, or Seller and see different views.
- **Bootstrap 5.3.2 UI** with Bootstrap Icons for a professional, responsive interface.
- **Session-based role management** — the selected role is stored in the server-side session.
- **Centralised API consumption** via `ApiService` — a single class wrapping all 30+ API calls.

```csharp
// Web Client Program.cs — service consumer pattern
builder.Services.AddHttpClient("CozyComfortApi", client =>
{
    client.BaseAddress = new Uri("http://localhost:5000");
    client.DefaultRequestHeaders.Add("Accept", "application/json");
});
builder.Services.AddTransient<ApiService>();
```

### 9.2 Console Client

The Console Client provides an interactive menu-driven interface for testing all API endpoints. It uses the `ApiClient` class wrapping `HttpClient` to call the same REST API.

---

## 10. Database Configuration

The system supports two database providers:

### 10.1 EF Core In-Memory Database (Default)

Used for demos and development. The database is seeded with sample data on startup including 10 blanket models, 6 materials, 3 distributors, 5 sellers, stock entries, and production capacity.

### 10.2 SQLite (Persistent Storage)

For persistent storage, SQLite is configured via `appsettings.json`:

```json
{
  "ApiSettings": {
    "UseInMemoryDatabase": false
  },
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=CozyComfort.db"
  }
}
```

EF Core automatically creates and seeds the SQLite database file on first run.

---

## 11. API Documentation

The API is documented through three complementary methods:

### 11.1 Swagger/OpenAPI

Available at `http://localhost:5000/swagger`, providing interactive endpoint documentation.

### 11.2 XML Documentation Comments

Every public class and method has XML documentation comments that Swagger picks up:

```csharp
/// <summary>
/// Retrieves all active blanket models from the manufacturer catalog,
/// including associated materials and current stock quantities.
/// </summary>
/// <returns>A list of all active blanket model DTOs.</returns>
[HttpGet("blankets")]
[ProducesResponseType(typeof(ApiResponse<IEnumerable<BlanketModelDto>>), StatusCodes.Status200OK)]
public async Task<ActionResult<ApiResponse<IEnumerable<BlanketModelDto>>>> GetAllBlankets()
```

### 11.3 ProducesResponseType Attributes

All API controller actions declare expected HTTP response types:

```csharp
[ProducesResponseType(typeof(ApiResponse<BlanketModelDto>), StatusCodes.Status200OK)]
[ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
```

---

## 12. Design Diagrams

All design diagrams are located in `Documentation/Design-Diagrams/Architecture-Diagrams.md` and use **Mermaid** syntax for version-controlled, text-based diagrams.

| # | Diagram | Purpose |
|---|---------|---------|
| 1 | **System Architecture** | Shows the SOA layered architecture with client, API, service, and data layers |
| 2 | **Supply Chain Flow** | Illustrates the business process from customer order to manufacturer fulfilment |
| 3 | **Class Diagram** | UML class diagram showing all domain entities and their relationships |
| 4 | **Sequence Diagram** | Step-by-step order fulfilment interaction between services |
| 5 | **Component Diagram** | Service boundaries and their dependencies |
| 6 | **Deployment Diagram** | Runtime infrastructure and how components are deployed |
| 7 | **SOA Principles Table** | Maps each SOA principle to its concrete implementation |
| 8 | **Use Case Diagram** | Shows all actors (Customer, Seller, Distributor, Manufacturer) and their interactions |
| 9 | **ER Diagram** | Full database schema with all 14 entities and their relationships |

Refer to `Architecture-Diagrams.md` for the full rendered diagrams.

---

## 13. Technology Justification

| Technology | Justification |
|-----------|---------------|
| **.NET 8** | Latest LTS release with top performance; native support for DI, middleware, and async patterns |
| **ASP.NET Core Web API** | Industry-standard framework for building RESTful services; built-in Swagger support |
| **ASP.NET MVC** | Established pattern for server-rendered web apps; clean separation of concerns |
| **Entity Framework Core 8** | Mature ORM supporting both InMemory (demos) and SQLite (persistence); LINQ queries |
| **SQLite** | Zero-configuration file-based database; ideal for a self-contained assignment |
| **Bootstrap 5.3** | Responsive, mobile-first CSS framework; professional appearance with minimal effort |
| **REST over SOAP** | Lightweight, human-readable JSON; standard HTTP methods; wide interoperability |
| **Mermaid Diagrams** | Text-based diagrams that live alongside code; version-controlled; renderable in Markdown |

---

## 14. Testing & Validation

### 14.1 Build Verification

The solution compiles with **0 errors** and only 2 pre-existing NuGet advisory warnings (unrelated to application code):

```
Build succeeded.
    2 Warning(s)
    0 Error(s)
```

### 14.2 Functional Testing

_[Insert screenshots of the following]_:

1. **Login page** — role selection (Manufacturer / Distributor / Seller)
2. **Manufacturer dashboard** — blanket catalog listing with stock levels
3. **Create blanket form** — showing validation error messages
4. **Order placement** — customer order with supply chain fulfilment result
5. **Audit trail** — log entries showing tracked operations
6. **Swagger UI** — API documentation at `/swagger`

### 14.3 API Endpoint Testing

All endpoints tested via Swagger UI and the Console Client:

- **CRUD operations** for blankets, materials, distributors, and sellers
- **Order placement** with automatic stock checking and chain escalation
- **Stock availability checks** across all three supply chain tiers
- **Audit logging** of all create, update, and delete operations

---

## 15. Challenges & Future Improvements

### 15.1 Challenges Faced

| Challenge | Resolution |
|-----------|-----------|
| Managing stock consistency across three tiers | Implemented within a single database transaction; stock is checked and decremented atomically |
| Order cascading complexity | Used service composition (SellerService → DistributorService → ManufacturerService) to break the problem into manageable steps |
| Keeping DTOs consistent across projects | Extracted all DTOs into `CozyComfort.Common`, referenced by all projects |
| Switching from InMemory to persistent storage | Added SQLite support with a simple configuration flag; EF Core handles schema creation |

### 15.2 Future Improvements

| Improvement | Benefit |
|-------------|---------|
| **JWT Authentication** | Replace session-based roles with proper token-based auth |
| **Message Queues (RabbitMQ)** | Async order processing instead of synchronous chain calls |
| **Unit & Integration Tests** | xUnit test project with mocked services |
| **Docker Containerisation** | Containerise API and Web Client for consistent deployment |
| **Real-time Notifications** | SignalR for live order status updates |
| **Pagination** | Add paged responses for large data sets |

---

## 16. Conclusion

The Cozy Comfort system demonstrates a practical application of Service-Oriented Architecture principles in a real-world supply chain domain. The system achieves:

- **Clear service boundaries** through interface contracts and dependency injection.
- **Service composability** with the Seller → Distributor → Manufacturer chain.
- **Code quality** through XML documentation, data annotations, and structured error handling.
- **Multiple client support** with both a Web MVC client and a Console client consuming the same API.
- **Professional documentation** including 9 architectural diagrams and comprehensive code comments.

The architecture is extensible — new services, clients, or data providers can be added by implementing the existing interfaces without modifying core business logic, demonstrating the true value of service orientation.

---

_Cozy Comfort — SOC Assignment © 2026_
