using Microsoft.EntityFrameworkCore;

namespace CozyComfort.API.Models;

/// <summary>
/// Entity Framework Core database context for the Cozy Comfort application.
/// Configures entity relationships and seeds initial data for development.
/// </summary>
public class CozyComfortDbContext : DbContext
{
    public CozyComfortDbContext(DbContextOptions<CozyComfortDbContext> options)
        : base(options) { }

    // Manufacturer Domain
    public DbSet<Material> Materials => Set<Material>();
    public DbSet<BlanketModel> BlanketModels => Set<BlanketModel>();
    public DbSet<BlanketMaterial> BlanketMaterials => Set<BlanketMaterial>();
    public DbSet<ProductionCapacity> ProductionCapacities => Set<ProductionCapacity>();
    public DbSet<ManufacturerStock> ManufacturerStocks => Set<ManufacturerStock>();

    // Distributor Domain
    public DbSet<Distributor> Distributors => Set<Distributor>();
    public DbSet<DistributorStock> DistributorStocks => Set<DistributorStock>();

    // Seller Domain
    public DbSet<Seller> Sellers => Set<Seller>();
    public DbSet<SellerStock> SellerStocks => Set<SellerStock>();

    // Order Domain
    public DbSet<CustomerOrder> CustomerOrders => Set<CustomerOrder>();
    public DbSet<CustomerOrderItem> CustomerOrderItems => Set<CustomerOrderItem>();
    public DbSet<DistributorOrder> DistributorOrders => Set<DistributorOrder>();
    public DbSet<DistributorOrderItem> DistributorOrderItems => Set<DistributorOrderItem>();
    public DbSet<ManufacturerOrder> ManufacturerOrders => Set<ManufacturerOrder>();
    public DbSet<ManufacturerOrderItem> ManufacturerOrderItems => Set<ManufacturerOrderItem>();

