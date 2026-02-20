# Cozy Comfort - Blanket Manufacturing Supply Chain System

> **SOC Assignment** — Service-Oriented Architecture with .NET 8 & C#

---

## Overview

Cozy Comfort is a comprehensive supply chain management system for a blanket manufacturing company, built using **Service-Oriented Architecture (SOA)** principles. The system manages the entire chain from raw materials and manufacturing through distribution to retail sales.

### Supply Chain Flow
```
Customer → Seller → Distributor → Manufacturer
```

When a customer places an order, the system automatically checks stock at each level and escalates through the supply chain as needed.

---

## Architecture

| Layer | Project | Technology |
|-------|---------|------------|
| **API / Services** | `CozyComfort.API` | ASP.NET Core 8 Web API |
| **Shared Library** | `CozyComfort.Common` | .NET 8 Class Library |
| **Web Client** | `CozyComfort.Client.Web` | ASP.NET MVC + Bootstrap 5 |
| **Console Client** | `CozyComfort.Client.Console` | .NET 8 Console App |
| **Database** | `Scripts/` | EF Core InMemory / SQLite |

### SOA Services
- **ManufacturerService** — Blanket catalog, materials, production capacity, stock management
- **DistributorService** — Regional distribution, stock, order fulfillment (composes ManufacturerService)
- **SellerService** — Retail operations, customer orders, full supply chain orchestration (composes DistributorService)
- **AuditService** — Cross-cutting audit logging

### Key Design Patterns
- **Service Interface Contracts** — `IManufacturerService`, `IDistributorService`, `ISellerService`, `IAuditService`
- **Dependency Injection** — Loose coupling via .NET DI container
- **Service Composition** — Seller → Distributor → Manufacturer chain
- **Repository Pattern** — EF Core `DbContext` as data access abstraction
- **DTO Pattern** — Shared contracts in `CozyComfort.Common`
- **Middleware Pipeline** — Exception handling + request logging

---

## Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) or later
- (Optional) SQLite browser for inspecting `CozyComfort.db`

---

## Getting Started

### 1. Restore & Build

```bash
cd soc
dotnet restore CozyComfort.sln
dotnet build CozyComfort.sln
```

### 2. Run the API

```bash
cd API/CozyComfort.API
dotnet run
```

The API will start at **http://localhost:5000** with Swagger UI at **http://localhost:5000/swagger**.

When using the in-memory database (default) the database is automatically seeded with sample data. When using SQLite the database file `CozyComfort.db` is created and seeded on first run.

### 3. Run the Console Client

```bash
# In a new terminal
cd Client/CozyComfort.Client.Console
dotnet run
```

### 4. Run the Web Client

```bash
# In a new terminal
cd Client/CozyComfort.Client.Web
dotnet run --urls "http://localhost:5100"
```

Open **http://localhost:5100** in your browser.

---

## Project Structure

```
soc/
├── CozyComfort.sln                          # Solution file
├── API/
│   ├── CozyComfort.API/                     # REST API project
│   │   ├── Controllers/                     # API endpoints
│   │   │   ├── ManufacturerController.cs
│   │   │   ├── DistributorController.cs
│   │   │   ├── SellerController.cs
│   │   │   └── AuditController.cs
│   │   ├── Interfaces/                      # Service contracts
│   │   │   ├── IManufacturerService.cs
│   │   │   ├── IDistributorService.cs
│   │   │   ├── ISellerService.cs
│   │   │   └── IAuditService.cs
│   │   ├── Services/                        # Service implementations
│   │   │   ├── ManufacturerService.cs
│   │   │   ├── DistributorService.cs
│   │   │   ├── SellerService.cs
│   │   │   └── AuditService.cs
│   │   ├── Models/                          # Domain entities + DbContext
│   │   ├── Middlewares/                     # Exception & logging middleware
│   │   └── Program.cs                       # Composition root
│   └── CozyComfort.Common/                  # Shared library
│       ├── DTOs/                            # Data Transfer Objects
│       └── Utilities/                       # Constants & helpers
├── Client/
│   ├── CozyComfort.Client.Console/          # Console client
│   │   ├── ApiClient.cs                     # HTTP client wrapper
│   │   └── Program.cs                       # Interactive menu
│   └── CozyComfort.Client.Web/              # Web client (MVC)
│       ├── Controllers/                     # MVC controllers
│       ├── Services/                        # API service consumer
│       ├── Views/                           # Razor views
│       └── wwwroot/                         # Static assets
├── Database/
│   └── Scripts/
│       └── 001_CreateDatabase.sql           # SQL Server schema
└── Documentation/
    └── Design-Diagrams/
        └── Architecture-Diagrams.md         # Mermaid design diagrams
```

