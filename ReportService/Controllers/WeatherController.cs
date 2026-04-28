using Microsoft.AspNetCore.Mvc;
using ReportService.Services;

namespace ReportService.Controllers;

[ApiController]
[Route("api/weather")]
//klasa obslugujaca pogode
public class WeatherController : ControllerBase
{
    // coś co pobiera pogode, bo controller tego nie robi sam
    private readonly WeatherService _weatherService;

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