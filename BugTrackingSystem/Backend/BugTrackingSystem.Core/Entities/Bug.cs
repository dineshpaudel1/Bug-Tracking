using BugTrackingSystem.Core.Enums;

namespace BugTrackingSystem.Core.Entities;

public class Bug
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string ReproductionSteps { get; set; } = string.Empty;
    public BugSeverity Severity { get; set; }
    public BugStatus Status { get; set; } = BugStatus.Open;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    public DateTime? ResolvedAt { get; set; }

    // Foreign Keys
    public string ReportedById { get; set; } = string.Empty;
    public string? AssignedToId { get; set; }

    // Navigation Properties
    public ApplicationUser ReportedBy { get; set; } = null!;
    public ApplicationUser? AssignedTo { get; set; }
    public ICollection<BugAttachment> Attachments { get; set; } = new List<BugAttachment>();
    public ICollection<BugComment> Comments { get; set; } = new List<BugComment>();
}
