using BugTrackingSystem.Core.Enums;

namespace BugTrackingSystem.Core.DTOs.Bug;

public class BugDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string ReproductionSteps { get; set; } = string.Empty;
    public BugSeverity Severity { get; set; }
    public BugStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public DateTime? ResolvedAt { get; set; }
    public string ReportedBy { get; set; } = string.Empty;
    public string ReportedByEmail { get; set; } = string.Empty;
    public string? AssignedTo { get; set; }
    public string? AssignedToEmail { get; set; }
    public List<BugAttachmentDto> Attachments { get; set; } = new();
}
