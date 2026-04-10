using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ReportService.Data;
using ReportService.Models;

namespace ReportService.Controllers;

[ApiController]
[Route("api/reports/{reportId}/comments")]
[Authorize]
public class CommentsController : ControllerBase
{
    private readonly AppDbContext _context;

    public CommentsController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> GetComments(int reportId)
    {
        var comments = await _context.Comments
            .Where(c => c.ReportId == reportId)
            .OrderBy(c => c.CreatedAt)
            .ToListAsync();

        return Ok(comments);
    }

    [HttpPost]
    public async Task<IActionResult> AddComment(int reportId, [FromBody] Comment request)
    {
        if (string.IsNullOrWhiteSpace(request.Content))
            return BadRequest("Komentarz nie może być pusty.");

        var report = await _context.Reports.FindAsync(reportId);

        if (report == null)
            return NotFound("Zgłoszenie nie istnieje.");

        var userEmail = User.Identity?.Name ?? "unknown";

        var comment = new Comment
        {
            ReportId = reportId,
            Content = request.Content,
            CreatedBy = userEmail
        };

        _context.Comments.Add(comment);
        await _context.SaveChangesAsync();

        return Ok(comment);
    }
}