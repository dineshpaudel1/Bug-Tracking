using System.ComponentModel.DataAnnotations;
using BugTrackingSystem.Core.Enums;

namespace BugTrackingSystem.Core.DTOs.Bug;

public class CreateBugDto
{
    [Required]
    [MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required]
    public string Description { get; set; } = string.Empty;

    [Required]
    public string ReproductionSteps { get; set; } = string.Empty;

    [Required]
    public BugSeverity Severity { get; set; }
}
