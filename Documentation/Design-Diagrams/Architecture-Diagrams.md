# Cozy Comfort - System Architecture & Design Diagrams

## Service-Oriented Architecture (SOA) Design Documentation

This document contains all architectural design diagrams for the Cozy Comfort
Blanket Manufacturing Supply Chain Management System.

---

## 1. System Architecture Diagram

Shows the overall SOA layered architecture with service boundaries.

```mermaid
graph TB
    subgraph "Client Layer"
        WC[Web Client<br/>ASP.NET MVC]
        CC[Console Client<br/>.NET Console App]
    end

    subgraph "API Gateway Layer"
        API[REST API<br/>ASP.NET Core Web API]
        MW1[Exception Handling<br/>Middleware]
        MW2[Request Logging<br/>Middleware]
        SW[Swagger / OpenAPI<br/>Documentation]
    end

    subgraph "Service Layer – SOA Services"
        MS[Manufacturer Service<br/>IManufacturerService]
        DS[Distributor Service<br/>IDistributorService]
        SS[Seller Service<br/>ISellerService]
        AS[Audit Service<br/>IAuditService]
    end

    subgraph "Data Access Layer"
        DB[(CozyComfortDbContext<br/>Entity Framework Core)]
    end

    subgraph "Shared Library"
        DTO[DTOs & Contracts<br/>CozyComfort.Common]
        UTIL[Utilities<br/>Constants & Generators]
    end

    WC -->|HTTP/JSON| API
    CC -->|HTTP/JSON| API
    API --> MW1
    API --> MW2
    API --> SW
    API -->|DI| MS
    API -->|DI| DS
    API -->|DI| SS
    MS --> DB
    DS --> DB
    SS --> DB
    AS --> DB
    DS -->|Service Composition| MS
    SS -->|Service Composition| DS
    MS --> DTO
    DS --> DTO
    SS --> DTO
    MS --> UTIL
```

---

## 2. Supply Chain Flow Diagram

Illustrates the order fulfillment flow through the supply chain.

```mermaid
flowchart LR
    C[Customer] -->|1. Place Order| S[Seller]
    S -->|2. Check Stock| S_STOCK{Seller<br/>Stock?}
    S_STOCK -->|Sufficient| FULFILL[Fulfill from<br/>Seller Stock]
    S_STOCK -->|Insufficient| D[Distributor]
    D -->|3. Check Stock| D_STOCK{Distributor<br/>Stock?}
    D_STOCK -->|Sufficient| D_FULFILL[Fulfill from<br/>Distributor Stock]
    D_STOCK -->|Insufficient| M[Manufacturer]
    M -->|4. Check Stock| M_STOCK{Manufacturer<br/>Stock?}
    M_STOCK -->|Sufficient| M_FULFILL[Fulfill from<br/>Manufacturer Stock]
    M_STOCK -->|Insufficient| PROD[Schedule<br/>Production]
    FULFILL --> CONFIRM[Order Confirmed]
    D_FULFILL --> CONFIRM
    M_FULFILL --> CONFIRM
    PROD --> PENDING[Order Pending<br/>Production]

    style C fill:#ffd700,color:#000
    style S fill:#17a2b8,color:#fff
    style D fill:#28a745,color:#fff
    style M fill:#4a6cf7,color:#fff
    style CONFIRM fill:#28a745,color:#fff
    style PENDING fill:#ffc107,color:#000
```

---

## 3. Class Diagram – Domain Models

Shows the relationships between all domain entities.

