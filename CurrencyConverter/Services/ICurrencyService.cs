
using CurrencyConverter.Models;

namespace CurrencyConverter.Services;

public interface ICurrencyService
{
    Task<RatesResponse> GetRatesAsync(DateTime date);
}
