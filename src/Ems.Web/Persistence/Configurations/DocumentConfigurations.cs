using Ems.Domain.Entities.Warehouse;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Ems.Persistence.Configurations;

public class GoodsReceiptConfiguration : BaseEntityConfiguration<GoodsReceipt>
{
    protected override void ConfigureEntity(EntityTypeBuilder<GoodsReceipt> b)
    {
        b.Property(x => x.DocumentNumber).HasMaxLength(32).IsRequired();
        b.Property(x => x.SupplierReference).HasMaxLength(128);
        b.Property(x => x.Notes).HasMaxLength(1024);
        b.Property(x => x.Status).HasConversion<int>();
        b.HasOne(x => x.Company).WithMany().HasForeignKey(x => x.CompanyId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.Warehouse).WithMany().HasForeignKey(x => x.WarehouseId).OnDelete(DeleteBehavior.Restrict);
        b.HasIndex(x => new { x.CompanyId, x.DocumentNumber }).IsUnique().HasFilter("[IsDeleted] = 0");
        b.HasIndex(x => new { x.WarehouseId, x.Status });
    }
}

public class GoodsReceiptLineConfiguration : BaseEntityConfiguration<GoodsReceiptLine>
{
    protected override void ConfigureEntity(EntityTypeBuilder<GoodsReceiptLine> b)
    {
        b.Property(x => x.Quantity).HasPrecision(18, 4);
        b.Property(x => x.UnitCost).HasPrecision(18, 4);
        b.HasOne(x => x.Company).WithMany().HasForeignKey(x => x.CompanyId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.GoodsReceipt).WithMany(d => d.Lines).HasForeignKey(x => x.GoodsReceiptId).OnDelete(DeleteBehavior.Cascade);
        b.HasOne(x => x.StockItem).WithMany().HasForeignKey(x => x.StockItemId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.BinLocation).WithMany().HasForeignKey(x => x.BinLocationId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.Batch).WithMany().HasForeignKey(x => x.BatchId).OnDelete(DeleteBehavior.Restrict);
        b.HasIndex(x => x.GoodsReceiptId);
    }
}

public class GoodsIssueConfiguration : BaseEntityConfiguration<GoodsIssue>
{
    protected override void ConfigureEntity(EntityTypeBuilder<GoodsIssue> b)
    {
        b.Property(x => x.DocumentNumber).HasMaxLength(32).IsRequired();
        b.Property(x => x.Notes).HasMaxLength(1024);
        b.Property(x => x.Status).HasConversion<int>();
        b.HasOne(x => x.Company).WithMany().HasForeignKey(x => x.CompanyId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.Warehouse).WithMany().HasForeignKey(x => x.WarehouseId).OnDelete(DeleteBehavior.Restrict);
        b.HasIndex(x => new { x.CompanyId, x.DocumentNumber }).IsUnique().HasFilter("[IsDeleted] = 0");
        b.HasIndex(x => new { x.WarehouseId, x.Status });
    }
}

public class GoodsIssueLineConfiguration : BaseEntityConfiguration<GoodsIssueLine>
{
    protected override void ConfigureEntity(EntityTypeBuilder<GoodsIssueLine> b)
    {
        b.Property(x => x.Quantity).HasPrecision(18, 4);
        b.Property(x => x.UnitCost).HasPrecision(18, 4);
        b.HasOne(x => x.Company).WithMany().HasForeignKey(x => x.CompanyId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.GoodsIssue).WithMany(d => d.Lines).HasForeignKey(x => x.GoodsIssueId).OnDelete(DeleteBehavior.Cascade);
        b.HasOne(x => x.StockItem).WithMany().HasForeignKey(x => x.StockItemId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.BinLocation).WithMany().HasForeignKey(x => x.BinLocationId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.Batch).WithMany().HasForeignKey(x => x.BatchId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.SerialNumber).WithMany().HasForeignKey(x => x.SerialNumberId).OnDelete(DeleteBehavior.Restrict);
        b.HasIndex(x => x.GoodsIssueId);
    }
}

public class StockTransferConfiguration : BaseEntityConfiguration<StockTransfer>
{
    protected override void ConfigureEntity(EntityTypeBuilder<StockTransfer> b)
    {
        b.Property(x => x.DocumentNumber).HasMaxLength(32).IsRequired();
        b.Property(x => x.Notes).HasMaxLength(1024);
        b.Property(x => x.Status).HasConversion<int>();
        b.HasOne(x => x.Company).WithMany().HasForeignKey(x => x.CompanyId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.SourceWarehouse).WithMany().HasForeignKey(x => x.SourceWarehouseId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.DestinationWarehouse).WithMany().HasForeignKey(x => x.DestinationWarehouseId).OnDelete(DeleteBehavior.Restrict);
        b.HasIndex(x => new { x.CompanyId, x.DocumentNumber }).IsUnique().HasFilter("[IsDeleted] = 0");
    }
}

