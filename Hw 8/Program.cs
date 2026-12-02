
using System;
using System.Net.Http;
using System.Text.Json;

Console.WriteLine("GLOBAL WEATHER OBSERVER");
Console.WriteLine();

HttpClient client = new HttpClient();

while (true)
{
    Console.Write("Enter City Name (or 'exit'): ");
    string city = Console.ReadLine();

    if (city.ToLower() == "exit")
    {
        break;
    }

    Console.Write("Enter Latitude and Longitude (e.g., 40.71 -74.01): ");
    string[] coordinates = Console.ReadLine().Split(' ');

    double lat = Convert.ToDouble(coordinates[0]);
    double lon = Convert.ToDouble(coordinates[1]);

    string url = $"https://api.open-meteo.com/v1/forecast?latitude={lat}&longitude={lon}&current=temperature_2m,apparent_temperature,relative_humidity_2m,wind_speed_10m,weather_code";

    string response = await client.GetStringAsync(url);

    WeatherData weather = JsonSerializer.Deserialize<WeatherData>(response);

    double tempC = weather.current.temperature_2m;
    double feelsLikeC = weather.current.apparent_temperature;
    int humidity = weather.current.relative_humidity_2m;
    double windKmh = weather.current.wind_speed_10m;
    int weatherCode = weather.current.weather_code;

    // Convert Celsius to Fahrenheit
    double tempF = (tempC * 1.8) + 32;
    double feelsLikeF = (feelsLikeC * 1.8) + 32;

    // Convert km/h to mph
    double windMph = windKmh * 0.621371;

    // Determine weather condition
    string condition;

    if (weatherCode == 0)
    {
        condition = "Clear Sky";
    }
    else if (weatherCode >= 1 && weatherCode <= 3)
    {
        condition = "Partly Cloudy";
    }
    else if (weatherCode >= 51 && weatherCode <= 65)
    {
        condition = "Rain";
    }
    else if (weatherCode >= 71 && weatherCode <= 77)
    {
        condition = "Snow";
    }
    else
    {
        condition = "Cloudy";
    }

    // Display weather report
    Console.WriteLine($"--- Report for {city.ToUpper()} ---");
    Console.WriteLine($"Condition:   {condition}");
    Console.WriteLine($"Actual Temp: {tempC:F1}°C / {tempF:F1}°F");
    Console.WriteLine($"Feels Like:  {feelsLikeC:F1}°C / {feelsLikeF:F1}°F");
    Console.WriteLine($"Humidity:    {humidity}%");
    Console.WriteLine($"Wind Speed:  {windKmh:F1} km/h / {windMph:F1} mph");
    Console.WriteLine("--------------------------------");
    Console.WriteLine();
}

public class WeatherData
{
    public CurrentWeather current { get; set; }
}

public class CurrentWeather
{
    public double temperature_2m { get; set; }
    public double apparent_temperature { get; set; }
    public int relative_humidity_2m { get; set; }
    public double wind_speed_10m { get; set; }
    public int weather_code { get; set; }
}
