using System.Net.Http.Json;

namespace ReportService.Services;

public class WeatherService
{
    private readonly HttpClient _httpClient;

    public WeatherService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<object?> GetWeather(string city)
    {
        var url = $"https://api.openweathermap.org/data/2.5/weather?q={city}&appid=API_KEY&units=metric";

        return await _httpClient.GetFromJsonAsync<object>(url);
    }
}