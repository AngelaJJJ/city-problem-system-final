using Microsoft.AspNetCore.Mvc;
using ReportService.Services;

namespace ReportService.Controllers;

[ApiController]
[Route("api/weather")]
public class WeatherController : ControllerBase
{
    private readonly WeatherService _weather;

    public WeatherController(WeatherService weather)
    {
        _weather = weather;
    }

    [HttpGet]
    public async Task<IActionResult> GetWeather(string city = "Warsaw")
    {
        var data = await _weather.GetWeather(city);

        return Ok(data);
    }
}