```mermaid
classDiagram
    class BlanketModel {
        +int ModelId
        +string ModelCode
        +string Name
        +string Description
        +string Size
        +string Color
        +decimal Weight
        +decimal ManufacturingCost
        +decimal WholesalePrice
        +decimal RetailPrice
        +bool IsActive
    }

    class Material {
        +int MaterialId
        +string Name
        +decimal UnitCost
        +int QuantityInStock
        +string Unit
        +int ReorderLevel
    }

    class BlanketMaterial {
        +int BlanketMaterialId
        +int ModelId
        +int MaterialId
        +decimal QuantityRequired
    }

    class ManufacturerStock {
        +int StockId
        +int ModelId
        +int Quantity
        +DateTime LastUpdated
    }

    class Distributor {
        +int DistributorId
        +string Name
        +string Region
        +string ContactPerson
        +string Email
        +string Phone
        +string Address
        +bool IsActive
    }

    class DistributorStock {
        +int StockId
        +int DistributorId
        +int ModelId
        +int Quantity
    }

    class Seller {
        +int SellerId
        +string Name
        +int DistributorId
        +string StoreType
        +string ContactPerson
        +string Email
        +string Phone
        +string Address
        +bool IsActive
    }

    class SellerStock {
        +int StockId
        +int SellerId
        +int ModelId
        +int Quantity
    }

    class CustomerOrder {
        +int OrderId
        +string OrderNumber
        +int SellerId
        +string CustomerName
        +string CustomerEmail
        +string CustomerPhone
        +string ShippingAddress
        +decimal TotalAmount
        +string Status
        +DateTime OrderDate
    }

    class CustomerOrderItem {
        +int ItemId
        +int OrderId
        +int ModelId
        +int Quantity
        +decimal UnitPrice
        +decimal SubTotal
    }

    class AuditLog {
        +int LogId
        +string Action
        +string EntityType
        +int EntityId
        +string Details
        +DateTime Timestamp
    }

    BlanketModel "1" --> "*" BlanketMaterial
    Material "1" --> "*" BlanketMaterial
    BlanketModel "1" --> "1" ManufacturerStock
    BlanketModel "1" --> "*" DistributorStock
    BlanketModel "1" --> "*" SellerStock
    Distributor "1" --> "*" DistributorStock
    Distributor "1" --> "*" Seller
    Seller "1" --> "*" SellerStock
    Seller "1" --> "*" CustomerOrder
    CustomerOrder "1" --> "*" CustomerOrderItem
    BlanketModel "1" --> "*" CustomerOrderItem
```

---

## 4. Sequence Diagram – Order Fulfillment

Shows the complete message flow when a customer places an order.

```mermaid
sequenceDiagram
    participant C as Customer/Client
    participant SC as SellerController
    participant SS as SellerService
    participant DS as DistributorService
    participant MS as ManufacturerService
    participant DB as Database
    participant AS as AuditService

    C->>SC: POST /api/seller/orders
    SC->>SS: PlaceOrderAsync(orderDto)
    SS->>DB: Get Seller & Stock
    
    alt Seller has sufficient stock
        SS->>DB: Deduct Seller Stock
        SS->>DB: Create CustomerOrder
        SS->>AS: Log("OrderCreated")
        SS-->>SC: OrderFulfillmentResult (Fulfilled)
    else Seller stock insufficient
        SS->>DS: CreateDistributorOrderAsync()
        DS->>DB: Get Distributor Stock
        
        alt Distributor has sufficient stock
            DS->>DB: Deduct Distributor Stock
            DS->>DB: Create DistributorOrder
            DS->>AS: Log("DistributorOrderCreated")
            DS-->>SS: DistributorOrder
        else Distributor stock insufficient
            DS->>MS: CreateManufacturerOrderAsync()
            MS->>DB: Get Manufacturer Stock
            MS->>DB: Deduct/Schedule Production
            MS->>DB: Create ManufacturerOrder
            MS->>AS: Log("ManufacturerOrderCreated")
            MS-->>DS: ManufacturerOrder
            DS-->>SS: DistributorOrder + ManufacturerOrder
        end
        
        SS->>DB: Create CustomerOrder
        SS->>AS: Log("OrderCreated")
        SS-->>SC: OrderFulfillmentResult (with chain)
    end
    
    SC-->>C: ApiResponse<OrderFulfillmentResult>
```

---

## 5. Component Diagram – Service Boundaries

Shows the service boundaries and their contracts.

```mermaid
graph TB
    subgraph "ManufacturerController"
        MC_B[GET /blankets]
        MC_M[GET /materials]
        MC_C[GET /capacity]
        MC_S[GET /stock]
        MC_O[GET /orders]
    end

    subgraph "DistributorController"
        DC_D[GET /distributor]
        DC_S[GET /:id/stock]
        DC_A[GET /:id/availability]
        DC_O[GET /orders]
    end

    subgraph "SellerController"
        SC_S[GET /seller]
        SC_ST[GET /:id/stock]
        SC_A[GET /:id/availability]
        SC_O[POST /orders]
        SC_GO[GET /orders]
    end

    subgraph "Service Contracts"
        IMS[IManufacturerService<br/>─────────────<br/>GetAllBlanketsAsync<br/>GetMaterialsAsync<br/>GetCapacityAsync<br/>GetStockAsync<br/>CreateOrderAsync]
        IDS[IDistributorService<br/>─────────────<br/>GetAllAsync<br/>GetStockAsync<br/>CheckAvailabilityAsync<br/>CreateOrderAsync]
        ISS[ISellerService<br/>─────────────<br/>GetAllAsync<br/>GetStockAsync<br/>CheckAvailabilityAsync<br/>PlaceOrderAsync]
    end

    MC_B --> IMS
    MC_M --> IMS
    MC_C --> IMS
    MC_S --> IMS
    MC_O --> IMS

    DC_D --> IDS
    DC_S --> IDS
    DC_A --> IDS
    DC_O --> IDS

    SC_S --> ISS
    SC_ST --> ISS
    SC_A --> ISS
    SC_O --> ISS
    SC_GO --> ISS

    ISS -.->|Composition| IDS
    IDS -.->|Composition| IMS
```

