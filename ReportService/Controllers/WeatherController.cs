using Microsoft.AspNetCore.Mvc;
using ReportService.Services;

namespace ReportService.Controllers;

[ApiController]
[Route("api/weather")]
//klasa obslugujaca poboeranie pogody i komunikacje z zewnetrznym api 
public class WeatherController : ControllerBase
{
    // coś co pobiera pogode, bo controller tego nie robi sam
    private readonly WeatherService _weatherService;
    //ASP.NET automatycznie przekazuje gotowy WeatherService
    public WeatherController(WeatherService weatherService)
    {
        _weatherService = weatherService;
    }

    [HttpGet]
    public async Task<IActionResult> GetWeather()
    {
        //weatherService robi zapytanie do OpenWeather API
        var data = await _weatherService.GetWeather("Krakow");

        if (data == null)// jesli api nie dziala to zwraca blad
            return BadRequest("Weather error");

        return Ok(data);
    }
}