using Ems.Domain.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Ems.Persistence.Configurations;

/// <summary>
/// Applies the conventions mandated for every business table: bigint IDENTITY PK,
/// rowversion concurrency token, audit column lengths and a soft-delete query filter.
/// </summary>
public abstract class BaseEntityConfiguration<TEntity> : IEntityTypeConfiguration<TEntity>
    where TEntity : BaseEntity
{
    public virtual void Configure(EntityTypeBuilder<TEntity> builder)
    {
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).ValueGeneratedOnAdd();

        builder.Property(e => e.RowVersion).IsRowVersion();

        builder.Property(e => e.CreatedBy).HasMaxLength(128);
        builder.Property(e => e.ModifiedBy).HasMaxLength(128);
        builder.Property(e => e.DeletedBy).HasMaxLength(128);

        builder.HasQueryFilter(e => !e.IsDeleted);
        builder.HasIndex(e => e.IsDeleted);

        ConfigureEntity(builder);
    }

    protected abstract void ConfigureEntity(EntityTypeBuilder<TEntity> builder);
}
