namespace BugTrackingSystem.Core.Entities;

public class BugComment
{
    public int Id { get; set; }
    public string Content { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Foreign Keys
    public int BugId { get; set; }
    public string UserId { get; set; } = string.Empty;

    // Navigation Properties
    public Bug Bug { get; set; } = null!;
    public ApplicationUser User { get; set; } = null!;
}
