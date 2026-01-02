using System.Security.Claims;
using BugTrackingSystem.Core.DTOs.Bug;
using BugTrackingSystem.Core.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BugTrackingSystem.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class BugsController : ControllerBase
{
    private readonly IBugService _bugService;
    private readonly IFileService _fileService;
    private readonly ILogger<BugsController> _logger;

    public BugsController(IBugService bugService, IFileService fileService, ILogger<BugsController> logger)
    {
        _bugService = bugService;
        _fileService = fileService;
        _logger = logger;
    }

    private string GetUserId()
    {
        return User.FindFirstValue(ClaimTypes.NameIdentifier)!;
    }

    [HttpPost]
    [Authorize(Roles = "User,Developer")]
    public async Task<ActionResult<BugDto>> CreateBug([FromBody] CreateBugDto createBugDto)
    {
        _logger.LogInformation("Creating new bug: {Title}", createBugDto.Title);
        var bug = await _bugService.CreateBugAsync(createBugDto, GetUserId());
        return CreatedAtAction(nameof(GetBug), new { id = bug.Id }, bug);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<BugDto>> GetBug(int id)
    {
        var bug = await _bugService.GetBugByIdAsync(id);
        return Ok(bug);
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<BugDto>>> GetAllBugs()
    {
        var bugs = await _bugService.GetAllBugsAsync();
        return Ok(bugs);
    }

    [HttpGet("my-reported")]
    [Authorize(Roles = "User,Developer")]
    public async Task<ActionResult<IEnumerable<BugDto>>> GetMyReportedBugs()
    {
        var bugs = await _bugService.GetMyReportedBugsAsync(GetUserId());
        return Ok(bugs);
    }

    [HttpGet("my-assigned")]
    [Authorize(Roles = "Developer")]
    public async Task<ActionResult<IEnumerable<BugDto>>> GetMyAssignedBugs()
    {
        var bugs = await _bugService.GetMyAssignedBugsAsync(GetUserId());
        return Ok(bugs);
    }

    [HttpGet("unassigned")]
    [Authorize(Roles = "Developer")]
    public async Task<ActionResult<IEnumerable<BugDto>>> GetUnassignedBugs()
    {
        var bugs = await _bugService.GetUnassignedBugsAsync();
        return Ok(bugs);
    }

    [HttpGet("search")]
    [Authorize(Roles = "Developer")]
    public async Task<ActionResult<IEnumerable<BugDto>>> SearchBugs([FromQuery] string searchTerm)
    {
        if (string.IsNullOrWhiteSpace(searchTerm))
        {
            return BadRequest("Search term is required");
        }

        var bugs = await _bugService.SearchBugsAsync(searchTerm);
        return Ok(bugs);
    }

    [HttpPost("{id}/assign")]
    [Authorize(Roles = "Developer")]
    public async Task<ActionResult<BugDto>> AssignBug(int id)
    {
        _logger.LogInformation("Assigning bug {BugId} to developer", id);
        var bug = await _bugService.AssignBugAsync(id, GetUserId());
        return Ok(bug);
    }

    [HttpPatch("{id}/status")]
    [Authorize(Roles = "Developer")]
    public async Task<ActionResult<BugDto>> UpdateBugStatus(int id, [FromBody] UpdateBugStatusDto updateDto)
    {
        _logger.LogInformation("Updating bug {BugId} status to {Status}", id, updateDto.Status);
        var bug = await _bugService.UpdateBugStatusAsync(id, updateDto.Status, GetUserId());
        return Ok(bug);
    }

    [HttpPost("{id}/attachments")]
    [Authorize(Roles = "User,Developer")]
    public async Task<ActionResult> UploadAttachment(int id, IFormFile file)
    {
        if (file == null || file.Length == 0)
        {
            return BadRequest("File is required");
        }

        _logger.LogInformation("Uploading attachment for bug {BugId}", id);

        var (filePath, fileName) = await _fileService.SaveFileAsync(file, $"bug-{id}");
        await _bugService.AddAttachmentAsync(id, file.FileName, filePath, file.ContentType, file.Length);

        return Ok(new { fileName, message = "File uploaded successfully" });
    }
}
