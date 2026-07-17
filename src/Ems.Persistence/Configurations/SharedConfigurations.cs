using Ems.Domain.Entities.Security;
using Ems.Domain.Entities.Shared;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Ems.Persistence.Configurations;

public class RoleConfiguration : BaseEntityConfiguration<Role>
{
    protected override void ConfigureEntity(EntityTypeBuilder<Role> b)
    {
        b.Property(x => x.Code).HasMaxLength(64).IsRequired();
        b.Property(x => x.Name).HasMaxLength(128).IsRequired();
        b.Property(x => x.Description).HasMaxLength(512);
        b.HasOne(x => x.Company).WithMany().HasForeignKey(x => x.CompanyId).OnDelete(DeleteBehavior.Restrict);
        b.HasIndex(x => new { x.CompanyId, x.Code }).IsUnique().HasFilter("[IsDeleted] = 0");
    }
}

public class DynamicPermissionConfiguration : BaseEntityConfiguration<DynamicPermission>
{
    protected override void ConfigureEntity(EntityTypeBuilder<DynamicPermission> b)
    {
        b.Property(x => x.Code).HasMaxLength(128).IsRequired();
        b.Property(x => x.Name).HasMaxLength(256).IsRequired();
        b.Property(x => x.ModuleCode).HasMaxLength(64);
        b.Property(x => x.Category).HasMaxLength(64);
        b.HasIndex(x => x.Code).IsUnique().HasFilter("[IsDeleted] = 0");
    }
}

public class RolePermissionConfiguration : BaseEntityConfiguration<RolePermission>
{
    protected override void ConfigureEntity(EntityTypeBuilder<RolePermission> b)
    {
        b.HasOne(x => x.Company).WithMany().HasForeignKey(x => x.CompanyId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.Role).WithMany(r => r.RolePermissions).HasForeignKey(x => x.RoleId).OnDelete(DeleteBehavior.Cascade);
        b.HasOne(x => x.Permission).WithMany().HasForeignKey(x => x.PermissionId).OnDelete(DeleteBehavior.Restrict);
        b.HasIndex(x => new { x.RoleId, x.PermissionId }).IsUnique().HasFilter("[IsDeleted] = 0");
    }
}

public class EmployeeRoleConfiguration : BaseEntityConfiguration<EmployeeRole>
{
    protected override void ConfigureEntity(EntityTypeBuilder<EmployeeRole> b)
    {
        b.HasOne(x => x.Company).WithMany().HasForeignKey(x => x.CompanyId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.Employee).WithMany().HasForeignKey(x => x.EmployeeId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.Role).WithMany().HasForeignKey(x => x.RoleId).OnDelete(DeleteBehavior.Restrict);
        b.HasIndex(x => new { x.EmployeeId, x.RoleId }).IsUnique().HasFilter("[IsDeleted] = 0");
    }
}

public class AttachmentConfiguration : BaseEntityConfiguration<Attachment>
{
    protected override void ConfigureEntity(EntityTypeBuilder<Attachment> b)
    {
        b.Property(x => x.EntityType).HasMaxLength(128).IsRequired();
        b.Property(x => x.FileName).HasMaxLength(256).IsRequired();
        b.Property(x => x.StoredFileName).HasMaxLength(256).IsRequired();
        b.Property(x => x.ContentType).HasMaxLength(128).IsRequired();
        b.Property(x => x.StoragePath).HasMaxLength(512).IsRequired();
        b.Property(x => x.Description).HasMaxLength(512);
        b.HasOne(x => x.Company).WithMany().HasForeignKey(x => x.CompanyId).OnDelete(DeleteBehavior.Restrict);
        b.HasIndex(x => new { x.EntityType, x.EntityId });
    }
}

public class ApprovalRequestConfiguration : BaseEntityConfiguration<ApprovalRequest>
{
    protected override void ConfigureEntity(EntityTypeBuilder<ApprovalRequest> b)
    {
        b.Property(x => x.EntityType).HasMaxLength(128).IsRequired();
        b.Property(x => x.Status).HasConversion<int>();
        b.Property(x => x.Comment).HasMaxLength(1024);
        b.HasOne(x => x.Company).WithMany().HasForeignKey(x => x.CompanyId).OnDelete(DeleteBehavior.Restrict);
        b.HasIndex(x => new { x.EntityType, x.EntityId });
    }
}

public class AuditLogConfiguration : IEntityTypeConfiguration<AuditLog>
{
    public void Configure(EntityTypeBuilder<AuditLog> b)
    {
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).ValueGeneratedOnAdd();
        b.Property(x => x.EntityType).HasMaxLength(128).IsRequired();
        b.Property(x => x.EntityId).HasMaxLength(64).IsRequired();
        b.Property(x => x.Action).HasMaxLength(16).IsRequired();
        b.Property(x => x.ChangedBy).HasMaxLength(128);
        b.HasIndex(x => new { x.EntityType, x.EntityId });
        b.HasIndex(x => x.ChangedDate);
    }
}
