using BugTrackingSystem.Core.DTOs.Bug;
using BugTrackingSystem.Core.Entities;
using BugTrackingSystem.Core.Enums;
using BugTrackingSystem.Core.Interfaces;
using Microsoft.EntityFrameworkCore;
using BugTrackingSystem.Infrastructure.Data;

namespace BugTrackingSystem.Infrastructure.Services;

public class BugService : IBugService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ApplicationDbContext _context;

    public BugService(IUnitOfWork unitOfWork, ApplicationDbContext context)
    {
        _unitOfWork = unitOfWork;
        _context = context;
    }

    public async Task<BugDto> CreateBugAsync(CreateBugDto createBugDto, string userId)
    {
        var bug = new Bug
        {
            Title = createBugDto.Title,
            Description = createBugDto.Description,
            ReproductionSteps = createBugDto.ReproductionSteps,
            Severity = createBugDto.Severity,
            Status = BugStatus.Open,
            ReportedById = userId,
            CreatedAt = DateTime.UtcNow
        };

        await _unitOfWork.Bugs.AddAsync(bug);
        await _unitOfWork.SaveChangesAsync();

        return await GetBugByIdAsync(bug.Id);
    }

    public async Task<BugDto> GetBugByIdAsync(int id)
    {
        var bug = await _context.Bugs
            .Include(b => b.ReportedBy)
            .Include(b => b.AssignedTo)
            .Include(b => b.Attachments)
            .FirstOrDefaultAsync(b => b.Id == id);

        if (bug == null)
        {
            throw new KeyNotFoundException($"Bug with ID {id} not found");
        }

        return MapToBugDto(bug);
    }

    public async Task<IEnumerable<BugDto>> GetAllBugsAsync()
    {
        var bugs = await _context.Bugs
            .Include(b => b.ReportedBy)
            .Include(b => b.AssignedTo)
            .Include(b => b.Attachments)
            .OrderByDescending(b => b.CreatedAt)
            .ToListAsync();

        return bugs.Select(MapToBugDto);
    }

    public async Task<IEnumerable<BugDto>> GetMyReportedBugsAsync(string userId)
    {
        var bugs = await _context.Bugs
            .Include(b => b.ReportedBy)
            .Include(b => b.AssignedTo)
            .Include(b => b.Attachments)
            .Where(b => b.ReportedById == userId)
            .OrderByDescending(b => b.CreatedAt)
            .ToListAsync();

        return bugs.Select(MapToBugDto);
    }

    public async Task<IEnumerable<BugDto>> GetMyAssignedBugsAsync(string userId)
    {
        var bugs = await _context.Bugs
            .Include(b => b.ReportedBy)
            .Include(b => b.AssignedTo)
            .Include(b => b.Attachments)
            .Where(b => b.AssignedToId == userId)
            .OrderByDescending(b => b.CreatedAt)
            .ToListAsync();

        return bugs.Select(MapToBugDto);
    }

    public async Task<IEnumerable<BugDto>> GetUnassignedBugsAsync()
    {
        var bugs = await _context.Bugs
            .Include(b => b.ReportedBy)
            .Include(b => b.Attachments)
            .Where(b => b.AssignedToId == null)
            .OrderByDescending(b => b.CreatedAt)
            .ToListAsync();

        return bugs.Select(MapToBugDto);
    }

    public async Task<IEnumerable<BugDto>> SearchBugsAsync(string searchTerm)
    {
        var bugs = await _context.Bugs
            .Include(b => b.ReportedBy)
            .Include(b => b.AssignedTo)
            .Include(b => b.Attachments)
            .Where(b => b.AssignedToId == null && (
                b.Title.Contains(searchTerm) ||
                b.Description.Contains(searchTerm) ||
                b.ReproductionSteps.Contains(searchTerm)
            ))
            .OrderByDescending(b => b.CreatedAt)
            .ToListAsync();

        return bugs.Select(MapToBugDto);
    }

    public async Task<BugDto> AssignBugAsync(int bugId, string developerId)
    {
        var bug = await _context.Bugs.FindAsync(bugId);
        if (bug == null)
        {
            throw new KeyNotFoundException($"Bug with ID {bugId} not found");
        }

        if (bug.AssignedToId != null)
        {
            throw new InvalidOperationException("Bug is already assigned");
        }

        bug.AssignedToId = developerId;
        bug.UpdatedAt = DateTime.UtcNow;

        _unitOfWork.Bugs.Update(bug);
        await _unitOfWork.SaveChangesAsync();

        return await GetBugByIdAsync(bugId);
    }

    public async Task<BugDto> UpdateBugStatusAsync(int bugId, BugStatus status, string userId)
    {
        var bug = await _context.Bugs.FindAsync(bugId);
        if (bug == null)
        {
            throw new KeyNotFoundException($"Bug with ID {bugId} not found");
        }

        if (bug.AssignedToId != userId)
        {
            throw new UnauthorizedAccessException("You can only update the status of bugs assigned to you");
        }

        bug.Status = status;
        bug.UpdatedAt = DateTime.UtcNow;

        if (status == BugStatus.Resolved || status == BugStatus.Closed)
        {
            bug.ResolvedAt = DateTime.UtcNow;
        }

        _unitOfWork.Bugs.Update(bug);
        await _unitOfWork.SaveChangesAsync();

        return await GetBugByIdAsync(bugId);
    }

    public async Task AddAttachmentAsync(int bugId, string fileName, string filePath, string contentType, long fileSize)
    {
        var bug = await _context.Bugs.FindAsync(bugId);
        if (bug == null)
        {
            throw new KeyNotFoundException($"Bug with ID {bugId} not found");
        }

        var attachment = new BugAttachment
        {
            BugId = bugId,
            FileName = fileName,
            FilePath = filePath,
            ContentType = contentType,
            FileSize = fileSize,
            UploadedAt = DateTime.UtcNow
        };

        await _unitOfWork.BugAttachments.AddAsync(attachment);
        await _unitOfWork.SaveChangesAsync();
    }

    private BugDto MapToBugDto(Bug bug)
    {
        return new BugDto
        {
            Id = bug.Id,
            Title = bug.Title,
            Description = bug.Description,
            ReproductionSteps = bug.ReproductionSteps,
            Severity = bug.Severity,
            Status = bug.Status,
            CreatedAt = bug.CreatedAt,
            UpdatedAt = bug.UpdatedAt,
            ResolvedAt = bug.ResolvedAt,
            ReportedBy = bug.ReportedBy?.FullName ?? bug.ReportedBy?.Email ?? "Unknown",
            ReportedByEmail = bug.ReportedBy?.Email ?? "Unknown",
            AssignedTo = bug.AssignedTo?.FullName ?? bug.AssignedTo?.Email,
            AssignedToEmail = bug.AssignedTo?.Email,
            Attachments = bug.Attachments?.Select(a => new BugAttachmentDto
            {
                Id = a.Id,
                FileName = a.FileName,
                FilePath = a.FilePath,
                ContentType = a.ContentType,
                FileSize = a.FileSize,
                UploadedAt = a.UploadedAt
            }).ToList() ?? new List<BugAttachmentDto>()
        };
    }
}
