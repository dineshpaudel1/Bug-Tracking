using Microsoft.AspNetCore.Identity;

namespace BugTrackingSystem.Core.Entities;

public class ApplicationUser : IdentityUser
{
    public string? FullName { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    public ICollection<Bug> ReportedBugs { get; set; } = new List<Bug>();
    public ICollection<Bug> AssignedBugs { get; set; } = new List<Bug>();
    public ICollection<BugComment> Comments { get; set; } = new List<BugComment>();
}