---

## 6. Deployment Diagram

Shows how the system components are deployed.

```mermaid
graph TB
    subgraph "Development Machine"
        subgraph "API Server :5000"
            ASPNET[ASP.NET Core 8<br/>Kestrel Server]
            EF[Entity Framework Core]
            INMEM[(In-Memory Database)]
        end
        
        subgraph "Web Client :5100"
            MVC[ASP.NET MVC<br/>Razor Views]
            BS[Bootstrap 5.3 UI]
        end
        
        subgraph "Console Client"
            CON[.NET Console App]
        end
    end

    subgraph "Production (Optional)"
        SQL[(SQL Server Database)]
    end

    MVC -->|HTTP REST| ASPNET
    CON -->|HTTP REST| ASPNET
    ASPNET --> EF
    EF --> INMEM
    EF -.->|Configurable| SQL

    style INMEM fill:#28a745,color:#fff
    style SQL fill:#4a6cf7,color:#fff
```

---

## 7. SOA Principles Applied

| Principle | Implementation |
|-----------|---------------|
| **Service Contract** | Defined via C# interfaces (IManufacturerService, IDistributorService, ISellerService) |
| **Loose Coupling** | Dependency Injection via .NET DI container; services reference interfaces only |
| **Service Abstraction** | Implementation details hidden behind interfaces; clients unaware of data access |
| **Service Reusability** | Common DTOs shared across all layers; services reusable by any client |
| **Service Composability** | SellerService composes DistributorService, which composes ManufacturerService |
| **Service Autonomy** | Each service manages its own data operations independently |
| **Service Statelessness** | REST API is stateless; no session state between requests |
| **Service Discoverability** | Swagger/OpenAPI provides self-documenting API discovery |

---

## 8. Use Case Diagram

Shows the primary actors and their interactions with the system.

```mermaid
graph LR
    subgraph Actors
        C((Customer))
        S((Seller))
        D((Distributor))
        M((Manufacturer))
    end

    subgraph "Cozy Comfort System"
        UC1[Browse Blanket Catalog]
        UC2[Place Customer Order]
        UC3[Check Stock Availability]
        UC4[Manage Seller Stock]
        UC5[Manage Distributor Stock]
        UC6[Place Distributor Order]
        UC7[Manage Blanket Models]
        UC8[Manage Raw Materials]
        UC9[Manage Manufacturer Stock]
        UC10[Process Manufacturer Order]
        UC11[Manage Distributors]
        UC12[Manage Sellers]
        UC13[View Audit Trail]
        UC14[Fulfill Order via Supply Chain]
    end

    C --> UC1
    C --> UC2

    S --> UC1
    S --> UC2
    S --> UC3
    S --> UC4
    S --> UC6
    S --> UC13

    D --> UC5
    D --> UC6
    D --> UC11
    D --> UC12
    D --> UC13

    M --> UC7
    M --> UC8
    M --> UC9
    M --> UC10
    M --> UC11
    M --> UC12
    M --> UC13

    UC2 --> UC14
    UC14 --> UC3
    UC14 --> UC6
    UC14 --> UC10
```

**Actor Descriptions:**

| Actor | Description |
|-------|-------------|
| **Customer** | End consumer who browses the catalog and places orders via a seller |
| **Seller** | Retail outlet (physical or online) that serves customers and orders from distributors |
| **Distributor** | Regional intermediary that stocks blankets and sources from the manufacturer |
| **Manufacturer** | Cozy Comfort factory that produces blankets, manages materials and fills orders |

---

## 9. Entity Relationship (ER) Diagram

Shows the database schema with all entities, attributes, and relationships.

