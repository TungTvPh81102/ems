using Ems.Domain.Entities.Warehouse;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Ems.Persistence.Configurations;

public class WarehouseConfiguration : BaseEntityConfiguration<Warehouse>
{
    protected override void ConfigureEntity(EntityTypeBuilder<Warehouse> b)
    {
        b.Property(x => x.Code).HasMaxLength(32).IsRequired();
        b.Property(x => x.Name).HasMaxLength(256).IsRequired();
        b.Property(x => x.Type).HasConversion<int>();
        b.HasOne(x => x.Company).WithMany().HasForeignKey(x => x.CompanyId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.Factory).WithMany().HasForeignKey(x => x.FactoryId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.Location).WithMany().HasForeignKey(x => x.LocationId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.ManagerEmployee).WithMany().HasForeignKey(x => x.ManagerEmployeeId).OnDelete(DeleteBehavior.Restrict);
        b.HasIndex(x => new { x.CompanyId, x.Code }).IsUnique().HasFilter("[IsDeleted] = 0");
    }
}

public class WarehouseZoneConfiguration : BaseEntityConfiguration<WarehouseZone>
{
    protected override void ConfigureEntity(EntityTypeBuilder<WarehouseZone> b)
    {
        b.Property(x => x.Code).HasMaxLength(32).IsRequired();
        b.Property(x => x.Name).HasMaxLength(256).IsRequired();
        b.HasOne(x => x.Company).WithMany().HasForeignKey(x => x.CompanyId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.Warehouse).WithMany(w => w.Zones).HasForeignKey(x => x.WarehouseId).OnDelete(DeleteBehavior.Restrict);
        b.HasIndex(x => new { x.WarehouseId, x.Code }).IsUnique().HasFilter("[IsDeleted] = 0");
    }
}

public class ShelfConfiguration : BaseEntityConfiguration<Shelf>
{
    protected override void ConfigureEntity(EntityTypeBuilder<Shelf> b)
    {
        b.Property(x => x.Code).HasMaxLength(32).IsRequired();
        b.Property(x => x.Name).HasMaxLength(256).IsRequired();
        b.HasOne(x => x.Company).WithMany().HasForeignKey(x => x.CompanyId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.WarehouseZone).WithMany(z => z.Shelves).HasForeignKey(x => x.WarehouseZoneId).OnDelete(DeleteBehavior.Restrict);
        b.HasIndex(x => new { x.WarehouseZoneId, x.Code }).IsUnique().HasFilter("[IsDeleted] = 0");
    }
}

public class BinLocationConfiguration : BaseEntityConfiguration<BinLocation>
{
    protected override void ConfigureEntity(EntityTypeBuilder<BinLocation> b)
    {
        b.Property(x => x.Code).HasMaxLength(32).IsRequired();
        b.Property(x => x.Name).HasMaxLength(256).IsRequired();
        b.Property(x => x.Barcode).HasMaxLength(128);
        b.HasOne(x => x.Company).WithMany().HasForeignKey(x => x.CompanyId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.Shelf).WithMany(s => s.Bins).HasForeignKey(x => x.ShelfId).OnDelete(DeleteBehavior.Restrict);
        b.HasIndex(x => new { x.ShelfId, x.Code }).IsUnique().HasFilter("[IsDeleted] = 0");
        b.HasIndex(x => x.Barcode);
    }
}

public class StockItemCategoryConfiguration : BaseEntityConfiguration<StockItemCategory>
{
    protected override void ConfigureEntity(EntityTypeBuilder<StockItemCategory> b)
    {
        b.Property(x => x.Code).HasMaxLength(32).IsRequired();
        b.Property(x => x.Name).HasMaxLength(256).IsRequired();
        b.HasOne(x => x.Company).WithMany().HasForeignKey(x => x.CompanyId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.ParentCategory).WithMany().HasForeignKey(x => x.ParentCategoryId).OnDelete(DeleteBehavior.Restrict);
        b.HasIndex(x => new { x.CompanyId, x.Code }).IsUnique().HasFilter("[IsDeleted] = 0");
    }
}

public class StockItemConfiguration : BaseEntityConfiguration<StockItem>
{
    protected override void ConfigureEntity(EntityTypeBuilder<StockItem> b)
    {
        b.Property(x => x.Sku).HasMaxLength(64).IsRequired();
        b.Property(x => x.Name).HasMaxLength(256).IsRequired();
        b.Property(x => x.Description).HasMaxLength(1024);
        b.Property(x => x.Barcode).HasMaxLength(128);
        b.Property(x => x.CurrencyCode).HasMaxLength(3);
        b.Property(x => x.ItemType).HasConversion<int>();
        b.Property(x => x.TrackingMode).HasConversion<int>();
        b.Property(x => x.ReorderLevel).HasPrecision(18, 4);
        b.Property(x => x.ReorderQuantity).HasPrecision(18, 4);
        b.Property(x => x.StandardCost).HasPrecision(18, 4);
        b.HasOne(x => x.Company).WithMany().HasForeignKey(x => x.CompanyId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.Category).WithMany().HasForeignKey(x => x.CategoryId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.UnitOfMeasure).WithMany().HasForeignKey(x => x.UnitOfMeasureId).OnDelete(DeleteBehavior.Restrict);
        b.HasIndex(x => new { x.CompanyId, x.Sku }).IsUnique().HasFilter("[IsDeleted] = 0");
        b.HasIndex(x => x.Barcode);
    }
}

