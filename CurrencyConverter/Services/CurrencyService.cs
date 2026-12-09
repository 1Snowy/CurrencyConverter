
using System.Net.Http.Json;
using CurrencyConverter.Models;

namespace CurrencyConverter.Services;

public class CurrencyService : ICurrencyService
{
    private readonly HttpClient _http;

    public CurrencyService(HttpClient http)
    {
        _http = http;
    }

    public async Task<RatesResponse> GetRatesAsync(DateTime date)
    {
        string url = $"api/rates?date={date:yyyy-MM-dd}";

        var result = await _http.GetFromJsonAsync<RatesResponse>(url);

        if (result == null)
            throw new Exception("Сервер не вернул данные");

        return result;
    }
}
