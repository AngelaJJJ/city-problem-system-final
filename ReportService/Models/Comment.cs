namespace ReportService.Models;

public class Comment
{
    public int Id { get; set; }

    public int ReportId { get; set; }

    public string Content { get; set; } = string.Empty;

    public string CreatedBy { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}