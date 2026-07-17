using Ems.Domain.Common;
using Ems.Domain.Entities.Core;
using Ems.Domain.Enums;

namespace Ems.Domain.Entities.Warehouse;

/// <summary>Physical or logical warehouse belonging to a factory/company.</summary>
public class Warehouse : TenantEntity
{
    public string Code { get; set; } = default!;
    public string Name { get; set; } = default!;
    public WarehouseType Type { get; set; } = WarehouseType.General;
    public long? FactoryId { get; set; }
    public long? LocationId { get; set; }
    public long? ManagerEmployeeId { get; set; }
    public bool IsActive { get; set; } = true;

    public Company Company { get; set; } = default!;
    public Factory? Factory { get; set; }
    public Location? Location { get; set; }
    public Employee? ManagerEmployee { get; set; }

    public ICollection<WarehouseZone> Zones { get; set; } = new List<WarehouseZone>();
}

/// <summary>A zone/area within a warehouse.</summary>
public class WarehouseZone : TenantEntity
{
    public long WarehouseId { get; set; }
    public string Code { get; set; } = default!;
    public string Name { get; set; } = default!;
    public bool IsActive { get; set; } = true;

    public Company Company { get; set; } = default!;
    public Warehouse Warehouse { get; set; } = default!;
    public ICollection<Shelf> Shelves { get; set; } = new List<Shelf>();
}

/// <summary>A shelf/rack within a zone.</summary>
public class Shelf : TenantEntity
{
    public long WarehouseZoneId { get; set; }
    public string Code { get; set; } = default!;
    public string Name { get; set; } = default!;
    public bool IsActive { get; set; } = true;

    public Company Company { get; set; } = default!;
    public WarehouseZone WarehouseZone { get; set; } = default!;
    public ICollection<BinLocation> Bins { get; set; } = new List<BinLocation>();
}

/// <summary>The smallest storage unit; stock is held at bin granularity.</summary>
public class BinLocation : TenantEntity
{
    public long ShelfId { get; set; }
    public string Code { get; set; } = default!;
    public string Name { get; set; } = default!;
    public string? Barcode { get; set; }
    public bool IsActive { get; set; } = true;

    public Company Company { get; set; } = default!;
    public Shelf Shelf { get; set; } = default!;
}
