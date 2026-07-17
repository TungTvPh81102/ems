using Ems.Application.Common.Interfaces;
using Ems.Domain.Entities.Core;
using Ems.Domain.Entities.Metadata;
using Ems.Domain.Entities.Security;
using Ems.Domain.Entities.Warehouse;
using Ems.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Ems.Persistence.Seed;

/// <summary>
/// Applies migrations and seeds a coherent demo dataset (one tenant) so the application is
/// runnable end-to-end on first launch. Idempotent: skips seeding when data already exists.
/// </summary>
public static class DbSeeder
{
    public static async Task MigrateAndSeedAsync(IServiceProvider services, CancellationToken ct = default)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<EmsDbContext>();
        var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher>();
        var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("DbSeeder");

        await db.Database.MigrateAsync(ct);

        if (await db.Companies.IgnoreQueryFilters().AnyAsync(ct))
        {
            logger.LogInformation("Database already seeded; skipping.");
            return;
        }

        logger.LogInformation("Seeding demo data...");

        var company = new Company
        {
            Code = "ACME",
            Name = "ACME Manufacturing",
            LegalName = "ACME Manufacturing JSC",
            DefaultCurrencyCode = "VND",
            DefaultLanguageCode = "vi",
            TimeZoneId = "SE Asia Standard Time"
        };
        db.Companies.Add(company);
        await db.SaveChangesAsync(ct);
        var cid = company.Id;

        db.Currencies.AddRange(
            new Currency { Code = "VND", Name = "Vietnamese Dong", Symbol = "₫", DecimalPlaces = 0 },
            new Currency { Code = "USD", Name = "US Dollar", Symbol = "$", DecimalPlaces = 2 },
            new Currency { Code = "CNY", Name = "Chinese Yuan", Symbol = "¥", DecimalPlaces = 2 });

        db.Languages.AddRange(
            new Language { Code = "vi", Name = "Vietnamese", NativeName = "Tiếng Việt", IsDefault = true },
            new Language { Code = "en", Name = "English", NativeName = "English" },
            new Language { Code = "zh", Name = "Chinese", NativeName = "中文" });

        var uomEach = new UnitOfMeasure { CompanyId = cid, Code = "EA", Name = "Each" };
        var uomBox = new UnitOfMeasure { CompanyId = cid, Code = "BOX", Name = "Box" };
        var uomM = new UnitOfMeasure { CompanyId = cid, Code = "M", Name = "Meter" };
        db.UnitsOfMeasure.AddRange(uomEach, uomBox, uomM);

        var factory = new Factory { CompanyId = cid, Code = "HN01", Name = "Hanoi Plant" };
        db.Factories.Add(factory);

        var itDept = new Department { CompanyId = cid, Code = "IT", Name = "Information Technology" };
        db.Departments.Add(itDept);
        await db.SaveChangesAsync(ct);

        // Employees + auth accounts
        var admin = new Employee
        {
            CompanyId = cid, EmployeeCode = "E0001", Username = "admin",
            DisplayName = "System Administrator", Email = "admin@acme.local",
            Title = "IT Manager", DepartmentId = itDept.Id, FactoryId = factory.Id,
            Status = EmployeeStatus.Active
        };
        var staff = new Employee
        {
            CompanyId = cid, EmployeeCode = "E0002", Username = "warehouse",
            DisplayName = "Warehouse Staff", Email = "warehouse@acme.local",
            Title = "Storekeeper", DepartmentId = itDept.Id, FactoryId = factory.Id,
            Status = EmployeeStatus.Active
        };
        db.Employees.AddRange(admin, staff);
        await db.SaveChangesAsync(ct);

        db.UserAccounts.AddRange(
            new UserAccount { CompanyId = cid, EmployeeId = admin.Id, Provider = "Local", ExternalId = "admin", PasswordHash = hasher.Hash("Admin@123") },
            new UserAccount { CompanyId = cid, EmployeeId = staff.Id, Provider = "Local", ExternalId = "warehouse", PasswordHash = hasher.Hash("Admin@123") });

        // RBAC
        var permissions = BuildPermissions();
        db.Permissions.AddRange(permissions);
        await db.SaveChangesAsync(ct);

        var adminRole = new Role { CompanyId = cid, Code = "ADMIN", Name = "Administrator", IsSystem = true };
        var whRole = new Role { CompanyId = cid, Code = "WAREHOUSE", Name = "Warehouse Operator", IsSystem = true };
        db.Roles.AddRange(adminRole, whRole);
        await db.SaveChangesAsync(ct);

