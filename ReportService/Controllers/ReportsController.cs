using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ReportService.Data;
using ReportService.Models;
using Microsoft.AspNetCore.RateLimiting;

namespace ReportService.Controllers;

[ApiController]
[Route("api/reports")]

public class ReportsController : ControllerBase
{
    private readonly AppDbContext _context;

    public ReportsController(AppDbContext context)
    {
        _context = context;
    }

    // 1️⃣ CREATE REPORT (Citizen)
    [Authorize(Roles = "Citizen")]
    [HttpPost]
    public IActionResult CreateReport([FromBody] CreateReportRequest request)
    {
        var email = User.Identity?.Name;

        var report = new Report
        {
            Title = request.Title,
            Description = request.Description,
            CreatedBy = email,
            Status = "Open",
            CreatedAt = DateTime.UtcNow
        };

        _context.Reports.Add(report);
        _context.SaveChanges();

        return Ok(report);
    }

    // 2️⃣ GET MY REPORTS (Citizen)
    [Authorize(Roles = "Citizen")]
    [HttpGet("my")]
    public IActionResult GetMyReports()
    {
        var email = User.Identity?.Name;

        var reports = _context.Reports
            .Where(r => r.CreatedBy == email)
            .ToList();

        return Ok(reports);
    }

    // 3️⃣ GET ALL REPORTS (Clerk + Admin)
    [Authorize(Roles = "Clerk,Admin")]
    [HttpGet]
    public IActionResult GetAllReports()
    {
        var reports = _context.Reports.OrderByDescending(r => r.Id).ToList();

        return Ok(reports);
    }

    // 4️⃣ UPDATE STATUS (Clerk + Admin)
    [Authorize(Roles = "Clerk,Admin")]
    [HttpPut("{id}/status")]
    public IActionResult UpdateStatus(int id, [FromBody] string status)
    {
        var report = _context.Reports.FirstOrDefault(r => r.Id == id);

        if (report == null)
            return NotFound();

        report.Status = status;

        _context.SaveChanges();

        return Ok(report);
    }
    [Authorize(Roles = "Citizen")]
    [HttpPost("{id}/photo")]
    public async Task<IActionResult> UploadPhoto(int id, IFormFile file)
    {
        var report = _context.Reports.FirstOrDefault(r => r.Id == id);

         if (report == null)
        return NotFound("Report not found");

        if (file == null || file.Length == 0)
            return BadRequest("File is empty");

        // 🔒 LIMIT ROZMIARU (5 MB)
        const long maxFileSize = 5 * 1024 * 1024;

        if (file.Length > maxFileSize)
            return BadRequest("File size exceeds 5MB");

        

        if (!IsValidImage(file))
            return BadRequest("Invalid image file");

        // 🔒 BEZPIECZNA NAZWA PLIKU
        var fileExtension = Path.GetExtension(file.FileName);
        var safeFileName = $"{Guid.NewGuid()}{fileExtension}";

        var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "uploads");

        if (!Directory.Exists(uploadsFolder))
            Directory.CreateDirectory(uploadsFolder);

        var filePath = Path.Combine(uploadsFolder, safeFileName);

        using (var stream = new FileStream(filePath, FileMode.Create))
        {
            await file.CopyToAsync(stream);
        }

        // zapis ścieżki w bazie
        report.PhotoUrl = $"/uploads/{safeFileName}";

        await _context.SaveChangesAsync();

        return Ok(report);
    }
    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteReport(int id)
    {
        var report = await _context.Reports.FindAsync(id);

        if (report == null)
            return NotFound();

        _context.Reports.Remove(report);
        await _context.SaveChangesAsync();

        return NoContent();
    }
    private bool IsValidImage(IFormFile file)
    {
        var signatures = new Dictionary<string, List<byte[]>>
        {
            { "image/jpeg", new List<byte[]>
                {
                    new byte[] { 0xFF, 0xD8, 0xFF }
                }
            },
            { "image/png", new List<byte[]>
                {
                    new byte[] { 0x89, 0x50, 0x4E, 0x47 }
                }
            }
        };

        using var reader = new BinaryReader(file.OpenReadStream());

        var headerBytes = reader.ReadBytes(4);

        foreach (var format in signatures)
        {
            foreach (var signature in format.Value)
            {
                if (headerBytes.Take(signature.Length).SequenceEqual(signature))
                    return true;
            }
        }

        return false;
    }
}