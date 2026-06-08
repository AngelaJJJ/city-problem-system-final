using System.Text.Json;

namespace ReportService.Services;
// klasa pobierajaca pogode 
public class WeatherService
{
    private readonly HttpClient _httpClient; //obiekt do robienia zapytań HTTP
    private readonly string _apiKey;// przechowuje klucz do api pogodowego
    
    //konstruktor, HttpClient - do requestow, config - ustawienia (np klucz api)
    public WeatherService(HttpClient httpClient, IConfiguration config)
    {
        _httpClient = httpClient;// zapisujemy klienta http
        _apiKey = config["Weather:ApiKey"];//pobieramy klucz z appsettings.json
    }
    // metoda przyjmuje miasto i zwraca dane pogodowe
    public async Task<object> GetWeather(string city)
    {
        // budujemy link do api
        var url = $"https://api.openweathermap.org/data/2.5/weather?q={city}&appid={_apiKey}&units=metric";
        // wysylamy zapytanie do api
        var response = await _httpClient.GetAsync(url);

        if (!response.IsSuccessStatusCode)// jak api nie dziala to zwraca blad
            return null;
        // api zwraca tekst
        var json = await response.Content.ReadAsStringAsync();
        //zamieniamy tekst na obiekt C#(deserializacja)
        return JsonSerializer.Deserialize<object>(json);
    }
}