        foreach (var p in permissions)
            db.RolePermissions.Add(new RolePermission { CompanyId = cid, RoleId = adminRole.Id, PermissionId = p.Id });
        foreach (var p in permissions.Where(p => !p.Code.EndsWith(".Delete")))
            db.RolePermissions.Add(new RolePermission { CompanyId = cid, RoleId = whRole.Id, PermissionId = p.Id });

        db.EmployeeRoles.AddRange(
            new EmployeeRole { CompanyId = cid, EmployeeId = admin.Id, RoleId = adminRole.Id },
            new EmployeeRole { CompanyId = cid, EmployeeId = staff.Id, RoleId = whRole.Id });

        // Module registry + menu
        db.Modules.AddRange(
            new ModuleRegistry { Code = "WAREHOUSE", Name = "IT Warehouse", Description = "Phase 1 module", DisplayOrder = 1 },
            new ModuleRegistry { Code = "EMS", Name = "IT Equipment Management", Description = "Future module", IsEnabled = false, DisplayOrder = 2 });

        // Warehouse structure
        var wh = new Warehouse { CompanyId = cid, Code = "WH-IT", Name = "IT Main Store", Type = WarehouseType.ItStore, FactoryId = factory.Id, ManagerEmployeeId = admin.Id };
        var wh2 = new Warehouse { CompanyId = cid, Code = "WH-SPARE", Name = "Spare Parts Store", Type = WarehouseType.Spare, FactoryId = factory.Id };
        db.Warehouses.AddRange(wh, wh2);
        await db.SaveChangesAsync(ct);

        var zone = new WarehouseZone { CompanyId = cid, WarehouseId = wh.Id, Code = "A", Name = "Zone A" };
        db.WarehouseZones.Add(zone);
        await db.SaveChangesAsync(ct);

        var shelf = new Shelf { CompanyId = cid, WarehouseZoneId = zone.Id, Code = "A-01", Name = "Shelf A-01" };
        db.Shelves.Add(shelf);
        await db.SaveChangesAsync(ct);

        var bin1 = new BinLocation { CompanyId = cid, ShelfId = shelf.Id, Code = "A-01-01", Name = "Bin A-01-01", Barcode = "BIN-A0101" };
        var bin2 = new BinLocation { CompanyId = cid, ShelfId = shelf.Id, Code = "A-01-02", Name = "Bin A-01-02", Barcode = "BIN-A0102" };
        db.BinLocations.AddRange(bin1, bin2);
        await db.SaveChangesAsync(ct);

        // Categories (2-level hierarchy) + items
        var catNet = new StockItemCategory { CompanyId = cid, Code = "NET", Name = "Networking" };
        var catPer = new StockItemCategory { CompanyId = cid, Code = "PER", Name = "Peripherals" };
        var catCmp = new StockItemCategory { CompanyId = cid, Code = "CMP", Name = "Computers" };
        db.StockItemCategories.AddRange(catNet, catPer, catCmp);
        await db.SaveChangesAsync(ct);

        var catSwitch = new StockItemCategory { CompanyId = cid, Code = "NET-SW", Name = "Switches & Routers", ParentCategoryId = catNet.Id };
        var catCable = new StockItemCategory { CompanyId = cid, Code = "NET-CAB", Name = "Cabling", ParentCategoryId = catNet.Id };
        var catInput = new StockItemCategory { CompanyId = cid, Code = "PER-INP", Name = "Input Devices", ParentCategoryId = catPer.Id };
        var catLaptop = new StockItemCategory { CompanyId = cid, Code = "CMP-LT", Name = "Laptops", ParentCategoryId = catCmp.Id };
        db.StockItemCategories.AddRange(catSwitch, catCable, catInput, catLaptop);
        await db.SaveChangesAsync(ct);

