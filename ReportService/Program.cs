using Microsoft.EntityFrameworkCore;
using ReportService.Data;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using ReportService.Services;
using System.Threading.RateLimiting;
using Microsoft.Extensions.FileProviders;


// tworzymy aplikacje
var builder = WebApplication.CreateBuilder(args);
// uzywamy kontrolerow
builder.Services.AddControllers();
//pozwala frontendowi łączyć się z backendem
builder.Services.AddCors(options =>
{
    options.AddPolicy("frontend", policy =>
    {
        policy.WithOrigins("http://localhost:5173")
              .AllowAnyHeader()// naglowki
              .AllowAnyMethod() // get/put/post/delete
              .AllowCredentials();// przesylanie tokenow
    });
});
// dodaje swager ui
// mozna testowac api w przegladarce
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
//rejestrujemy WeatherService
builder.Services.AddHttpClient<WeatherService>();

// konfigurujemy baze
builder.Services.AddDbContext<AppDbContext>(options => // postgresql, bierze dane z appsetting.json
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));
// ustawiamy logowanie przez token
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
.AddJwtBearer(options =>// konfigurujemy jak token ma byc sprawdzany
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,//kto wydal token
        ValidateAudience = true,// dla kogo token
        ValidateLifetime = true,// czy token nie wygasl
        ValidateIssuerSigningKey = true,//sprawdza podpis

        ValidIssuer = builder.Configuration["Jwt:Issuer"],// kto wystawia token
        ValidAudience = builder.Configuration["Jwt:Audience"],//dla kogo

        IssuerSigningKey = new SymmetricSecurityKey(// klucz do podpisywania tokena, musi byc dlugi
            Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"])
        )
    };
});
// budujemy aplikacje
var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler(errorApp =>
    {
        errorApp.Run(async context =>
        {
            context.Response.StatusCode = 500;

            await context.Response.WriteAsync(
                "Wystąpił błąd systemu. Spróbuj ponownie później.");
        });
    });
}

app.UseCors("frontend");

app.UseSwagger();
//wlaczamy ui do testow
app.UseSwaggerUI();
// najpierw sprawdzamy token
app.UseAuthentication();
// potem role
app.UseAuthorization();
//pozwala frontendowi pobierać zdjęcia
app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(
        Path.Combine(Directory.GetCurrentDirectory(), "uploads")),
    RequestPath = "/uploads"
});

app.MapControllers();

app.Run();