using Ems.Domain.Common;
using Ems.Domain.Entities.Core;
using Ems.Domain.Enums;

namespace Ems.Domain.Entities.Metadata;

// NOTE: Phase 1 delivers the TABLE SHAPES for the dynamic platform only. No runtime engine
// is implemented yet. Warehouse screens consume these later by resolving a DynamicForm for a
// given entity type, rendering its DynamicFields (with DynamicValidation rules) as extra
// inputs, and persisting values without schema changes.

/// <summary>A registered module (module registry) — lets new modules plug in without code changes to existing ones.</summary>
public class ModuleRegistry : BaseEntity
{
    public string Code { get; set; } = default!;
    public string Name { get; set; } = default!;
    public string? Description { get; set; }
    public bool IsEnabled { get; set; } = true;
    public int DisplayOrder { get; set; }
}

/// <summary>Definition of a dynamic form bound to a target entity type.</summary>
public class DynamicForm : TenantEntity
{
    public string Code { get; set; } = default!;
    public string Name { get; set; } = default!;
    public string TargetEntityType { get; set; } = default!;
    public string? ModuleCode { get; set; }
    public bool IsActive { get; set; } = true;

    public Company Company { get; set; } = default!;
    public ICollection<DynamicField> Fields { get; set; } = new List<DynamicField>();
}

public class DynamicField : TenantEntity
{
    public long DynamicFormId { get; set; }
    public string Code { get; set; } = default!;
    public string Label { get; set; } = default!;
    public DynamicFieldType FieldType { get; set; }
    public bool IsRequired { get; set; }
    public int DisplayOrder { get; set; }
    public string? DefaultValue { get; set; }
    /// <summary>JSON options for dropdown/multiselect/reference fields.</summary>
    public string? OptionsJson { get; set; }

    public Company Company { get; set; } = default!;
    public DynamicForm DynamicForm { get; set; } = default!;
    public ICollection<DynamicValidation> Validations { get; set; } = new List<DynamicValidation>();
}

public class DynamicValidation : TenantEntity
{
    public long DynamicFieldId { get; set; }
    public string RuleType { get; set; } = default!; // e.g. "Regex", "Range", "MaxLength"
    public string? RuleValue { get; set; }
    public string? ErrorMessage { get; set; }

    public Company Company { get; set; } = default!;
    public DynamicField DynamicField { get; set; } = default!;
}

public class DynamicWorkflow : TenantEntity
{
    public string Code { get; set; } = default!;
    public string Name { get; set; } = default!;
    public string TargetEntityType { get; set; } = default!;
    public string? DefinitionJson { get; set; }
    public bool IsActive { get; set; } = true;

    public Company Company { get; set; } = default!;
}

public class DynamicApproval : TenantEntity
{
    public long DynamicWorkflowId { get; set; }
    public int StepOrder { get; set; }
    public string StepName { get; set; } = default!;
    public string? ApproverRule { get; set; } // e.g. role code / manager chain
    public bool IsParallel { get; set; }

    public Company Company { get; set; } = default!;
    public DynamicWorkflow DynamicWorkflow { get; set; } = default!;
}

public class DynamicService : TenantEntity
{
    public string Code { get; set; } = default!;
    public string Name { get; set; } = default!;
    public string? EndpointTemplate { get; set; }
    public string? ConfigJson { get; set; }
    public bool IsActive { get; set; } = true;

    public Company Company { get; set; } = default!;
}

public class DynamicMenu : TenantEntity
{
    public string Code { get; set; } = default!;
    public string Label { get; set; } = default!;
    public string? Icon { get; set; }
    public string? Url { get; set; }
    public long? ParentMenuId { get; set; }
    public int DisplayOrder { get; set; }
    public string? RequiredPermissionCode { get; set; }
    public bool IsActive { get; set; } = true;

    public Company Company { get; set; } = default!;
    public DynamicMenu? ParentMenu { get; set; }
}

public class DynamicConfiguration : TenantEntity
{
    public string Key { get; set; } = default!;
    public string? Value { get; set; }
    public string? Category { get; set; }
    public string? Description { get; set; }

    public Company Company { get; set; } = default!;
}