        var items = new[]
        {
            new StockItem { CompanyId = cid, Sku = "SW-24P", Name = "24-Port Gigabit Switch", CategoryId = catSwitch.Id, UnitOfMeasureId = uomEach.Id, ItemType = StockItemType.Equipment, TrackingMode = TrackingMode.Serial, ReorderLevel = 5, ReorderQuantity = 10, StandardCost = 3500000, CurrencyCode = "VND", IsAssetConvertible = true, Barcode = "8930001" },
            new StockItem { CompanyId = cid, Sku = "UTP-CAT6", Name = "CAT6 UTP Cable", CategoryId = catCable.Id, UnitOfMeasureId = uomM.Id, ItemType = StockItemType.Consumable, ReorderLevel = 500, ReorderQuantity = 1000, StandardCost = 12000, CurrencyCode = "VND", Barcode = "8930002" },
            new StockItem { CompanyId = cid, Sku = "KB-USB", Name = "USB Keyboard", CategoryId = catInput.Id, UnitOfMeasureId = uomEach.Id, ItemType = StockItemType.Consumable, ReorderLevel = 20, ReorderQuantity = 50, StandardCost = 180000, CurrencyCode = "VND", Barcode = "8930003" },
            new StockItem { CompanyId = cid, Sku = "MS-USB", Name = "USB Mouse", CategoryId = catInput.Id, UnitOfMeasureId = uomEach.Id, ItemType = StockItemType.Consumable, ReorderLevel = 20, ReorderQuantity = 50, StandardCost = 120000, CurrencyCode = "VND", Barcode = "8930004" },
            new StockItem { CompanyId = cid, Sku = "LT-14", Name = "14\" Business Laptop", CategoryId = catLaptop.Id, UnitOfMeasureId = uomEach.Id, ItemType = StockItemType.Equipment, TrackingMode = TrackingMode.Serial, ReorderLevel = 3, ReorderQuantity = 5, StandardCost = 18500000, CurrencyCode = "VND", IsAssetConvertible = true, Barcode = "8930005" }
        };
        db.StockItems.AddRange(items);
        await db.SaveChangesAsync(ct);

        // Opening stock via posted goods receipt so the ledger is consistent.
        var receipt = new GoodsReceipt
        {
            CompanyId = cid, DocumentNumber = "GR-000001", WarehouseId = wh.Id,
            Status = DocumentStatus.Posted, PostedDate = DateTime.UtcNow, ReceivedByEmployeeId = admin.Id,
            SupplierReference = "PO-OPENING", Notes = "Opening balance"
        };
        db.GoodsReceipts.Add(receipt);
        await db.SaveChangesAsync(ct);

        var openingQty = new Dictionary<long, decimal>
        {
            [items[0].Id] = 8, [items[1].Id] = 1200, [items[2].Id] = 40, [items[3].Id] = 35, [items[4].Id] = 6
        };
        foreach (var item in items)
        {
            var qty = openingQty[item.Id];
            db.GoodsReceiptLines.Add(new GoodsReceiptLine
            {
                CompanyId = cid, GoodsReceiptId = receipt.Id, StockItemId = item.Id,
                BinLocationId = bin1.Id, Quantity = qty, UnitCost = item.StandardCost
            });
            db.StockLevels.Add(new StockLevel { CompanyId = cid, StockItemId = item.Id, BinLocationId = bin1.Id, Quantity = qty });
            db.StockMovements.Add(new StockMovement
            {
                CompanyId = cid, StockItemId = item.Id, BinLocationId = bin1.Id,
                Direction = StockMovementDirection.In, Quantity = qty, UnitCost = item.StandardCost,
                MovementDate = DateTime.UtcNow.AddDays(-20), SourceType = StockMovementSourceType.GoodsReceipt,
                SourceDocumentId = receipt.Id, Reference = receipt.DocumentNumber
            });
        }
        await db.SaveChangesAsync(ct);

        // A few historical movements to make dashboard trend/charts non-empty.
        db.StockMovements.AddRange(
            new StockMovement { CompanyId = cid, StockItemId = items[2].Id, BinLocationId = bin1.Id, Direction = StockMovementDirection.Out, Quantity = -5, MovementDate = DateTime.UtcNow.AddDays(-12), SourceType = StockMovementSourceType.GoodsIssue, SourceDocumentId = 0, Reference = "GI-DEMO" },
            new StockMovement { CompanyId = cid, StockItemId = items[3].Id, BinLocationId = bin1.Id, Direction = StockMovementDirection.Out, Quantity = -3, MovementDate = DateTime.UtcNow.AddDays(-6), SourceType = StockMovementSourceType.GoodsIssue, SourceDocumentId = 0, Reference = "GI-DEMO" });
        await db.SaveChangesAsync(ct);

        logger.LogInformation("Seeding complete. Login: admin / Admin@123");
    }

    private static List<DynamicPermission> BuildPermissions()
    {
        var modules = new[] { "Warehouse", "StockItem", "GoodsReceipt", "GoodsIssue", "StockTransfer", "StockAdjustment", "InventoryCount" };
        var actions = new[] { "View", "Create", "Edit", "Delete", "Post" };
        var list = new List<DynamicPermission>();
        foreach (var m in modules)
            foreach (var a in actions)
                list.Add(new DynamicPermission { Code = $"{m}.{a}", Name = $"{a} {m}", ModuleCode = "WAREHOUSE", Category = m });
        return list;
    }
}
