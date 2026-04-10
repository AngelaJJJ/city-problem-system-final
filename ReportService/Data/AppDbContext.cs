using Microsoft.EntityFrameworkCore;
using ReportService.Models;

namespace ReportService.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Report> Reports { get; set; }
    public DbSet<Comment> Comments { get; set; }
}