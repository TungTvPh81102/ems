using Ems.Domain.Entities.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Ems.Persistence.Configurations;

public class CompanyConfiguration : BaseEntityConfiguration<Company>
{
    protected override void ConfigureEntity(EntityTypeBuilder<Company> b)
    {
        b.Property(x => x.Code).HasMaxLength(32).IsRequired();
        b.Property(x => x.Name).HasMaxLength(256).IsRequired();
        b.Property(x => x.LegalName).HasMaxLength(256);
        b.Property(x => x.TaxCode).HasMaxLength(64);
        b.Property(x => x.DefaultCurrencyCode).HasMaxLength(3);
        b.Property(x => x.DefaultLanguageCode).HasMaxLength(10);
        b.Property(x => x.TimeZoneId).HasMaxLength(64);
        b.HasIndex(x => x.Code).IsUnique().HasFilter("[IsDeleted] = 0");
    }
}

public class FactoryConfiguration : BaseEntityConfiguration<Factory>
{
    protected override void ConfigureEntity(EntityTypeBuilder<Factory> b)
    {
        b.Property(x => x.Code).HasMaxLength(32).IsRequired();
        b.Property(x => x.Name).HasMaxLength(256).IsRequired();
        b.HasOne(x => x.Company).WithMany(c => c.Factories).HasForeignKey(x => x.CompanyId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.Location).WithMany().HasForeignKey(x => x.LocationId).OnDelete(DeleteBehavior.Restrict);
        b.HasIndex(x => new { x.CompanyId, x.Code }).IsUnique().HasFilter("[IsDeleted] = 0");
    }
}

public class DepartmentConfiguration : BaseEntityConfiguration<Department>
{
    protected override void ConfigureEntity(EntityTypeBuilder<Department> b)
    {
        b.Property(x => x.Code).HasMaxLength(32).IsRequired();
        b.Property(x => x.Name).HasMaxLength(256).IsRequired();
        b.HasOne(x => x.Company).WithMany(c => c.Departments).HasForeignKey(x => x.CompanyId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.ParentDepartment).WithMany().HasForeignKey(x => x.ParentDepartmentId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.CostCenter).WithMany().HasForeignKey(x => x.CostCenterId).OnDelete(DeleteBehavior.Restrict);
        b.HasIndex(x => new { x.CompanyId, x.Code }).IsUnique().HasFilter("[IsDeleted] = 0");
    }
}

public class CostCenterConfiguration : BaseEntityConfiguration<CostCenter>
{
    protected override void ConfigureEntity(EntityTypeBuilder<CostCenter> b)
    {
        b.Property(x => x.Code).HasMaxLength(32).IsRequired();
        b.Property(x => x.Name).HasMaxLength(256).IsRequired();
        b.HasOne(x => x.Company).WithMany().HasForeignKey(x => x.CompanyId).OnDelete(DeleteBehavior.Restrict);
        b.HasIndex(x => new { x.CompanyId, x.Code }).IsUnique().HasFilter("[IsDeleted] = 0");
    }
}

public class LocationConfiguration : BaseEntityConfiguration<Location>
{
    protected override void ConfigureEntity(EntityTypeBuilder<Location> b)
    {
        b.Property(x => x.Code).HasMaxLength(32).IsRequired();
        b.Property(x => x.Name).HasMaxLength(256).IsRequired();
        b.Property(x => x.Type).HasMaxLength(32);
        b.Property(x => x.CountryCode).HasMaxLength(2);
        b.Property(x => x.AddressLine).HasMaxLength(512);
        b.HasOne(x => x.Company).WithMany().HasForeignKey(x => x.CompanyId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.ParentLocation).WithMany().HasForeignKey(x => x.ParentLocationId).OnDelete(DeleteBehavior.Restrict);
        b.HasIndex(x => new { x.CompanyId, x.Code }).IsUnique().HasFilter("[IsDeleted] = 0");
    }
}

public class EmployeeConfiguration : BaseEntityConfiguration<Employee>
{
    protected override void ConfigureEntity(EntityTypeBuilder<Employee> b)
    {
        b.Property(x => x.EmployeeCode).HasMaxLength(32).IsRequired();
        b.Property(x => x.Username).HasMaxLength(128).IsRequired();
        b.Property(x => x.DisplayName).HasMaxLength(256).IsRequired();
        b.Property(x => x.Email).HasMaxLength(256);
        b.Property(x => x.Title).HasMaxLength(128);
        b.Property(x => x.Status).HasConversion<int>();
        b.HasOne(x => x.Company).WithMany().HasForeignKey(x => x.CompanyId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.Department).WithMany().HasForeignKey(x => x.DepartmentId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.Factory).WithMany().HasForeignKey(x => x.FactoryId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.Manager).WithMany().HasForeignKey(x => x.ManagerId).OnDelete(DeleteBehavior.Restrict);
        b.HasIndex(x => new { x.CompanyId, x.EmployeeCode }).IsUnique().HasFilter("[IsDeleted] = 0");
        b.HasIndex(x => x.Username);
    }
}

public class UserAccountConfiguration : BaseEntityConfiguration<UserAccount>
{
    protected override void ConfigureEntity(EntityTypeBuilder<UserAccount> b)
    {
        b.Property(x => x.Provider).HasMaxLength(64).IsRequired();
        b.Property(x => x.ExternalId).HasMaxLength(256).IsRequired();
        b.Property(x => x.PasswordHash).HasMaxLength(512);
        b.HasOne(x => x.Employee).WithMany().HasForeignKey(x => x.EmployeeId).OnDelete(DeleteBehavior.Restrict);
        b.HasIndex(x => new { x.Provider, x.ExternalId }).IsUnique().HasFilter("[IsDeleted] = 0");
    }
}

public class CurrencyConfiguration : BaseEntityConfiguration<Currency>
{
    protected override void ConfigureEntity(EntityTypeBuilder<Currency> b)
    {
        b.Property(x => x.Code).HasMaxLength(3).IsRequired();
        b.Property(x => x.Name).HasMaxLength(64).IsRequired();
        b.Property(x => x.Symbol).HasMaxLength(8);
        b.HasIndex(x => x.Code).IsUnique().HasFilter("[IsDeleted] = 0");
    }
}

public class LanguageConfiguration : BaseEntityConfiguration<Language>
{
    protected override void ConfigureEntity(EntityTypeBuilder<Language> b)
    {
        b.Property(x => x.Code).HasMaxLength(10).IsRequired();
        b.Property(x => x.Name).HasMaxLength(64).IsRequired();
        b.Property(x => x.NativeName).HasMaxLength(64);
        b.HasIndex(x => x.Code).IsUnique().HasFilter("[IsDeleted] = 0");
    }
}

public class UnitOfMeasureConfiguration : BaseEntityConfiguration<UnitOfMeasure>
{
    protected override void ConfigureEntity(EntityTypeBuilder<UnitOfMeasure> b)
    {
        b.Property(x => x.Code).HasMaxLength(16).IsRequired();
        b.Property(x => x.Name).HasMaxLength(64).IsRequired();
        b.HasOne(x => x.Company).WithMany().HasForeignKey(x => x.CompanyId).OnDelete(DeleteBehavior.Restrict);
        b.HasIndex(x => new { x.CompanyId, x.Code }).IsUnique().HasFilter("[IsDeleted] = 0");
    }
}
