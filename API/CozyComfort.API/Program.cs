using CozyComfort.API.Interfaces;
using CozyComfort.API.Middlewares;
using CozyComfort.API.Models;
using CozyComfort.API.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);
// Database can be configured via appsettings.json.
// UseInMemoryDatabase = true  -> Uses EF Core InMemory provider (no persistence)
// UseInMemoryDatabase = false -> Uses SQLite file-based database (persistent)

var useInMemory = builder.Configuration.GetValue<bool>("ApiSettings:UseInMemoryDatabase");

if (useInMemory)
{
    builder.Services.AddDbContext<CozyComfortDbContext>(options =>
        options.UseInMemoryDatabase("CozyComfortDB"));
}
else
{
    builder.Services.AddDbContext<CozyComfortDbContext>(options =>
        options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));
}

// Register services with Dependency Injection container.
// Each service maps to its interface for loose coupling.

builder.Services.AddScoped<IAuditService, AuditService>();
builder.Services.AddScoped<IManufacturerService, ManufacturerService>();
builder.Services.AddScoped<IDistributorService, DistributorService>();
builder.Services.AddScoped<ISellerService, SellerService>();

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase;
        options.JsonSerializerOptions.DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull;
    });

// Swagger API documentation

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Cozy Comfort Supply Chain API",
        Version = "v1",
        Description = @"
## SOC-Based Supply Chain Management API

This API implements a Service-Oriented Architecture (SOA) for managing the 
Cozy Comfort blanket manufacturing and distribution supply chain.

### Services:
- **Manufacturer Service** - Blanket catalog, materials, production capacity, stock management
- **Distributor Service** - Distributor management, inventory, order processing
- **Seller Service** - Seller management, customer orders, supply chain fulfillment
- **Audit Service** - Cross-cutting audit logging

### Supply Chain Flow:
Customer -> Seller -> Distributor -> Manufacturer

### Key Features:
- Automated supply chain fulfillment with stock cascade
- Real-time availability checking across all supply chain levels
- Comprehensive audit logging
- RESTful API design with standardized responses
",
        Contact = new OpenApiContact
        {
            Name = "Cozy Comfort Development Team"
        }
    });
});

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();
// Ensure database is created and seeded with initial data.
// For SQLite, this also creates the database file on first run.

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<CozyComfortDbContext>();
    context.Database.EnsureCreated();
}

// Global exception handling (first in pipeline)
app.UseMiddleware<ExceptionHandlingMiddleware>();

// Request logging
app.UseMiddleware<RequestLoggingMiddleware>();

// Swagger UI (development)
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "Cozy Comfort API v1");
        options.RoutePrefix = "swagger";
        options.DocumentTitle = "Cozy Comfort - API Documentation";
    });
}

app.UseCors("AllowAll");
app.UseAuthorization();
app.MapControllers();

app.Logger.LogInformation("Cozy Comfort Supply Chain API");
app.Logger.LogInformation("Environment: {Env}", app.Environment.EnvironmentName);
app.Logger.LogInformation("Database: {DbType}", useInMemory ? "In-Memory" : "SQLite");
app.Logger.LogInformation("Swagger UI: /swagger");

app.Run();