public class BatchConfiguration : BaseEntityConfiguration<Batch>
{
    protected override void ConfigureEntity(EntityTypeBuilder<Batch> b)
    {
        b.Property(x => x.BatchNumber).HasMaxLength(64).IsRequired();
        b.Property(x => x.SupplierReference).HasMaxLength(128);
        b.HasOne(x => x.Company).WithMany().HasForeignKey(x => x.CompanyId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.StockItem).WithMany().HasForeignKey(x => x.StockItemId).OnDelete(DeleteBehavior.Restrict);
        b.HasIndex(x => new { x.StockItemId, x.BatchNumber }).IsUnique().HasFilter("[IsDeleted] = 0");
    }
}

public class SerialNumberConfiguration : BaseEntityConfiguration<SerialNumber>
{
    protected override void ConfigureEntity(EntityTypeBuilder<SerialNumber> b)
    {
        b.Property(x => x.Serial).HasMaxLength(128).IsRequired();
        b.Property(x => x.Status).HasConversion<int>();
        b.HasOne(x => x.Company).WithMany().HasForeignKey(x => x.CompanyId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.StockItem).WithMany().HasForeignKey(x => x.StockItemId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.Batch).WithMany().HasForeignKey(x => x.BatchId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.CurrentBinLocation).WithMany().HasForeignKey(x => x.CurrentBinLocationId).OnDelete(DeleteBehavior.Restrict);
        b.HasIndex(x => new { x.StockItemId, x.Serial }).IsUnique().HasFilter("[IsDeleted] = 0");
    }
}

public class AssetConversionConfiguration : BaseEntityConfiguration<AssetConversion>
{
    protected override void ConfigureEntity(EntityTypeBuilder<AssetConversion> b)
    {
        b.Property(x => x.AssetReference).HasMaxLength(128);
        b.Property(x => x.Notes).HasMaxLength(1024);
        b.HasOne(x => x.Company).WithMany().HasForeignKey(x => x.CompanyId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.SerialNumber).WithMany().HasForeignKey(x => x.SerialNumberId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.StockItem).WithMany().HasForeignKey(x => x.StockItemId).OnDelete(DeleteBehavior.Restrict);
    }
}

public class StockLevelConfiguration : BaseEntityConfiguration<StockLevel>
{
    protected override void ConfigureEntity(EntityTypeBuilder<StockLevel> b)
    {
        b.Property(x => x.Quantity).HasPrecision(18, 4);
        b.Property(x => x.ReservedQuantity).HasPrecision(18, 4);
        b.HasOne(x => x.Company).WithMany().HasForeignKey(x => x.CompanyId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.StockItem).WithMany().HasForeignKey(x => x.StockItemId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.BinLocation).WithMany().HasForeignKey(x => x.BinLocationId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.Batch).WithMany().HasForeignKey(x => x.BatchId).OnDelete(DeleteBehavior.Restrict);
        // One balance row per (item, bin, batch): unique + covering lookup.
        b.HasIndex(x => new { x.StockItemId, x.BinLocationId, x.BatchId }).IsUnique().HasFilter("[IsDeleted] = 0");
    }
}

public class StockMovementConfiguration : BaseEntityConfiguration<StockMovement>
{
    protected override void ConfigureEntity(EntityTypeBuilder<StockMovement> b)
    {
        b.Property(x => x.Quantity).HasPrecision(18, 4);
        b.Property(x => x.UnitCost).HasPrecision(18, 4);
        b.Property(x => x.Direction).HasConversion<int>();
        b.Property(x => x.SourceType).HasConversion<int>();
        b.Property(x => x.Reference).HasMaxLength(64);
        b.HasOne(x => x.Company).WithMany().HasForeignKey(x => x.CompanyId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.StockItem).WithMany().HasForeignKey(x => x.StockItemId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.BinLocation).WithMany().HasForeignKey(x => x.BinLocationId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.Batch).WithMany().HasForeignKey(x => x.BatchId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.SerialNumber).WithMany().HasForeignKey(x => x.SerialNumberId).OnDelete(DeleteBehavior.Restrict);
        // Query patterns: ledger by item over time, and reconciliation to source documents.
        b.HasIndex(x => new { x.StockItemId, x.MovementDate });
        b.HasIndex(x => new { x.SourceType, x.SourceDocumentId });
        b.HasIndex(x => x.MovementDate);
    }
}
