using Ems.Domain.Entities.Metadata;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Ems.Persistence.Configurations;

public class ModuleRegistryConfiguration : BaseEntityConfiguration<ModuleRegistry>
{
    protected override void ConfigureEntity(EntityTypeBuilder<ModuleRegistry> b)
    {
        b.Property(x => x.Code).HasMaxLength(64).IsRequired();
        b.Property(x => x.Name).HasMaxLength(128).IsRequired();
        b.Property(x => x.Description).HasMaxLength(512);
        b.HasIndex(x => x.Code).IsUnique().HasFilter("[IsDeleted] = 0");
    }
}

public class DynamicFormConfiguration : BaseEntityConfiguration<DynamicForm>
{
    protected override void ConfigureEntity(EntityTypeBuilder<DynamicForm> b)
    {
        b.Property(x => x.Code).HasMaxLength(64).IsRequired();
        b.Property(x => x.Name).HasMaxLength(128).IsRequired();
        b.Property(x => x.TargetEntityType).HasMaxLength(128).IsRequired();
        b.Property(x => x.ModuleCode).HasMaxLength(64);
        b.HasOne(x => x.Company).WithMany().HasForeignKey(x => x.CompanyId).OnDelete(DeleteBehavior.Restrict);
        b.HasIndex(x => new { x.CompanyId, x.Code }).IsUnique().HasFilter("[IsDeleted] = 0");
    }
}

public class DynamicFieldConfiguration : BaseEntityConfiguration<DynamicField>
{
    protected override void ConfigureEntity(EntityTypeBuilder<DynamicField> b)
    {
        b.Property(x => x.Code).HasMaxLength(64).IsRequired();
        b.Property(x => x.Label).HasMaxLength(128).IsRequired();
        b.Property(x => x.FieldType).HasConversion<int>();
        b.Property(x => x.DefaultValue).HasMaxLength(512);
        b.HasOne(x => x.Company).WithMany().HasForeignKey(x => x.CompanyId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.DynamicForm).WithMany(f => f.Fields).HasForeignKey(x => x.DynamicFormId).OnDelete(DeleteBehavior.Cascade);
        b.HasIndex(x => new { x.DynamicFormId, x.Code }).IsUnique().HasFilter("[IsDeleted] = 0");
    }
}

public class DynamicValidationConfiguration : BaseEntityConfiguration<DynamicValidation>
{
    protected override void ConfigureEntity(EntityTypeBuilder<DynamicValidation> b)
    {
        b.Property(x => x.RuleType).HasMaxLength(64).IsRequired();
        b.Property(x => x.RuleValue).HasMaxLength(512);
        b.Property(x => x.ErrorMessage).HasMaxLength(512);
        b.HasOne(x => x.Company).WithMany().HasForeignKey(x => x.CompanyId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.DynamicField).WithMany(f => f.Validations).HasForeignKey(x => x.DynamicFieldId).OnDelete(DeleteBehavior.Cascade);
    }
}

public class DynamicWorkflowConfiguration : BaseEntityConfiguration<DynamicWorkflow>
{
    protected override void ConfigureEntity(EntityTypeBuilder<DynamicWorkflow> b)
    {
        b.Property(x => x.Code).HasMaxLength(64).IsRequired();
        b.Property(x => x.Name).HasMaxLength(128).IsRequired();
        b.Property(x => x.TargetEntityType).HasMaxLength(128).IsRequired();
        b.HasOne(x => x.Company).WithMany().HasForeignKey(x => x.CompanyId).OnDelete(DeleteBehavior.Restrict);
        b.HasIndex(x => new { x.CompanyId, x.Code }).IsUnique().HasFilter("[IsDeleted] = 0");
    }
}

public class DynamicApprovalConfiguration : BaseEntityConfiguration<DynamicApproval>
{
    protected override void ConfigureEntity(EntityTypeBuilder<DynamicApproval> b)
    {
        b.Property(x => x.StepName).HasMaxLength(128).IsRequired();
        b.Property(x => x.ApproverRule).HasMaxLength(256);
        b.HasOne(x => x.Company).WithMany().HasForeignKey(x => x.CompanyId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.DynamicWorkflow).WithMany().HasForeignKey(x => x.DynamicWorkflowId).OnDelete(DeleteBehavior.Cascade);
    }
}

public class DynamicServiceConfiguration : BaseEntityConfiguration<DynamicService>
{
    protected override void ConfigureEntity(EntityTypeBuilder<DynamicService> b)
    {
        b.Property(x => x.Code).HasMaxLength(64).IsRequired();
        b.Property(x => x.Name).HasMaxLength(128).IsRequired();
        b.Property(x => x.EndpointTemplate).HasMaxLength(512);
        b.HasOne(x => x.Company).WithMany().HasForeignKey(x => x.CompanyId).OnDelete(DeleteBehavior.Restrict);
        b.HasIndex(x => new { x.CompanyId, x.Code }).IsUnique().HasFilter("[IsDeleted] = 0");
    }
}

public class DynamicMenuConfiguration : BaseEntityConfiguration<DynamicMenu>
{
    protected override void ConfigureEntity(EntityTypeBuilder<DynamicMenu> b)
    {
        b.Property(x => x.Code).HasMaxLength(64).IsRequired();
        b.Property(x => x.Label).HasMaxLength(128).IsRequired();
        b.Property(x => x.Icon).HasMaxLength(64);
        b.Property(x => x.Url).HasMaxLength(256);
        b.Property(x => x.RequiredPermissionCode).HasMaxLength(128);
        b.HasOne(x => x.Company).WithMany().HasForeignKey(x => x.CompanyId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.ParentMenu).WithMany().HasForeignKey(x => x.ParentMenuId).OnDelete(DeleteBehavior.Restrict);
        b.HasIndex(x => new { x.CompanyId, x.Code }).IsUnique().HasFilter("[IsDeleted] = 0");
    }
}

public class DynamicConfigurationConfiguration : BaseEntityConfiguration<DynamicConfiguration>
{
    protected override void ConfigureEntity(EntityTypeBuilder<DynamicConfiguration> b)
    {
        b.Property(x => x.Key).HasMaxLength(128).IsRequired();
        b.Property(x => x.Value).HasMaxLength(2048);
        b.Property(x => x.Category).HasMaxLength(64);
        b.Property(x => x.Description).HasMaxLength(512);
        b.HasOne(x => x.Company).WithMany().HasForeignKey(x => x.CompanyId).OnDelete(DeleteBehavior.Restrict);
        b.HasIndex(x => new { x.CompanyId, x.Key }).IsUnique().HasFilter("[IsDeleted] = 0");
    }
}