    // Cross-cutting
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<Material>(entity =>
        {
            entity.HasKey(e => e.MaterialId);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.UnitCost).HasColumnType("decimal(10,2)");
            entity.Property(e => e.Unit).HasMaxLength(20);
        });
        modelBuilder.Entity<BlanketModel>(entity =>
        {
            entity.HasKey(e => e.ModelId);
            entity.HasIndex(e => e.ModelCode).IsUnique();
            entity.Property(e => e.ModelCode).IsRequired().HasMaxLength(50);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(150);
            entity.Property(e => e.Description).HasMaxLength(1000);
            entity.Property(e => e.Size).IsRequired().HasMaxLength(50);
            entity.Property(e => e.Weight).HasColumnType("decimal(5,2)");
            entity.Property(e => e.Color).IsRequired().HasMaxLength(50);
            entity.Property(e => e.ManufacturingCost).HasColumnType("decimal(10,2)");
            entity.Property(e => e.WholesalePrice).HasColumnType("decimal(10,2)");
            entity.Property(e => e.RetailPrice).HasColumnType("decimal(10,2)");
            entity.Property(e => e.ImageUrl).HasMaxLength(500);
        });
        modelBuilder.Entity<BlanketMaterial>(entity =>
        {
            entity.HasKey(e => e.BlanketMaterialId);
            entity.Property(e => e.QuantityRequired).HasColumnType("decimal(8,2)");
            entity.HasOne(e => e.BlanketModel)
                  .WithMany(b => b.BlanketMaterials)
                  .HasForeignKey(e => e.ModelId);
            entity.HasOne(e => e.Material)
                  .WithMany(m => m.BlanketMaterials)
                  .HasForeignKey(e => e.MaterialId);
        });
        modelBuilder.Entity<ProductionCapacity>(entity =>
        {
            entity.HasKey(e => e.CapacityId);
            entity.HasOne(e => e.BlanketModel)
                  .WithMany(b => b.ProductionCapacities)
                  .HasForeignKey(e => e.ModelId);
        });
        modelBuilder.Entity<ManufacturerStock>(entity =>
        {
            entity.HasKey(e => e.StockId);
            entity.HasIndex(e => e.ModelId).IsUnique();
            entity.HasOne(e => e.BlanketModel)
                  .WithOne(b => b.ManufacturerStock)
                  .HasForeignKey<ManufacturerStock>(e => e.ModelId);
        });
        modelBuilder.Entity<Distributor>(entity =>
        {
            entity.HasKey(e => e.DistributorId);
            entity.HasIndex(e => e.Email).IsUnique();
            entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
            entity.Property(e => e.ContactPerson).IsRequired().HasMaxLength(150);
            entity.Property(e => e.Email).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Phone).IsRequired().HasMaxLength(30);
            entity.Property(e => e.Address).IsRequired().HasMaxLength(500);
            entity.Property(e => e.Region).IsRequired().HasMaxLength(100);
        });
        modelBuilder.Entity<DistributorStock>(entity =>
        {
            entity.HasKey(e => e.StockId);
            entity.HasIndex(e => new { e.DistributorId, e.ModelId }).IsUnique();
            entity.HasOne(e => e.Distributor)
                  .WithMany(d => d.DistributorStocks)
                  .HasForeignKey(e => e.DistributorId);
            entity.HasOne(e => e.BlanketModel)
                  .WithMany()
                  .HasForeignKey(e => e.ModelId);
        });
        modelBuilder.Entity<Seller>(entity =>
        {
            entity.HasKey(e => e.SellerId);
            entity.HasIndex(e => e.Email).IsUnique();
            entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
            entity.Property(e => e.ContactPerson).IsRequired().HasMaxLength(150);
            entity.Property(e => e.Email).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Phone).IsRequired().HasMaxLength(30);
            entity.Property(e => e.Address).IsRequired().HasMaxLength(500);
            entity.Property(e => e.StoreType).IsRequired().HasMaxLength(20);
            entity.HasOne(e => e.Distributor)
                  .WithMany(d => d.Sellers)
                  .HasForeignKey(e => e.DistributorId);
        });
        modelBuilder.Entity<SellerStock>(entity =>
        {
            entity.HasKey(e => e.StockId);
            entity.HasIndex(e => new { e.SellerId, e.ModelId }).IsUnique();
            entity.HasOne(e => e.Seller)
                  .WithMany(s => s.SellerStocks)
                  .HasForeignKey(e => e.SellerId);
            entity.HasOne(e => e.BlanketModel)
                  .WithMany()
                  .HasForeignKey(e => e.ModelId);
        });
        modelBuilder.Entity<CustomerOrder>(entity =>
        {
            entity.HasKey(e => e.OrderId);
            entity.HasIndex(e => e.OrderNumber).IsUnique();
            entity.Property(e => e.OrderNumber).IsRequired().HasMaxLength(50);
            entity.Property(e => e.CustomerName).IsRequired().HasMaxLength(200);
            entity.Property(e => e.CustomerEmail).HasMaxLength(200);
            entity.Property(e => e.CustomerPhone).HasMaxLength(30);
            entity.Property(e => e.ShippingAddress).IsRequired().HasMaxLength(500);
            entity.Property(e => e.Status).IsRequired().HasMaxLength(30);
            entity.Property(e => e.TotalAmount).HasColumnType("decimal(12,2)");
            entity.Property(e => e.Notes).HasMaxLength(1000);
            entity.HasOne(e => e.Seller)
                  .WithMany(s => s.CustomerOrders)
                  .HasForeignKey(e => e.SellerId);
        });
        modelBuilder.Entity<CustomerOrderItem>(entity =>
        {
            entity.HasKey(e => e.OrderItemId);
            entity.Property(e => e.UnitPrice).HasColumnType("decimal(10,2)");
            entity.Property(e => e.SubTotal).HasColumnType("decimal(12,2)");
            entity.HasOne(e => e.CustomerOrder)
                  .WithMany(o => o.OrderItems)
                  .HasForeignKey(e => e.OrderId);
            entity.HasOne(e => e.BlanketModel)
                  .WithMany()
                  .HasForeignKey(e => e.ModelId);
        });
        modelBuilder.Entity<DistributorOrder>(entity =>
        {
            entity.HasKey(e => e.OrderId);
            entity.HasIndex(e => e.OrderNumber).IsUnique();
            entity.Property(e => e.OrderNumber).IsRequired().HasMaxLength(50);
            entity.Property(e => e.Status).IsRequired().HasMaxLength(30);
            entity.Property(e => e.TotalAmount).HasColumnType("decimal(12,2)");
            entity.Property(e => e.Notes).HasMaxLength(1000);
            entity.HasOne(e => e.Seller)
                  .WithMany()
                  .HasForeignKey(e => e.SellerId);
            entity.HasOne(e => e.Distributor)
                  .WithMany()
                  .HasForeignKey(e => e.DistributorId);
            entity.HasOne(e => e.CustomerOrder)
                  .WithMany()
                  .HasForeignKey(e => e.CustomerOrderId)
                  .IsRequired(false);
        });
        modelBuilder.Entity<DistributorOrderItem>(entity =>
        {
            entity.HasKey(e => e.OrderItemId);
            entity.Property(e => e.UnitPrice).HasColumnType("decimal(10,2)");
            entity.Property(e => e.SubTotal).HasColumnType("decimal(12,2)");
            entity.HasOne(e => e.DistributorOrder)
                  .WithMany(o => o.OrderItems)
                  .HasForeignKey(e => e.OrderId);
            entity.HasOne(e => e.BlanketModel)
                  .WithMany()
                  .HasForeignKey(e => e.ModelId);
        });
        modelBuilder.Entity<ManufacturerOrder>(entity =>
        {
            entity.HasKey(e => e.OrderId);
            entity.HasIndex(e => e.OrderNumber).IsUnique();
            entity.Property(e => e.OrderNumber).IsRequired().HasMaxLength(50);
            entity.Property(e => e.Status).IsRequired().HasMaxLength(30);
            entity.Property(e => e.TotalAmount).HasColumnType("decimal(12,2)");
            entity.Property(e => e.Notes).HasMaxLength(1000);
            entity.HasOne(e => e.Distributor)
                  .WithMany()
                  .HasForeignKey(e => e.DistributorId);
            entity.HasOne(e => e.DistributorOrder)
                  .WithMany()
                  .HasForeignKey(e => e.DistributorOrderId)
                  .IsRequired(false);
        });
        modelBuilder.Entity<ManufacturerOrderItem>(entity =>
        {
            entity.HasKey(e => e.OrderItemId);
            entity.Property(e => e.UnitPrice).HasColumnType("decimal(10,2)");
            entity.Property(e => e.SubTotal).HasColumnType("decimal(12,2)");
            entity.HasOne(e => e.ManufacturerOrder)
                  .WithMany(o => o.OrderItems)
                  .HasForeignKey(e => e.OrderId);
            entity.HasOne(e => e.BlanketModel)
                  .WithMany()
                  .HasForeignKey(e => e.ModelId);
        });
        modelBuilder.Entity<AuditLog>(entity =>
        {
            entity.HasKey(e => e.LogId);
            entity.Property(e => e.EntityType).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Action).IsRequired().HasMaxLength(50);
            entity.Property(e => e.PerformedBy).HasMaxLength(200);
        });
        SeedData(modelBuilder);
    }

    /// <summary>
    /// Seeds the database with initial data for development and demonstration.
    /// </summary>
    private static void SeedData(ModelBuilder modelBuilder)
    {
        // Materials
        modelBuilder.Entity<Material>().HasData(
            new Material { MaterialId = 1, Name = "Premium Cotton", Description = "High-quality Egyptian cotton fabric", UnitCost = 12.50m, QuantityInStock = 5000, Unit = "meters" },
            new Material { MaterialId = 2, Name = "Merino Wool", Description = "Fine Australian merino wool", UnitCost = 25.00m, QuantityInStock = 3000, Unit = "meters" },
            new Material { MaterialId = 3, Name = "Fleece Polyester", Description = "Soft fleece polyester material", UnitCost = 8.75m, QuantityInStock = 8000, Unit = "meters" },
            new Material { MaterialId = 4, Name = "Bamboo Fiber", Description = "Eco-friendly bamboo fiber blend", UnitCost = 15.00m, QuantityInStock = 4000, Unit = "meters" },
            new Material { MaterialId = 5, Name = "Silk Blend", Description = "Luxurious silk-cotton blend", UnitCost = 35.00m, QuantityInStock = 2000, Unit = "meters" },
            new Material { MaterialId = 6, Name = "Microfiber", Description = "Ultra-soft microfiber material", UnitCost = 10.00m, QuantityInStock = 6000, Unit = "meters" }
        );

        // Blanket Models
        modelBuilder.Entity<BlanketModel>().HasData(
            new BlanketModel { ModelId = 1, ModelCode = "CC-COT-S01", Name = "Cotton Classic Single", Description = "Classic single-size cotton blanket for everyday comfort", Size = "Single", Weight = 1.20m, Color = "Ivory", ManufacturingCost = 18.00m, WholesalePrice = 35.00m, RetailPrice = 55.00m, ProductionLeadDays = 5, ImageUrl = "/images/cotton-classic-single.jpg" },
            new BlanketModel { ModelId = 2, ModelCode = "CC-COT-D01", Name = "Cotton Classic Double", Description = "Classic double-size cotton blanket", Size = "Double", Weight = 1.80m, Color = "Ivory", ManufacturingCost = 25.00m, WholesalePrice = 48.00m, RetailPrice = 75.00m, ProductionLeadDays = 5, ImageUrl = "/images/cotton-classic-double.jpg" },
            new BlanketModel { ModelId = 3, ModelCode = "CC-WOL-Q01", Name = "Merino Warmth Queen", Description = "Premium merino wool queen blanket", Size = "Queen", Weight = 2.50m, Color = "Charcoal", ManufacturingCost = 55.00m, WholesalePrice = 95.00m, RetailPrice = 149.00m, ProductionLeadDays = 7, ImageUrl = "/images/merino-warmth-queen.jpg" },
            new BlanketModel { ModelId = 4, ModelCode = "CC-WOL-K01", Name = "Merino Warmth King", Description = "Premium merino wool king-size blanket", Size = "King", Weight = 3.00m, Color = "Charcoal", ManufacturingCost = 70.00m, WholesalePrice = 120.00m, RetailPrice = 189.00m, ProductionLeadDays = 7, ImageUrl = "/images/merino-warmth-king.jpg" },
            new BlanketModel { ModelId = 5, ModelCode = "CC-FLE-S01", Name = "Fleece Cozy Single", Description = "Soft fleece single blanket", Size = "Single", Weight = 0.90m, Color = "Sky Blue", ManufacturingCost = 12.00m, WholesalePrice = 25.00m, RetailPrice = 39.00m, ProductionLeadDays = 3, ImageUrl = "/images/fleece-cozy-single.jpg" },
            new BlanketModel { ModelId = 6, ModelCode = "CC-FLE-D01", Name = "Fleece Cozy Double", Description = "Soft fleece double blanket", Size = "Double", Weight = 1.40m, Color = "Sky Blue", ManufacturingCost = 16.00m, WholesalePrice = 32.00m, RetailPrice = 49.00m, ProductionLeadDays = 3, ImageUrl = "/images/fleece-cozy-double.jpg" },
            new BlanketModel { ModelId = 7, ModelCode = "CC-BAM-Q01", Name = "Bamboo Breeze Queen", Description = "Eco-friendly bamboo queen blanket", Size = "Queen", Weight = 1.80m, Color = "Natural Green", ManufacturingCost = 35.00m, WholesalePrice = 65.00m, RetailPrice = 99.00m, ProductionLeadDays = 6, ImageUrl = "/images/bamboo-breeze-queen.jpg" },
            new BlanketModel { ModelId = 8, ModelCode = "CC-SLK-K01", Name = "Silk Luxury King", Description = "Luxurious silk-blend king blanket", Size = "King", Weight = 2.20m, Color = "Rose Gold", ManufacturingCost = 90.00m, WholesalePrice = 160.00m, RetailPrice = 249.00m, ProductionLeadDays = 10, ImageUrl = "/images/silk-luxury-king.jpg" },
            new BlanketModel { ModelId = 9, ModelCode = "CC-MIC-S01", Name = "Microfiber Soft Single", Description = "Ultra-soft microfiber single blanket", Size = "Single", Weight = 0.80m, Color = "Lavender", ManufacturingCost = 10.00m, WholesalePrice = 22.00m, RetailPrice = 35.00m, ProductionLeadDays = 3, ImageUrl = "/images/microfiber-soft-single.jpg" },
            new BlanketModel { ModelId = 10, ModelCode = "CC-MIC-Q01", Name = "Microfiber Soft Queen", Description = "Ultra-soft microfiber queen blanket", Size = "Queen", Weight = 1.60m, Color = "Lavender", ManufacturingCost = 18.00m, WholesalePrice = 38.00m, RetailPrice = 59.00m, ProductionLeadDays = 4, ImageUrl = "/images/microfiber-soft-queen.jpg" }
        );

        // Blanket Materials
        modelBuilder.Entity<BlanketMaterial>().HasData(
            new BlanketMaterial { BlanketMaterialId = 1, ModelId = 1, MaterialId = 1, QuantityRequired = 3.5m },
            new BlanketMaterial { BlanketMaterialId = 2, ModelId = 2, MaterialId = 1, QuantityRequired = 5.0m },
            new BlanketMaterial { BlanketMaterialId = 3, ModelId = 3, MaterialId = 2, QuantityRequired = 6.0m },
            new BlanketMaterial { BlanketMaterialId = 4, ModelId = 4, MaterialId = 2, QuantityRequired = 7.5m },
            new BlanketMaterial { BlanketMaterialId = 5, ModelId = 5, MaterialId = 3, QuantityRequired = 3.0m },
            new BlanketMaterial { BlanketMaterialId = 6, ModelId = 6, MaterialId = 3, QuantityRequired = 4.5m },
            new BlanketMaterial { BlanketMaterialId = 7, ModelId = 7, MaterialId = 4, QuantityRequired = 5.5m },
            new BlanketMaterial { BlanketMaterialId = 8, ModelId = 8, MaterialId = 5, QuantityRequired = 7.0m },
            new BlanketMaterial { BlanketMaterialId = 9, ModelId = 9, MaterialId = 6, QuantityRequired = 2.5m },
            new BlanketMaterial { BlanketMaterialId = 10, ModelId = 10, MaterialId = 6, QuantityRequired = 5.0m }
        );

        // Production Capacity
        modelBuilder.Entity<ProductionCapacity>().HasData(
            new ProductionCapacity { CapacityId = 1, ModelId = 1, DailyCapacity = 100, CurrentUtilization = 30, EffectiveFrom = new DateTime(2025, 1, 1) },
            new ProductionCapacity { CapacityId = 2, ModelId = 2, DailyCapacity = 80, CurrentUtilization = 25, EffectiveFrom = new DateTime(2025, 1, 1) },
            new ProductionCapacity { CapacityId = 3, ModelId = 3, DailyCapacity = 60, CurrentUtilization = 20, EffectiveFrom = new DateTime(2025, 1, 1) },
            new ProductionCapacity { CapacityId = 4, ModelId = 4, DailyCapacity = 50, CurrentUtilization = 15, EffectiveFrom = new DateTime(2025, 1, 1) },
            new ProductionCapacity { CapacityId = 5, ModelId = 5, DailyCapacity = 120, CurrentUtilization = 40, EffectiveFrom = new DateTime(2025, 1, 1) },
            new ProductionCapacity { CapacityId = 6, ModelId = 6, DailyCapacity = 100, CurrentUtilization = 35, EffectiveFrom = new DateTime(2025, 1, 1) },
            new ProductionCapacity { CapacityId = 7, ModelId = 7, DailyCapacity = 70, CurrentUtilization = 22, EffectiveFrom = new DateTime(2025, 1, 1) },
            new ProductionCapacity { CapacityId = 8, ModelId = 8, DailyCapacity = 30, CurrentUtilization = 10, EffectiveFrom = new DateTime(2025, 1, 1) },
            new ProductionCapacity { CapacityId = 9, ModelId = 9, DailyCapacity = 150, CurrentUtilization = 50, EffectiveFrom = new DateTime(2025, 1, 1) },
            new ProductionCapacity { CapacityId = 10, ModelId = 10, DailyCapacity = 90, CurrentUtilization = 30, EffectiveFrom = new DateTime(2025, 1, 1) }
        );

        // Manufacturer Stock
        modelBuilder.Entity<ManufacturerStock>().HasData(
            new ManufacturerStock { StockId = 1, ModelId = 1, Quantity = 250 },
            new ManufacturerStock { StockId = 2, ModelId = 2, Quantity = 180 },
            new ManufacturerStock { StockId = 3, ModelId = 3, Quantity = 120 },
            new ManufacturerStock { StockId = 4, ModelId = 4, Quantity = 90 },
            new ManufacturerStock { StockId = 5, ModelId = 5, Quantity = 300 },
            new ManufacturerStock { StockId = 6, ModelId = 6, Quantity = 220 },
            new ManufacturerStock { StockId = 7, ModelId = 7, Quantity = 150 },
            new ManufacturerStock { StockId = 8, ModelId = 8, Quantity = 60 },
            new ManufacturerStock { StockId = 9, ModelId = 9, Quantity = 350 },
            new ManufacturerStock { StockId = 10, ModelId = 10, Quantity = 200 }
        );

        // Distributors
        modelBuilder.Entity<Distributor>().HasData(
            new Distributor { DistributorId = 1, Name = "Southern Comfort Distribution", ContactPerson = "James Wilson", Email = "james@southerncomfort.lk", Phone = "+94-11-2345678", Address = "45 Galle Road, Colombo 03", Region = "Western" },
            new Distributor { DistributorId = 2, Name = "Northern Star Supplies", ContactPerson = "Priya Kumar", Email = "priya@northernstar.lk", Phone = "+94-21-2234567", Address = "12 Hospital Road, Jaffna", Region = "Northern" },
            new Distributor { DistributorId = 3, Name = "Eastern Breeze Logistics", ContactPerson = "Amal Fernando", Email = "amal@easternbreeze.lk", Phone = "+94-65-2223456", Address = "78 Trinco Road, Batticaloa", Region = "Eastern" }
        );

        // Distributor Stock
        modelBuilder.Entity<DistributorStock>().HasData(
            new DistributorStock { StockId = 1, DistributorId = 1, ModelId = 1, Quantity = 50, ReorderLevel = 15 },
            new DistributorStock { StockId = 2, DistributorId = 1, ModelId = 2, Quantity = 40, ReorderLevel = 10 },
            new DistributorStock { StockId = 3, DistributorId = 1, ModelId = 3, Quantity = 30, ReorderLevel = 8 },
            new DistributorStock { StockId = 4, DistributorId = 1, ModelId = 5, Quantity = 60, ReorderLevel = 20 },
            new DistributorStock { StockId = 5, DistributorId = 1, ModelId = 9, Quantity = 70, ReorderLevel = 25 },
            new DistributorStock { StockId = 6, DistributorId = 2, ModelId = 1, Quantity = 35, ReorderLevel = 10 },
            new DistributorStock { StockId = 7, DistributorId = 2, ModelId = 4, Quantity = 20, ReorderLevel = 5 },
            new DistributorStock { StockId = 8, DistributorId = 2, ModelId = 6, Quantity = 45, ReorderLevel = 15 },
            new DistributorStock { StockId = 9, DistributorId = 2, ModelId = 7, Quantity = 25, ReorderLevel = 8 },
            new DistributorStock { StockId = 10, DistributorId = 2, ModelId = 10, Quantity = 40, ReorderLevel = 12 },
            new DistributorStock { StockId = 11, DistributorId = 3, ModelId = 2, Quantity = 30, ReorderLevel = 10 },
            new DistributorStock { StockId = 12, DistributorId = 3, ModelId = 3, Quantity = 25, ReorderLevel = 8 },
            new DistributorStock { StockId = 13, DistributorId = 3, ModelId = 5, Quantity = 50, ReorderLevel = 15 },
            new DistributorStock { StockId = 14, DistributorId = 3, ModelId = 8, Quantity = 15, ReorderLevel = 5 },
            new DistributorStock { StockId = 15, DistributorId = 3, ModelId = 9, Quantity = 55, ReorderLevel = 18 }
        );

        // Sellers
        modelBuilder.Entity<Seller>().HasData(
            new Seller { SellerId = 1, DistributorId = 1, Name = "Comfort Zone Online", ContactPerson = "Sarah Lee", Email = "sarah@comfortzone.lk", Phone = "+94-77-1234567", Address = "23 Union Place, Colombo 02", StoreType = "Online" },
            new Seller { SellerId = 2, DistributorId = 1, Name = "Bedding Paradise", ContactPerson = "Nimal Perera", Email = "nimal@beddingparadise.lk", Phone = "+94-77-2345678", Address = "56 Duplication Road, Colombo 04", StoreType = "Physical" },
            new Seller { SellerId = 3, DistributorId = 2, Name = "Sleep Haven", ContactPerson = "Kamala Devi", Email = "kamala@sleephaven.lk", Phone = "+94-77-3456789", Address = "34 Main Street, Jaffna", StoreType = "Physical" },
            new Seller { SellerId = 4, DistributorId = 2, Name = "DreamWeave Online", ContactPerson = "Raj Patel", Email = "raj@dreamweave.lk", Phone = "+94-77-4567890", Address = "89 KKS Road, Jaffna", StoreType = "Online" },
            new Seller { SellerId = 5, DistributorId = 3, Name = "Snuggle Store", ContactPerson = "Fathima Riyas", Email = "fathima@snugglestore.lk", Phone = "+94-77-5678901", Address = "12 Bar Road, Batticaloa", StoreType = "Physical" }
        );

        // Seller Stock
        modelBuilder.Entity<SellerStock>().HasData(
            new SellerStock { StockId = 1, SellerId = 1, ModelId = 1, Quantity = 15 },
            new SellerStock { StockId = 2, SellerId = 1, ModelId = 2, Quantity = 10 },
            new SellerStock { StockId = 3, SellerId = 1, ModelId = 5, Quantity = 20 },
            new SellerStock { StockId = 4, SellerId = 1, ModelId = 9, Quantity = 25 },
            new SellerStock { StockId = 5, SellerId = 2, ModelId = 1, Quantity = 12 },
            new SellerStock { StockId = 6, SellerId = 2, ModelId = 3, Quantity = 8 },
            new SellerStock { StockId = 7, SellerId = 2, ModelId = 5, Quantity = 15 },
            new SellerStock { StockId = 8, SellerId = 3, ModelId = 4, Quantity = 10 },
            new SellerStock { StockId = 9, SellerId = 3, ModelId = 6, Quantity = 12 },
            new SellerStock { StockId = 10, SellerId = 3, ModelId = 7, Quantity = 8 },
            new SellerStock { StockId = 11, SellerId = 4, ModelId = 1, Quantity = 18 },
            new SellerStock { StockId = 12, SellerId = 4, ModelId = 10, Quantity = 15 },
            new SellerStock { StockId = 13, SellerId = 5, ModelId = 2, Quantity = 10 },
            new SellerStock { StockId = 14, SellerId = 5, ModelId = 5, Quantity = 12 },
            new SellerStock { StockId = 15, SellerId = 5, ModelId = 8, Quantity = 5 }
        );

        // Customer Orders - Realistic pre-existing order history
        modelBuilder.Entity<CustomerOrder>().HasData(
            new CustomerOrder
            {
                OrderId = 1, OrderNumber = "CO-2025-0001", SellerId = 1,
                CustomerName = "Dinesh Samaraweera", CustomerEmail = "dinesh.sam@gmail.com",
                CustomerPhone = "+94-71-2345670", ShippingAddress = "14 Temple Road, Nugegoda",
                OrderDate = new DateTime(2025, 5, 10, 9, 30, 0), Status = "Confirmed",
                TotalAmount = 219.00m, CreatedAt = new DateTime(2025, 5, 10, 9, 30, 0),
                UpdatedAt = new DateTime(2025, 5, 10, 9, 35, 0)
            },
            new CustomerOrder
            {
                OrderId = 2, OrderNumber = "CO-2025-0002", SellerId = 2,
                CustomerName = "Lakshmi Perera", CustomerEmail = "lakshmi.p@yahoo.com",
                CustomerPhone = "+94-77-9876543", ShippingAddress = "88 Havelock Road, Colombo 05",
                OrderDate = new DateTime(2025, 5, 15, 14, 15, 0), Status = "Confirmed",
                TotalAmount = 149.00m, CreatedAt = new DateTime(2025, 5, 15, 14, 15, 0),
                UpdatedAt = new DateTime(2025, 5, 15, 14, 20, 0)
            },
            new CustomerOrder
            {
                OrderId = 3, OrderNumber = "CO-2025-0003", SellerId = 3,
                CustomerName = "Anura Bandara", CustomerEmail = "anura.b@hotmail.com",
                CustomerPhone = "+94-76-5551212", ShippingAddress = "27 Main Street, Jaffna",
                OrderDate = new DateTime(2025, 6, 1, 10, 0, 0), Status = "Confirmed",
                TotalAmount = 287.00m, CreatedAt = new DateTime(2025, 6, 1, 10, 0, 0),
                UpdatedAt = new DateTime(2025, 6, 1, 10, 10, 0)
            },
            new CustomerOrder
            {
                OrderId = 4, OrderNumber = "CO-2025-0004", SellerId = 5,
                CustomerName = "Fathima Rizwan", CustomerEmail = "fathima.r@outlook.com",
                CustomerPhone = "+94-75-4443210", ShippingAddress = "5 Bar Road, Batticaloa",
                OrderDate = new DateTime(2025, 6, 10, 16, 45, 0), Status = "Pending",
                TotalAmount = 150.00m, CreatedAt = new DateTime(2025, 6, 10, 16, 45, 0),
                UpdatedAt = new DateTime(2025, 6, 10, 16, 45, 0)
            }
        );

        // Customer Order Items
        modelBuilder.Entity<CustomerOrderItem>().HasData(
            new CustomerOrderItem { OrderItemId = 1, OrderId = 1, ModelId = 1, Quantity = 2, UnitPrice = 55.00m, SubTotal = 110.00m },
            new CustomerOrderItem { OrderItemId = 2, OrderId = 1, ModelId = 5, Quantity = 1, UnitPrice = 39.00m, SubTotal = 39.00m },
            new CustomerOrderItem { OrderItemId = 3, OrderId = 1, ModelId = 9, Quantity = 2, UnitPrice = 35.00m, SubTotal = 70.00m },
            new CustomerOrderItem { OrderItemId = 4, OrderId = 2, ModelId = 3, Quantity = 1, UnitPrice = 149.00m, SubTotal = 149.00m },
            new CustomerOrderItem { OrderItemId = 5, OrderId = 3, ModelId = 4, Quantity = 1, UnitPrice = 189.00m, SubTotal = 189.00m },
            new CustomerOrderItem { OrderItemId = 6, OrderId = 3, ModelId = 7, Quantity = 1, UnitPrice = 99.00m, SubTotal = 99.00m },
            new CustomerOrderItem { OrderItemId = 7, OrderId = 4, ModelId = 2, Quantity = 2, UnitPrice = 75.00m, SubTotal = 150.00m }
        );

        // Distributor Orders - Supply chain restocking
        modelBuilder.Entity<DistributorOrder>().HasData(
            new DistributorOrder
            {
                OrderId = 1, OrderNumber = "DO-2025-0001", SellerId = 1,
                DistributorId = 1, CustomerOrderId = 1,
                OrderDate = new DateTime(2025, 5, 10, 9, 35, 0), Status = "Fulfilled",
                TotalAmount = 57.00m, Notes = "Restocking for customer order CO-2025-0001",
                CreatedAt = new DateTime(2025, 5, 10, 9, 35, 0),
                UpdatedAt = new DateTime(2025, 5, 11, 8, 0, 0)
            },
            new DistributorOrder
            {
                OrderId = 2, OrderNumber = "DO-2025-0002", SellerId = 3,
                DistributorId = 2, CustomerOrderId = 3,
                OrderDate = new DateTime(2025, 6, 1, 10, 5, 0), Status = "Fulfilled",
                TotalAmount = 185.00m, Notes = "Restocking for customer order CO-2025-0003",
                CreatedAt = new DateTime(2025, 6, 1, 10, 5, 0),
                UpdatedAt = new DateTime(2025, 6, 2, 9, 0, 0)
            }
        );

        // Distributor Order Items
        modelBuilder.Entity<DistributorOrderItem>().HasData(
            new DistributorOrderItem { OrderItemId = 1, OrderId = 1, ModelId = 1, Quantity = 2, UnitPrice = 35.00m, SubTotal = 70.00m },
            new DistributorOrderItem { OrderItemId = 2, OrderId = 2, ModelId = 4, Quantity = 1, UnitPrice = 120.00m, SubTotal = 120.00m },
            new DistributorOrderItem { OrderItemId = 3, OrderId = 2, ModelId = 7, Quantity = 1, UnitPrice = 65.00m, SubTotal = 65.00m }
        );

        // Manufacturer Orders - Factory production requests
        modelBuilder.Entity<ManufacturerOrder>().HasData(
            new ManufacturerOrder
            {
                OrderId = 1, OrderNumber = "MO-2025-0001", DistributorId = 2,
                DistributorOrderId = 2,
                OrderDate = new DateTime(2025, 6, 1, 10, 10, 0),
                ExpectedDelivery = new DateTime(2025, 6, 8, 12, 0, 0),
                Status = "Completed",
                TotalAmount = 125.00m, Notes = "Production run for distributor order DO-2025-0002",
                CreatedAt = new DateTime(2025, 6, 1, 10, 10, 0),
                UpdatedAt = new DateTime(2025, 6, 7, 16, 0, 0)
            }
        );

        // Manufacturer Order Items
        modelBuilder.Entity<ManufacturerOrderItem>().HasData(
            new ManufacturerOrderItem { OrderItemId = 1, OrderId = 1, ModelId = 4, Quantity = 1, UnitPrice = 70.00m, SubTotal = 70.00m },
            new ManufacturerOrderItem { OrderItemId = 2, OrderId = 1, ModelId = 7, Quantity = 1, UnitPrice = 35.00m, SubTotal = 35.00m }
        );
    }
}
