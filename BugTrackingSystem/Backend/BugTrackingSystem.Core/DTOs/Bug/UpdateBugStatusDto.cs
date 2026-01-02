using System.ComponentModel.DataAnnotations;
using BugTrackingSystem.Core.Enums;

namespace BugTrackingSystem.Core.DTOs.Bug;

public class UpdateBugStatusDto
{
    [Required]
    public BugStatus Status { get; set; }
}
