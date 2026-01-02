using BugTrackingSystem.Core.DTOs.Bug;
using BugTrackingSystem.Core.Enums;

namespace BugTrackingSystem.Core.Interfaces;

public interface IBugService
{
    Task<BugDto> CreateBugAsync(CreateBugDto createBugDto, string userId);
    Task<BugDto> GetBugByIdAsync(int id);
    Task<IEnumerable<BugDto>> GetAllBugsAsync();
    Task<IEnumerable<BugDto>> GetMyReportedBugsAsync(string userId);
    Task<IEnumerable<BugDto>> GetMyAssignedBugsAsync(string userId);
    Task<IEnumerable<BugDto>> GetUnassignedBugsAsync();
    Task<IEnumerable<BugDto>> SearchBugsAsync(string searchTerm);
    Task<BugDto> AssignBugAsync(int bugId, string developerId);
    Task<BugDto> UpdateBugStatusAsync(int bugId, BugStatus status, string userId);
    Task AddAttachmentAsync(int bugId, string fileName, string filePath, string contentType, long fileSize);
}
