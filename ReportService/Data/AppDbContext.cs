//komunikacja z baza danych
using Microsoft.EntityFrameworkCore;
using ReportService.Models;

namespace ReportService.Data;

public class AppDbContext : DbContext
{
    //options - zawiera to gdzie jest baza i konfiguracje, base (options) przekazuje to do klasy bazowej
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Report> Reports { get; set; }// tabela Reports
    public DbSet<Comment> Comments { get; set; } // tabela Comments
}