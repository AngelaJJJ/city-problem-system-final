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
    private readonly AppDbContext _context;//dostęp do bazy
    // gotowy obiekt bazy danych
    public CommentsController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> GetComments(int reportId)
    {
        var comments = await _context.Comments// bierzemy tabelę kom
            .Where(c => c.ReportId == reportId)//wybieramy komentarze do tego zgloszenia
            .OrderBy(c => c.CreatedAt)//sortowanie od najstarszego
            .ToListAsync();//pobieramy dane z bazy

        return Ok(comments);//wysylamy na front
    }

    [HttpPost]
    public async Task<IActionResult> AddComment(int reportId, [FromBody] Comment request)
    {
        if (string.IsNullOrWhiteSpace(request.Content))
            return BadRequest("Komentarz nie może być pusty.");

        var report = await _context.Reports.FindAsync(reportId);

        if (report == null)
            return NotFound("Zgłoszenie nie istnieje.");

        if (request.Content.Length > 300)
            return BadRequest("Komentarz może mieć max 300 znaków");

        var userEmail = User.Identity?.Name ?? "unknown";// bierzemy email z tokena

        var comment = new Comment // tworzymy nowy komenatrz
        {
            ReportId = reportId,
            Content = request.Content,
            CreatedBy = userEmail
        };
        // zapisujemy do bazy
        _context.Comments.Add(comment);
        await _context.SaveChangesAsync();

        return Ok(comment);
    }
}