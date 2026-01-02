namespace BugTrackingSystem.Core.Entities;

public class BugAttachment
{
    public int Id { get; set; }
    public string FileName { get; set; } = string.Empty;
    public string FilePath { get; set; } = string.Empty;
    public string ContentType { get; set; } = string.Empty;
    public long FileSize { get; set; }
    public DateTime UploadedAt { get; set; } = DateTime.UtcNow;

    // Foreign Key
    public int BugId { get; set; }

    // Navigation Property
    public Bug Bug { get; set; } = null!;
}
