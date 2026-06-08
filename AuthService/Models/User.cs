namespace AuthService.Models;
using Microsoft.EntityFrameworkCore;

[Index(nameof(Email), IsUnique = true)]
public class User
{
    public int Id { get; set; }

    public string Email { get; set; }

    public string PasswordHash { get; set; }

    public string Role { get; set; }

    public DateTime CreatedAt { get; set; }
    // ograniczenie prób logowania   
    public int FailedLoginAttempts { get; set; } = 0;
    //czas zakończenia blokady konta
    public DateTime? LockoutEnd { get; set; }
    public bool IsEmailConfirmed { get; set; } = false;
    // token do aktywacji konta
    public string? EmailVerificationToken { get; set; }
    // licznik wczesniejszych blokad konta
    public int LockoutCount { get; set; } = 0;
   
}