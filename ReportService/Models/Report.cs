using System.ComponentModel.DataAnnotations;

namespace ReportService.Models;

public class Report
{
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string Title { get; set; }

    [Required]
    [StringLength(700)]
    public string Description { get; set; }

    public string? CreatedBy { get; set; }

    public string? Status { get; set; }

    public DateTime CreatedAt { get; set; }
   
    public string? PhotoUrl { get; set; }
    [Required]
    [MaxLength(100)] 
    public string Location { get; set; } = string.Empty;
    
}