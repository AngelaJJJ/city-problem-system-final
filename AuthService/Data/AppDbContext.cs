using Microsoft.EntityFrameworkCore;
using AuthService.Models;

namespace AuthService.Data;//przestrzeń nazw dla warstwy danych
// klasa kontekstu bazy danych (główna klasa EF)
public class AppDbContext : DbContext
{
    //konstruktor – przyjmuje konfigurację połączenia z bazą
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)// przekazujemy opcje do klasy bazowej DbContext
    {
    }
    // tabela Users w bazie danych
     // DbSet<User> = reprezentacja tabeli User
    public DbSet<User> Users { get; set; }
}