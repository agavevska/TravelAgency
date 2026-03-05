using System.Net.Http;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using TravelAgency.Domain.DTO;
using TravelAgency.Service.Interface;

public class WeatherService : IWeatherService
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _config;
    private readonly ILogger<WeatherService> _logger;

    public WeatherService(HttpClient httpClient,
                          IConfiguration config,
                          ILogger<WeatherService> logger)
    {
        _httpClient = httpClient;
        _config = config;
        _logger = logger;
    }

    public async Task<WeatherInfo> GetWeatherForCityAsync(string cityName)
    {
        var apiKey = _config["WeatherApi:ApiKey"];
        var url =
            $"https://api.openweathermap.org/data/2.5/weather?q={cityName}&appid={apiKey}&units=metric&lang=mk";

        var response = await _httpClient.GetAsync(url);

        if (!response.IsSuccessStatusCode)
        {
            _logger.LogWarning("Weather API error: {StatusCode}", response.StatusCode);
            return null;
        }

        var json = await response.Content.ReadAsStringAsync();

        var weather = JsonSerializer.Deserialize<OpenWeatherResponse>(
            json,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

        if (weather == null || weather.Weather == null || weather.Weather.Length == 0)
            return null;

        return new WeatherInfo
        {
            City = cityName,
            Temperature = $"{weather.Main.Temp:F0}°C",
            Condition = TransformCondition(weather.Weather[0].Description),
            IconUrl = $"https://openweathermap.org/img/wn/{weather.Weather [0].Icon}@2x.png"
        };
    }

    private string TransformCondition(string apiDescription)
    {
        var desc = apiDescription.ToLower();
        if (desc.Contains("clear")) return "Sunny ☀️";
        if (desc.Contains("cloud")) return "Cloudy ☁️";
        if (desc.Contains("rain")) return "Rainy 🌧️";
        if (desc.Contains("snow")) return "Snow ❄️";
        return apiDescription;
    }

    private class OpenWeatherResponse
    {
        public MainInfo Main { get; set; }
        public WeatherItem[] Weather { get; set; }
    }

    private class MainInfo
    {
        public double Temp { get; set; }
    }

    private class WeatherItem
    {
        public string Description { get; set; }
        public string Icon { get; set; }
    }
}
