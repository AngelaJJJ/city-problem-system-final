using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ReportService.Data;
using ReportService.Models;

namespace ReportService.Controllers;

//pobiera komentarze przypisane do konkretnego zgłoszenia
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
    // metoda pobierania komentarzy dla konkretnego zgloszenia
    [HttpGet]
    public async Task<IActionResult> GetComments(int reportId)
    {
        var comments = await _context.Comments// bierzemy tabelę kom
            .Where(c => c.ReportId == reportId)//wybieramy komentarze do tego zgloszenia
            .OrderBy(c => c.CreatedAt)//sortowanie od najstarszego
            .ToListAsync();//pobieramy dane z bazy

        return Ok(comments);//wysylamy na front
    }
    
    // metoda dodawania komentarzy
    //przyjmuje ID zgłoszenia, przyjmuje komentarz z body requestu.
    [HttpPost]
    public async Task<IActionResult> AddComment(int reportId, [FromBody] Comment request)
    {
        if (string.IsNullOrWhiteSpace(request.Content))
            return BadRequest("Komentarz nie może być pusty.");
        // czy zgloszenie istnieje
        var report = await _context.Reports.FindAsync(reportId);

        if (report == null)
            return NotFound("Zgłoszenie nie istnieje.");

        if (request.Content.Length > 300)
            return BadRequest("Komentarz może mieć max 300 znaków");

        var userEmail = User.Identity?.Name ?? "unknown";// bierzemy email z tokena

        var comment = new Comment // tworzymy nowy komenatrz
        {
            ReportId = reportId,//powiązanie komentarza ze zgłoszeniem
            Content = request.Content,//tresc
            CreatedBy = userEmail//autor pobrany z tokena
        };
        // zapisujemy do bazy
        _context.Comments.Add(comment);
        await _context.SaveChangesAsync();

        return Ok(comment);
    }
}