
using CurrencyConverter.Server.Models;
using Microsoft.Extensions.Caching.Memory;
using System.Collections.Concurrent;
using System.Globalization;
using System.Net;
using System.Text.Json;

namespace CurrencyConverter.Server.Services;

public class CurrencyRateService
{
    private readonly HttpClient _http;
    private readonly IMemoryCache _cache;

    private static readonly ConcurrentDictionary<DateTime, SemaphoreSlim>
        Locks = new();

    public CurrencyRateService(HttpClient http, IMemoryCache cache)
    {
        _http = http;
        _cache = cache;
    }

    public async Task<RatesResponse?> GetRatesAsync(
        DateTime requestedDate,
        CancellationToken token)
    {
        requestedDate = requestedDate.Date;

        string requestedKey = $"rates:{requestedDate:yyyy-MM-dd}";

        if (_cache.TryGetValue(requestedKey, out RatesResponse? cached)
            && cached != null)
        {
            return CreateResponse(cached, requestedDate);
        }

        var semaphore = Locks.GetOrAdd(
            requestedDate,
            _ => new SemaphoreSlim(1, 1));

        await semaphore.WaitAsync(token);

        try
        {

            if (_cache.TryGetValue(requestedKey, out cached)
                && cached != null)
            {
                return CreateResponse(cached, requestedDate);
            }

            for (int i = 0; i < 30; i++)
            {
                DateTime date = requestedDate.AddDays(-i);

                string key = $"rates:{date:yyyy-MM-dd}";

                if (_cache.TryGetValue(key, out cached)
                    && cached != null)
                {
                    _cache.Set(
                        requestedKey,
                        cached,
                        TimeSpan.FromHours(12));

                    return CreateResponse(cached, requestedDate);
                }

                string url = date == DateTime.Today
                    ? "daily_json.js"
                    : $"archive/{date.ToString("yyyy/MM/dd", CultureInfo.InvariantCulture)}/daily_json.js";


                using var response = await _http.GetAsync(url, token);

                if (response.StatusCode == HttpStatusCode.NotFound)
                    continue;

                response.EnsureSuccessStatusCode();

                string json = await response.Content.ReadAsStringAsync(token);

                CbrResponse? data;

                try
                {
                    data = JsonSerializer.Deserialize<CbrResponse>(json);
                }
                catch (JsonException)
                {
                    continue;
                }

                if (data?.Valute == null || data.Valute.Count == 0)
                    continue;

                var currencies = new List<CurrencyRate>
                {
                    new CurrencyRate
                    {
                        Code = "RUB",
                        Name = "Российский рубль",
                        Rate = 1
                    }
                };

                foreach (var item in data.Valute)
                {
                    var currency = item.Value;

                    if (currency.Nominal <= 0 || currency.Value <= 0)
                        continue;

                    currencies.Add(new CurrencyRate
                    {
                        Code = currency.CharCode,
                        Name = currency.Name,
                        Rate = currency.Value / currency.Nominal
                    });
                }

                var result = new RatesResponse
                {
                    RequestedDate = requestedDate,
                    ActualDate = data.Date.Date,
                    IsFallback = data.Date.Date != requestedDate,
                    Currencies = currencies
                };

                _cache.Set(
                    requestedKey,
                    result,
                    TimeSpan.FromHours(12));

                string actualKey = $"rates:{data.Date:yyyy-MM-dd}";

                _cache.Set(
                    actualKey,
                    result,
                    TimeSpan.FromHours(12));

                return result;
            }

            return null;
        }
        finally
        {
            semaphore.Release();
        }
    }

    private static RatesResponse CreateResponse(
        RatesResponse cached,
        DateTime requestedDate)
    {
        return new RatesResponse
        {
            RequestedDate = requestedDate,
            ActualDate = cached.ActualDate,
            IsFallback = cached.ActualDate != requestedDate,
            Currencies = cached.Currencies
        };
    }
}
