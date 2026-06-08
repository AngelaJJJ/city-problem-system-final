using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ReportService.Data;
using ReportService.Models;
using Microsoft.AspNetCore.RateLimiting;

namespace ReportService.Controllers;

[ApiController]
[Route("api/reports")]
//klasa obslugujaca zgloszenie
public class ReportsController : ControllerBase
{
    // obiekt komunikujacy sie z baza danych
    private readonly AppDbContext _context;
    // przekazanie gotowego kontekstu bazy
    public ReportsController(AppDbContext context)
    {
        _context = context;
    }

    //  tworzenie zgłoszenia (Citizen)
    [Authorize(Roles = "Citizen")]
    [HttpPost]
    //fornt wysyla dane, ktore trafiaja do request
    public IActionResult CreateReport([FromBody] CreateReportRequest request)
    {
        if (!ModelState.IsValid)   // czy dane są poprawne
            return BadRequest(ModelState);

        var email = User.Identity?.Name;//pobieramy email z tokena

        var report = new Report // nowe zgloszenie
        {
            Title = request.Title,
            Description = request.Description,
            Location = request.Location, 
            CreatedBy = email,
            Status = "Unread",
            CreatedAt = DateTime.UtcNow
        };
        //zapis do bazy
        _context.Reports.Add(report);
        _context.SaveChanges();

        return Ok(report);
    }

    //  GET MY REPORTS (Citizen)
    [Authorize(Roles = "Citizen")]
    [HttpGet("my")]
    public IActionResult GetMyReports()
    {
        var email = User.Identity?.Name;// pobiera kto jest zalogowany

        var reports = _context.Reports
            .Where(r => r.CreatedBy == email) // tylko moje zgloszenia
            .ToList();//pobierz z bazy

        return Ok(reports);// wyslij na front
    }

    //  GET ALL REPORTS (Clerk + Admin)
    [Authorize(Roles = "Clerk,Admin")]
    [HttpGet]
    public IActionResult GetAllReports()
    {
        // najnowsze zgloszenia pierwsze 
        var reports = _context.Reports.OrderByDescending(r => r.Id).ToList();//najnowsze od góry

        return Ok(reports);
    }

    //  zmiana statusu (Clerk + Admin)
    [Authorize(Roles = "Clerk,Admin")]
    [HttpPut("{id}/status")]
    public IActionResult UpdateStatus(int id, [FromBody] string status)
    {
        var report = _context.Reports.FirstOrDefault(r => r.Id == id);//znajdz zgloszenie

        if (report == null) // jak nie istnieje to zwroc blad
            return NotFound();

        report.Status = status;//zmiana statusu

        _context.SaveChanges();

        return Ok(report);
    }
    
    //upload zdjecia
    [Authorize(Roles = "Citizen")]
    [HttpPost("{id}/photo")]
    //przyjmowanie pliku wysalnego z frontendu
    public async Task<IActionResult> UploadPhoto(int id, IFormFile file)
    {
        var report = _context.Reports.FirstOrDefault(r => r.Id == id);// szukamy zgloszenia o danym id

         if (report == null) // czy zgloszenie istnieje
        return NotFound("Report not found");

        if (file == null || file.Length == 0)// czy plik zostal wyslany i czy pusty
            return BadRequest("File is empty");

        // LIMIT ROZMIARU (5 MB)
        const long maxFileSize = 5 * 1024 * 1024;

        if (file.Length > maxFileSize)// blokuj jak za duzy plik
            return BadRequest("File size exceeds 5MB");

        

        if (!IsValidImage(file))// sprawdza czy to na pewno obraz
            return BadRequest("Invalid image file");

        // BEZPIECZNA NAZWA PLIKU
        var fileExtension = Path.GetExtension(file.FileName);// pobierz rozszerzenie
        var safeFileName = $"{Guid.NewGuid()}{fileExtension}";//generuj bezpieczna nazwę

        var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "uploads");//tworzymy ścieżke

        if (!Directory.Exists(uploadsFolder))
            Directory.CreateDirectory(uploadsFolder);//utworz folder jak nie istnieje

        var filePath = Path.Combine(uploadsFolder, safeFileName);//pelna sciezka do pliku

        using (var stream = new FileStream(filePath, FileMode.Create))//otwieramy plik do zapisu
        {
            await file.CopyToAsync(stream);//zapisz plik na dysku
        }

        // zapis ścieżki w bazie
        report.PhotoUrl = $"/uploads/{safeFileName}";

        await _context.SaveChangesAsync();

        return Ok(report);
    }
    //usuwanie zgloszenia
    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteReport(int id)
    {
        var report = await _context.Reports.FindAsync(id);//szukamy zgloszenia w bazie

        if (report == null)//jak nie ma to blad
            return NotFound();

        _context.Reports.Remove(report);//usuwamy
       //zapisujemy zmiany w bazie
        await _context.SaveChangesAsync();

        return NoContent();
    }

    //metoda sprawdzajaca typ pliku
    private bool IsValidImage(IFormFile file)
    {
        //tworzy liste poprawnych formatow
        var signatures = new Dictionary<string, List<byte[]>>
        {
            //dodajemy wzorce
            { "image/jpeg", new List<byte[]>
                {
                    new byte[] { 0xFF, 0xD8, 0xFF }//pierwsze bajty pliku jpg
                }
            },
            { "image/png", new List<byte[]>
                {
                    new byte[] { 0x89, 0x50, 0x4E, 0x47 }
                }
            }
        };
        //otwieramy plik jako dane binarne
        using var reader = new BinaryReader(file.OpenReadStream());

        var headerBytes = reader.ReadBytes(4);//bierzemy pierwsze 4 bajty

        foreach (var format in signatures)//sprawdzamy kazdy format (jpg,png)
        {
            foreach (var signature in format.Value)//sprawdzamy kazdy wzorzec
            {
                if (headerBytes.Take(signature.Length).SequenceEqual(signature))
                    return true;// czy poczatek pliku to wzorzec
            }
        }

        return false;
    }
}