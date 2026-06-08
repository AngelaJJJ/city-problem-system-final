using Microsoft.AspNetCore.Authorization;//autoryzacja (role, JWT)
using Microsoft.AspNetCore.Mvc;// kontrolery API
using Microsoft.EntityFrameworkCore;//operacje na bazie danych
using AuthService.Data;// kontekst bazy danych
using AuthService.Services;
namespace AuthService.Controllers;

[ApiController]
[Route("api/admin/users")]//endpoint
[Authorize(Roles = "Admin")]//tylko admin ma dostęp
public class AdminController : ControllerBase
{ 
    //prywatne pole do obsługi bazy danych
    private readonly AppDbContext _context;
   //wstrzyknięcie kontekstu bazy danych (Dependency Injection)
    public AdminController(AppDbContext context)
    {
        _context = context;// przypisanie kontekstu do pola
    }
    // POBIERANIE UŻYTKOWNIKÓW 
    [HttpGet]
    public async Task<IActionResult> GetUsers()
    {
        //pobieramy użytkowników z bazy (bez hasła!)
        var users = await _context.Users
            .Select(u => new
            {
                u.Id,
                u.Email,
                u.Role,
                u.CreatedAt// data utworzenia konta
            })
            .ToListAsync();//zamiana na listę (asynchronicznie)
       //zwracamy listę użytkowników
        return Ok(users);
    }
   //ZMIANA ROLI
    [HttpPut("{id}/role")]
    public async Task<IActionResult> ChangeRole(int id, [FromBody] string role)
    {
        //lista dozwolonych ról (whitelist)
        var allowedRoles = new[] { "Citizen", "Clerk", "Admin" };
       //walidacja roli czy poprawna
        if (!allowedRoles.Contains(role))
            return BadRequest("Nieprawidłowa rola.");
       //szukamy użytkownika w bazie po id
        var user = await _context.Users.FindAsync(id);
       //jeśli nie istnieje - 404
        if (user == null)
            return NotFound();
        var currentUserEmail = User.Identity?.Name;
        

        //  blokujemy zmianę własnej roli

        if (
            EncryptionService.Decrypt(user.Email)
            == currentUserEmail
        )
        {
            return BadRequest(
                "Nie możesz zmienić swojej roli."
            );
        }

       //zmieniamy rolę użytkownika
        user.Role = role;
        //zapis do bazy
        await _context.SaveChangesAsync();
       //zwracamy zmodyfikowanego użytkownika
        return Ok(user);
    }
}