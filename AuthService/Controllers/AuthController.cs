using AuthService.Data;//dostep do bazy dnaych
using AuthService.Models;// modele danych (User, LoginRequest, RegisterRequest)
using Microsoft.AspNetCore.Mvc;// kontrolery API
using System.IdentityModel.Tokens.Jwt;// obsługa tokenów JWT
using System.Security.Claims;//dane użytkownika (claims)
using Microsoft.IdentityModel.Tokens;//
using System.Text;//kodowanie
using Microsoft.AspNetCore.Authorization;//autoryzacja
using System.Net;
using System.Net.Mail;
using AuthService.Services;


namespace AuthService.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    // kontekst bazy danych
    private readonly AppDbContext _context;
    //konfiguracja (np. JWT key z appsettings.json)
    private readonly IConfiguration _configuration;
    //konstruktor (Dependency Injection)
    public AuthController(AppDbContext context, IConfiguration configuration)
    {
        _context = context;
        _configuration = configuration;
    }
//TEST
    [HttpGet("test")]
    public IActionResult Test()
    {
        return Ok("Auth service działa!");
    }
//REJESTRACJA
    [HttpPost("register")]
    public IActionResult Register(RegisterRequest request)
    {
        //walidacja czy pola nie są puste lub czy nie zawierają tylko spacji
        if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Password))
            return BadRequest("Email i hasło są wymagane.");
        //minimalna długość hasła
        if (request.Password.Length < 8)
            return BadRequest("Password too short");
        //prosta walidacja emaila
        if (!request.Email.Contains("@"))
            return BadRequest("Niepoprawny email");
        
        //generowanie unikalnego tokena do potwierdzenia emaila
        var token = Guid.NewGuid().ToString();
        //  normalizacja emaila (usuwa spacje, zamienia litery na małe)
        var email = request.Email.Trim().ToLower();
        // pobieramy użytkownika z bazy, odszyfr emaila z bazy i porownanie go z wpisanym w rejestracji
        var exists = _context.Users
            .ToList()
            .Any(u =>
                EncryptionService.Decrypt(u.Email)
                    .ToLower() == email);

        if (exists)
            return BadRequest("Email already exists");
       // hashowanie hasla
        var passwordHash = BCrypt.Net.BCrypt.HashPassword(request.Password);
        //tworzymy nowego użytkownika
        var user = new User
        {
            Email = EncryptionService.Encrypt(email),
            PasswordHash = passwordHash,
            Role = "Citizen",
            CreatedAt = DateTime.UtcNow,
            IsEmailConfirmed = false,
            EmailVerificationToken = token
        };
        
       //zapis do bazy
        _context.Users.Add(user);
        _context.SaveChanges();
        // tworzenie linku aktywacyjnego zawierajacego token
        var link = $"http://localhost:5041/api/auth/verify?token={token}";

        //  konfig maila smtp 
        var smtp = new SmtpClient("smtp.gmail.com", 587)
        {
            Credentials = new NetworkCredential("problemy599@gmail.com", "uglx hyhk dyda usnh"),
            EnableSsl = true
        };

        var mail = new MailMessage
        {
            From = new MailAddress("cityproblem.app@gmail.com"),
            Subject = "Potwierdzenie konta",
            Body = $"Kliknij link aby potwierdzić konto: {link}",
            IsBodyHtml = false
        };

        //dodanie odbiorcy wiadomosci
        mail.To.Add(email);

        smtp.Send(mail);

        return Ok("User registered");
    }
// LOGOWANIE
    [HttpPost("login")]
    public IActionResult Login(LoginRequest request)
    {
        try
        {
        // normalizacja emaila
        var email = request.Email.Trim().ToLower();

        // szukamy użytkownika
        var users = _context.Users.ToList();
        // szukamy pierwszego z listy
        var user = users.FirstOrDefault(u =>
            EncryptionService.Decrypt(u.Email)
                .ToLower() == email);
        
        // jeśli nie istnieje (nie zdradzamy szczegółów)
        if (user == null)
            return Unauthorized("Invalid email or password");
        if (user.Role == "Admin" || user.Role == "Clerk")
        {
            user.IsEmailConfirmed = true;
        }
        // czy uzytkownik potwierdzil email
        if (!user.IsEmailConfirmed)
            return Unauthorized("Confirm your email first");

        // sprawdzamy blokadę konta
        if (user.LockoutEnd != null && user.LockoutEnd > DateTime.UtcNow)
            return BadRequest("Account temporarily locked. Try again later.");

        // sprawdzamy hasło
        if (!BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
        {
            user.FailedLoginAttempts++;

           if (user.FailedLoginAttempts >= 3)
            {
                user.LockoutCount++;

                var lockMinutes = user.LockoutCount switch
                {
                    1 => 5,
                    2 => 15,
                    3 => 60,
                    _ => 1440 // 24h
                };

                user.LockoutEnd = DateTime.UtcNow.AddMinutes(lockMinutes);
                
                user.FailedLoginAttempts = 0;
            }

            _context.SaveChanges();
        
            return Unauthorized("Invalid email or password");
        }

        // poprawne logowanie → reset
        user.FailedLoginAttempts = 0;
        user.LockoutEnd = null;

        _context.SaveChanges();

        // tworzymy dane użytkownika do tokena (claims)
        var claims = new[]
        {
            //dodanie emaila do tokena jwt
            new Claim(
                ClaimTypes.Name,
                EncryptionService.Decrypt(user.Email)
            ),
            //dodanie roli do tokena
            new Claim(ClaimTypes.Role, user.Role)
        };

        // klucz podpisu JWT
        var key = new SymmetricSecurityKey(
            // pobranie klucza z appsetting.json
            Encoding.UTF8.GetBytes(_configuration["Jwt:Key"])
        );
        //Ustawienie algorytmu podpisywania JWT:
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        // tworzymy token
        var token = new JwtSecurityToken(
            //kto wysyla token
            issuer: _configuration["Jwt:Issuer"],
            //dla kogo token jest przeznaczony
            audience: _configuration["Jwt:Audience"],
            //dodanie danych użytkownika do tokena
            claims: claims,
            //token wazny przez godzinę
            expires: DateTime.UtcNow.AddHours(1),
            //podpisanie tokena kluczem krypt
            signingCredentials: creds
        );

        var jwt = new JwtSecurityTokenHandler().WriteToken(token);

        return Ok(new { token = jwt });
        }
    catch (Exception ex)
    {
    return StatusCode(503, ex.Message);
    }
}
    
    //AKTUALNY USER
    [Authorize]
    [HttpGet("me")]
    public IActionResult Me()
    {
        //pobieramy email z tokena
        var email = User.Identity?.Name;
        //pobieramy rolę z tokena
        var role = User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value;
        //zwracamy dane uzytkownika
        return Ok(new
        {
            email = email,
            role = role
        });
    }
    //weryfikacja emaila
    [HttpGet("verify")]
    public IActionResult VerifyEmail(string token)
    {
        var user = _context.Users
            .FirstOrDefault(u => u.EmailVerificationToken == token);

        if (user == null)
            return BadRequest("Invalid token");

        user.IsEmailConfirmed = true;
        //usuniecie tokena aktywacyjnego po uzyciu
        user.EmailVerificationToken = null;

        _context.SaveChanges();

        return Ok("Email confirmed");
    }
}