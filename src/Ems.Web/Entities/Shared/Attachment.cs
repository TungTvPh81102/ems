using Ems.Web.Entities;
using Ems.Web.Entities.Core;
using Ems.Web.Enums;

namespace Ems.Web.Entities.Shared;

/// <summary>
/// Generic polymorphic attachment usable by any module. The owning record is referenced
/// by (EntityType, EntityId) rather than a hard FK so new modules can attach files without
/// altering this table.
/// </summary>
public class Attachment : TenantEntity
{
    public string EntityType { get; set; } = default!; // e.g. "GoodsReceipt"
    public long EntityId { get; set; }
    public string FileName { get; set; } = default!;
    public string StoredFileName { get; set; } = default!;
    public string ContentType { get; set; } = default!;
    public long FileSizeBytes { get; set; }
    public string StoragePath { get; set; } = default!;
    public string? Description { get; set; }

    public Company Company { get; set; } = default!;
}

/// <summary>
/// Approval STUB only. Phase 1 records approval outcome against any document via
/// (EntityType, EntityId). The full workflow engine (routing, escalation, delegation)
/// is a later module and will consume the DynamicWorkflow/DynamicApproval metadata.
/// </summary>
public class ApprovalRequest : TenantEntity
{
    public string EntityType { get; set; } = default!;
    public long EntityId { get; set; }
    public ApprovalStatus Status { get; set; } = ApprovalStatus.Pending;
    public long? RequestedByEmployeeId { get; set; }
    public long? DecidedByEmployeeId { get; set; }
    public DateTime? DecisionDate { get; set; }
    public string? Comment { get; set; }

    public Company Company { get; set; } = default!;
}
