using AuthService.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
// tworzenie buildera aplikacji (start konfiguracji)
var builder = WebApplication.CreateBuilder(args);
//dodanie kontrolerów (API)
builder.Services.AddControllers();

//Swagger – dokumentacja API (do testów)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// PostgreSQL
//konfiguracja PostgreSQL
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// JWT
//konfiguracja autoryzacji JWT
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        // sprawdzamy czy issuer (kto wystawił token) jest poprawny
        ValidateIssuer = true,
        // sprawdzamy czy audience (dla kogo token) jest poprawny
        ValidateAudience = true,
        //sprawdzamy czy token nie wygasł
        ValidateLifetime = true,
        //sprawdzamy podpis tokena (czy nie został zmieniony)
        ValidateIssuerSigningKey = true,
       //wartości z appsettings.json
        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidAudience = builder.Configuration["Jwt:Audience"],
        //klucz do weryfikacji podpisu JWT
        IssuerSigningKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"] ?? "")
        )
    };
});
//pozwalamy frontendowi (React) łączyć się z backendem
builder.Services.AddCors(options =>
{
    options.AddPolicy("frontend",
        policy =>
        {
            policy.WithOrigins("http://localhost:5173")// adres frontendu
                  .AllowAnyHeader()// pozwala na dowolne nagłówki (np. Authorization)
                  .AllowAnyMethod();// pozwala na GET, POST, PUT, DELETE itd.
        });
});
// budujemy aplikację
var app = builder.Build();
app.UseCors("frontend");
// Swagger UI (testowanie API w przeglądarce)
app.UseSwagger();
app.UseSwaggerUI();
//przekierowanie HTTP → HTTPS
app.UseHttpsRedirection();
//uwierzytelnianie (sprawdza token)
app.UseAuthentication();
// autoryzacja (sprawdza role)
app.UseAuthorization();
//mapowanie endpointów (kontrolery)
app.MapControllers();

app.Run();