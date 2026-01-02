using Microsoft.AspNetCore.Http;

namespace BugTrackingSystem.Core.Interfaces;

public interface IFileService
{
    Task<(string FilePath, string FileName)> SaveFileAsync(IFormFile file, string folder);
    Task DeleteFileAsync(string filePath);
    bool IsValidFileType(IFormFile file);
}
