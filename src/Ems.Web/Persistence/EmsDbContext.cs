using System.Reflection;
using Ems.Application.Common.Interfaces;
using Ems.Domain.Entities.Core;
using Ems.Domain.Entities.Metadata;
using Ems.Domain.Entities.Security;
using Ems.Domain.Entities.Shared;
using Ems.Domain.Entities.Warehouse;
using Microsoft.EntityFrameworkCore;
using WarehouseEntity = Ems.Domain.Entities.Warehouse.Warehouse;

namespace Ems.Persistence;

public class EmsDbContext : DbContext, IEmsDbContext
{
    public EmsDbContext(DbContextOptions<EmsDbContext> options) : base(options)
    {
    }

    // Core / shared platform
    public DbSet<Company> Companies => Set<Company>();
    public DbSet<Factory> Factories => Set<Factory>();
    public DbSet<Department> Departments => Set<Department>();
    public DbSet<CostCenter> CostCenters => Set<CostCenter>();
    public DbSet<Location> Locations => Set<Location>();
    public DbSet<Employee> Employees => Set<Employee>();
    public DbSet<UserAccount> UserAccounts => Set<UserAccount>();
    public DbSet<Currency> Currencies => Set<Currency>();
    public DbSet<Language> Languages => Set<Language>();
    public DbSet<UnitOfMeasure> UnitsOfMeasure => Set<UnitOfMeasure>();

    // Security / RBAC
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<DynamicPermission> Permissions => Set<DynamicPermission>();
    public DbSet<RolePermission> RolePermissions => Set<RolePermission>();
    public DbSet<EmployeeRole> EmployeeRoles => Set<EmployeeRole>();

    // Shared
    public DbSet<Attachment> Attachments => Set<Attachment>();
    public DbSet<ApprovalRequest> ApprovalRequests => Set<ApprovalRequest>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

    // Warehouse structure & master data
    public DbSet<WarehouseEntity> Warehouses => Set<WarehouseEntity>();
    public DbSet<WarehouseZone> WarehouseZones => Set<WarehouseZone>();
    public DbSet<Shelf> Shelves => Set<Shelf>();
    public DbSet<BinLocation> BinLocations => Set<BinLocation>();
    public DbSet<StockItemCategory> StockItemCategories => Set<StockItemCategory>();
    public DbSet<StockItem> StockItems => Set<StockItem>();
    public DbSet<Batch> Batches => Set<Batch>();
    public DbSet<SerialNumber> SerialNumbers => Set<SerialNumber>();
    public DbSet<AssetConversion> AssetConversions => Set<AssetConversion>();

    // Stock
    public DbSet<StockLevel> StockLevels => Set<StockLevel>();
    public DbSet<StockMovement> StockMovements => Set<StockMovement>();

    // Documents
    public DbSet<GoodsReceipt> GoodsReceipts => Set<GoodsReceipt>();
    public DbSet<GoodsReceiptLine> GoodsReceiptLines => Set<GoodsReceiptLine>();
    public DbSet<GoodsIssue> GoodsIssues => Set<GoodsIssue>();
    public DbSet<GoodsIssueLine> GoodsIssueLines => Set<GoodsIssueLine>();
    public DbSet<StockTransfer> StockTransfers => Set<StockTransfer>();
    public DbSet<StockTransferLine> StockTransferLines => Set<StockTransferLine>();
    public DbSet<StockAdjustment> StockAdjustments => Set<StockAdjustment>();
    public DbSet<StockAdjustmentLine> StockAdjustmentLines => Set<StockAdjustmentLine>();
    public DbSet<InventoryCount> InventoryCounts => Set<InventoryCount>();
    public DbSet<InventoryCountLine> InventoryCountLines => Set<InventoryCountLine>();

    // Dynamic metadata
    public DbSet<ModuleRegistry> Modules => Set<ModuleRegistry>();
    public DbSet<DynamicForm> DynamicForms => Set<DynamicForm>();
    public DbSet<DynamicField> DynamicFields => Set<DynamicField>();
    public DbSet<DynamicValidation> DynamicValidations => Set<DynamicValidation>();
    public DbSet<DynamicWorkflow> DynamicWorkflows => Set<DynamicWorkflow>();
    public DbSet<DynamicApproval> DynamicApprovals => Set<DynamicApproval>();
    public DbSet<DynamicService> DynamicServices => Set<DynamicService>();
    public DbSet<DynamicMenu> DynamicMenus => Set<DynamicMenu>();
    public DbSet<DynamicConfiguration> DynamicConfigurations => Set<DynamicConfiguration>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
    }
}
