using Ems.Domain.Common;

namespace Ems.Domain.Entities.Core;

/// <summary>ISO currency reference (platform-wide, not tenant scoped).</summary>
public class Currency : BaseEntity
{
    public string Code { get; set; } = default!; // ISO 4217, e.g. "VND"
    public string Name { get; set; } = default!;
    public string? Symbol { get; set; }
    public int DecimalPlaces { get; set; } = 2;
    public bool IsActive { get; set; } = true;
}

/// <summary>Supported UI language (platform-wide).</summary>
public class Language : BaseEntity
{
    public string Code { get; set; } = default!; // culture, e.g. "vi", "en", "zh"
    public string Name { get; set; } = default!;
    public string? NativeName { get; set; }
    public bool IsDefault { get; set; }
    public bool IsActive { get; set; } = true;
}

/// <summary>Unit of measure for stock items (tenant scoped for custom units).</summary>
public class UnitOfMeasure : TenantEntity
{
    public string Code { get; set; } = default!;
    public string Name { get; set; } = default!;
    public bool IsActive { get; set; } = true;

    public Company Company { get; set; } = default!;
}