---

## API Endpoints

### Manufacturer Service (`/api/manufacturer`)
| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/blankets` | List all blanket models |
| GET | `/blankets/{id}` | Get blanket by ID |
| POST | `/blankets` | Create new blanket model |
| PUT | `/blankets/{id}` | Update blanket model |
| GET | `/materials` | List raw materials |
| POST | `/materials` | Create new material |
| PUT | `/materials/{id}` | Update material |
| DELETE | `/materials/{id}` | Delete material |
| GET | `/capacity` | View production capacity |
| GET | `/stock` | Get manufacturer stock levels |
| GET | `/orders` | List manufacturer orders |

### Distributor Service (`/api/distributor`)
| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/` | List all distributors |
| GET | `/{id}` | Get distributor by ID |
| POST | `/` | Create new distributor |
| PUT | `/{id}` | Update distributor |
| GET | `/{id}/stock` | Get distributor stock |
| GET | `/{id}/availability` | Check availability |
| GET | `/orders` | List distributor orders |

### Seller Service (`/api/seller`)
| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/` | List all sellers |
| GET | `/{id}` | Get seller by ID |
| POST | `/` | Create new seller |
| PUT | `/{id}` | Update seller |
| GET | `/{id}/stock` | Get seller stock |
| GET | `/{id}/availability` | Check availability across chain |
| POST | `/orders` | **Place customer order** (triggers supply chain) |
| GET | `/orders` | List customer orders |

---

## Database Configuration

By default, the system uses an **EF Core In-Memory database** with seeded data for easy demo:

```json
{
  "ApiSettings": {
    "UseInMemoryDatabase": true
  }
}
```

To use **SQLite** for persistent storage, set `UseInMemoryDatabase` to `false` in `appsettings.json`. The database file `CozyComfort.db` will be created automatically in the API project directory, and EF Core will apply any pending migrations on startup.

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

---

## Seed Data

The system comes pre-loaded with:
- **10 blanket models** (various sizes, colors, materials)
- **6 raw materials** (cotton, polyester, silk, wool, bamboo, microfiber)
- **3 distributors** (Western, Central, Eastern regions)
- **5 sellers** (mix of online and physical stores)
- **Stock entries** at all supply chain levels
- **Production capacity** for each model

---

## SOA Principles Demonstrated

| Principle | Implementation |
|-----------|---------------|
| Service Contract | C# interfaces define service boundaries |
| Loose Coupling | Dependency injection; clients only reference interfaces |
| Service Abstraction | Internal logic hidden; only DTOs exposed |
| Service Reusability | Common library shared across all projects |
| Service Composability | Seller → Distributor → Manufacturer composition |
| Service Autonomy | Each service manages its own operations |
| Service Statelessness | REST API with no session state |
| Service Discoverability | Swagger/OpenAPI self-documentation |

---

## Technology Stack

- **.NET 8.0** — Runtime and SDK
- **ASP.NET Core** — Web API and MVC framework
- **Entity Framework Core 8** — ORM (InMemory + SQLite)
- **Swagger/Swashbuckle** — API documentation
- **Bootstrap 5.3** — Web client UI framework
- **Bootstrap Icons** — Icon library

---

*Cozy Comfort — SOC Assignment © 2026*