```mermaid
erDiagram
    BlanketModel {
        int ModelId PK
        string ModelCode UK
        string Name
        string Description
        string Size
        decimal Weight
        string Color
        decimal ManufacturingCost
        decimal WholesalePrice
        decimal RetailPrice
        int ProductionLeadDays
        bool IsActive
        string ImageUrl
    }

    Material {
        int MaterialId PK
        string Name
        string Description
        decimal UnitCost
        int QuantityInStock
        string Unit
        int ReorderLevel
    }

    BlanketMaterial {
        int BlanketModelId FK
        int MaterialId FK
        decimal QuantityRequired
    }

    ManufacturerStock {
        int StockId PK
        int ModelId FK
        int Quantity
        int ReorderLevel
        datetime LastUpdated
    }

    Distributor {
        int DistributorId PK
        string Name
        string ContactPerson
        string Email
        string Phone
        string Address
        string Region
        bool IsActive
    }

    DistributorStock {
        int StockId PK
        int DistributorId FK
        int ModelId FK
        int Quantity
        int ReorderLevel
        datetime LastUpdated
    }

    Seller {
        int SellerId PK
        int DistributorId FK
        string Name
        string ContactPerson
        string Email
        string Phone
        string Address
        string StoreType
        bool IsActive
    }

    SellerStock {
        int StockId PK
        int SellerId FK
        int ModelId FK
        int Quantity
        int ReorderLevel
        datetime LastUpdated
    }

    CustomerOrder {
        int OrderId PK
        string OrderNumber UK
        int SellerId FK
        string CustomerName
        string CustomerEmail
        string CustomerPhone
        string ShippingAddress
        datetime OrderDate
        string Status
        decimal TotalAmount
        string Notes
    }

    DistributorOrder {
        int OrderId PK
        string OrderNumber UK
        int SellerId FK
        int DistributorId FK
        int CustomerOrderId FK
        datetime OrderDate
        string Status
        decimal TotalAmount
        string Notes
    }

    ManufacturerOrder {
        int OrderId PK
        string OrderNumber UK
        int DistributorId FK
        int DistributorOrderId FK
        datetime OrderDate
        datetime ExpectedDelivery
        string Status
        decimal TotalAmount
        string Notes
    }

    OrderItem {
        int OrderItemId PK
        int OrderId FK
        string OrderType
        int ModelId FK
        int Quantity
        decimal UnitPrice
        decimal SubTotal
    }

    ProductionCapacity {
        int CapacityId PK
        int ModelId FK
        int DailyCapacity
        int CurrentUtilization
        datetime EffectiveFrom
        datetime EffectiveTo
    }

    AuditLog {
        int LogId PK
        string EntityType
        int EntityId
        string Action
        string Details
        string PerformedBy
        datetime PerformedAt
    }

    BlanketModel ||--o{ BlanketMaterial : "requires"
    Material ||--o{ BlanketMaterial : "used in"
    BlanketModel ||--o| ManufacturerStock : "stocked as"
    BlanketModel ||--o{ DistributorStock : "distributed"
    BlanketModel ||--o{ SellerStock : "sold as"
    BlanketModel ||--o{ ProductionCapacity : "capacity"
    BlanketModel ||--o{ OrderItem : "ordered"

    Distributor ||--o{ DistributorStock : "holds"
    Distributor ||--o{ Seller : "supplies"
    Distributor ||--o{ DistributorOrder : "receives"
    Distributor ||--o{ ManufacturerOrder : "places"

    Seller ||--o{ SellerStock : "holds"
    Seller ||--o{ CustomerOrder : "receives"
    Seller ||--o{ DistributorOrder : "places"

    CustomerOrder ||--o{ OrderItem : "contains"
    CustomerOrder ||--o| DistributorOrder : "escalates to"
    DistributorOrder ||--o{ OrderItem : "contains"
    DistributorOrder ||--o| ManufacturerOrder : "escalates to"
    ManufacturerOrder ||--o{ OrderItem : "contains"
```

**Key Relationships:**
- A **BlanketModel** can use many **Materials** (many-to-many via `BlanketMaterial`)
- Stock is tracked at each tier: **ManufacturerStock**, **DistributorStock**, **SellerStock**
- Orders cascade: **CustomerOrder** → **DistributorOrder** → **ManufacturerOrder**
- Each order contains one or more **OrderItem** line items
- **AuditLog** tracks all entity changes across the system