public class StockTransferLineConfiguration : BaseEntityConfiguration<StockTransferLine>
{
    protected override void ConfigureEntity(EntityTypeBuilder<StockTransferLine> b)
    {
        b.Property(x => x.Quantity).HasPrecision(18, 4);
        b.HasOne(x => x.Company).WithMany().HasForeignKey(x => x.CompanyId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.StockTransfer).WithMany(d => d.Lines).HasForeignKey(x => x.StockTransferId).OnDelete(DeleteBehavior.Cascade);
        b.HasOne(x => x.StockItem).WithMany().HasForeignKey(x => x.StockItemId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.SourceBinLocation).WithMany().HasForeignKey(x => x.SourceBinLocationId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.DestinationBinLocation).WithMany().HasForeignKey(x => x.DestinationBinLocationId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.Batch).WithMany().HasForeignKey(x => x.BatchId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.SerialNumber).WithMany().HasForeignKey(x => x.SerialNumberId).OnDelete(DeleteBehavior.Restrict);
        b.HasIndex(x => x.StockTransferId);
    }
}

public class StockAdjustmentConfiguration : BaseEntityConfiguration<StockAdjustment>
{
    protected override void ConfigureEntity(EntityTypeBuilder<StockAdjustment> b)
    {
        b.Property(x => x.DocumentNumber).HasMaxLength(32).IsRequired();
        b.Property(x => x.Reason).HasMaxLength(256);
        b.Property(x => x.Notes).HasMaxLength(1024);
        b.Property(x => x.Status).HasConversion<int>();
        b.HasOne(x => x.Company).WithMany().HasForeignKey(x => x.CompanyId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.Warehouse).WithMany().HasForeignKey(x => x.WarehouseId).OnDelete(DeleteBehavior.Restrict);
        b.HasIndex(x => new { x.CompanyId, x.DocumentNumber }).IsUnique().HasFilter("[IsDeleted] = 0");
    }
}

public class StockAdjustmentLineConfiguration : BaseEntityConfiguration<StockAdjustmentLine>
{
    protected override void ConfigureEntity(EntityTypeBuilder<StockAdjustmentLine> b)
    {
        b.Property(x => x.QuantityDelta).HasPrecision(18, 4);
        b.Property(x => x.UnitCost).HasPrecision(18, 4);
        b.HasOne(x => x.Company).WithMany().HasForeignKey(x => x.CompanyId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.StockAdjustment).WithMany(d => d.Lines).HasForeignKey(x => x.StockAdjustmentId).OnDelete(DeleteBehavior.Cascade);
        b.HasOne(x => x.StockItem).WithMany().HasForeignKey(x => x.StockItemId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.BinLocation).WithMany().HasForeignKey(x => x.BinLocationId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.Batch).WithMany().HasForeignKey(x => x.BatchId).OnDelete(DeleteBehavior.Restrict);
        b.HasIndex(x => x.StockAdjustmentId);
    }
}

public class InventoryCountConfiguration : BaseEntityConfiguration<InventoryCount>
{
    protected override void ConfigureEntity(EntityTypeBuilder<InventoryCount> b)
    {
        b.Property(x => x.DocumentNumber).HasMaxLength(32).IsRequired();
        b.Property(x => x.Notes).HasMaxLength(1024);
        b.Property(x => x.Status).HasConversion<int>();
        b.HasOne(x => x.Company).WithMany().HasForeignKey(x => x.CompanyId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.Warehouse).WithMany().HasForeignKey(x => x.WarehouseId).OnDelete(DeleteBehavior.Restrict);
        b.HasIndex(x => new { x.CompanyId, x.DocumentNumber }).IsUnique().HasFilter("[IsDeleted] = 0");
    }
}

public class InventoryCountLineConfiguration : BaseEntityConfiguration<InventoryCountLine>
{
    protected override void ConfigureEntity(EntityTypeBuilder<InventoryCountLine> b)
    {
        b.Property(x => x.SystemQuantity).HasPrecision(18, 4);
        b.Property(x => x.CountedQuantity).HasPrecision(18, 4);
        b.Property(x => x.VarianceQuantity).HasPrecision(18, 4);
        b.HasOne(x => x.Company).WithMany().HasForeignKey(x => x.CompanyId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.InventoryCount).WithMany(d => d.Lines).HasForeignKey(x => x.InventoryCountId).OnDelete(DeleteBehavior.Cascade);
        b.HasOne(x => x.StockItem).WithMany().HasForeignKey(x => x.StockItemId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.BinLocation).WithMany().HasForeignKey(x => x.BinLocationId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.Batch).WithMany().HasForeignKey(x => x.BatchId).OnDelete(DeleteBehavior.Restrict);
        b.HasIndex(x => x.InventoryCountId);
    }
}
