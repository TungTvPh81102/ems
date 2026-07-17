using Ems.Domain.Entities.Core;
using Ems.Domain.Entities.Metadata;
using Ems.Domain.Entities.Security;
using Ems.Domain.Entities.Shared;
using Ems.Domain.Entities.Warehouse;
using Microsoft.EntityFrameworkCore;
using WarehouseEntity = Ems.Domain.Entities.Warehouse.Warehouse;

namespace Ems.Application.Common.Interfaces;

/// <summary>
/// Abstraction over the persistence context so application services do not depend on the
/// concrete EF Core DbContext implementation.
/// </summary>
public interface IEmsDbContext
{
    // Core / shared platform
    DbSet<Company> Companies { get; }
    DbSet<Factory> Factories { get; }
    DbSet<Department> Departments { get; }
    DbSet<CostCenter> CostCenters { get; }
    DbSet<Location> Locations { get; }
    DbSet<Employee> Employees { get; }
    DbSet<UserAccount> UserAccounts { get; }
    DbSet<Currency> Currencies { get; }
    DbSet<Language> Languages { get; }
    DbSet<UnitOfMeasure> UnitsOfMeasure { get; }

    // Security / RBAC
    DbSet<Role> Roles { get; }
    DbSet<DynamicPermission> Permissions { get; }
    DbSet<RolePermission> RolePermissions { get; }
    DbSet<EmployeeRole> EmployeeRoles { get; }

    // Shared
    DbSet<Attachment> Attachments { get; }
    DbSet<ApprovalRequest> ApprovalRequests { get; }
    DbSet<AuditLog> AuditLogs { get; }

    // Warehouse structure & master data
    DbSet<WarehouseEntity> Warehouses { get; }
    DbSet<WarehouseZone> WarehouseZones { get; }
    DbSet<Shelf> Shelves { get; }
    DbSet<BinLocation> BinLocations { get; }
    DbSet<StockItemCategory> StockItemCategories { get; }
    DbSet<StockItem> StockItems { get; }
    DbSet<Batch> Batches { get; }
    DbSet<SerialNumber> SerialNumbers { get; }
    DbSet<AssetConversion> AssetConversions { get; }

    // Stock
    DbSet<StockLevel> StockLevels { get; }
    DbSet<StockMovement> StockMovements { get; }

    // Documents
    DbSet<GoodsReceipt> GoodsReceipts { get; }
    DbSet<GoodsReceiptLine> GoodsReceiptLines { get; }
    DbSet<GoodsIssue> GoodsIssues { get; }
    DbSet<GoodsIssueLine> GoodsIssueLines { get; }
    DbSet<StockTransfer> StockTransfers { get; }
    DbSet<StockTransferLine> StockTransferLines { get; }
    DbSet<StockAdjustment> StockAdjustments { get; }
    DbSet<StockAdjustmentLine> StockAdjustmentLines { get; }
    DbSet<InventoryCount> InventoryCounts { get; }
    DbSet<InventoryCountLine> InventoryCountLines { get; }

    // Dynamic metadata
    DbSet<ModuleRegistry> Modules { get; }
    DbSet<DynamicForm> DynamicForms { get; }
    DbSet<DynamicField> DynamicFields { get; }
    DbSet<DynamicValidation> DynamicValidations { get; }
    DbSet<DynamicWorkflow> DynamicWorkflows { get; }
    DbSet<DynamicApproval> DynamicApprovals { get; }
    DbSet<DynamicService> DynamicServices { get; }
    DbSet<DynamicMenu> DynamicMenus { get; }
    DbSet<DynamicConfiguration> DynamicConfigurations { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
