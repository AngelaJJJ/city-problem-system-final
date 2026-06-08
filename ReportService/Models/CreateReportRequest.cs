namespace ReportService.Models;
using System.ComponentModel.DataAnnotations;
public class CreateReportRequest
{
    [Required]
    [MaxLength(100)]
    public string Title { get; set; }

    [Required]
    [MaxLength(700)]
    public string Description { get; set; }

    [Required]
    [MaxLength(100)]
    public string Location { get; set; } = string.Empty;
}