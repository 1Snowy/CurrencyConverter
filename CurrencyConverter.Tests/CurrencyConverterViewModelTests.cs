
using CurrencyConverter.Models;
using CurrencyConverter.Services;
using CurrencyConverter.ViewModels;
using Xunit;

namespace CurrencyConverter.Tests;

public class CurrencyConverterViewModelTests
{
    [Fact]
    public async Task LoadRates_SelectsDefaultCurrencies()
    {
        var vm = new CurrencyConverterViewModel(new FakeService());

        await vm.LoadRatesAsync();

        Assert.Equal("USD", vm.SelectedFrom?.Code);
        Assert.Equal("RUB", vm.SelectedTo?.Code);
    }

    [Fact]
    public async Task ConvertFrom_ConvertsUsdToRub()
    {
        var vm = new CurrencyConverterViewModel(new FakeService());

        await vm.LoadRatesAsync();

        vm.AmountFrom = "2";

        Assert.Equal("180", vm.AmountTo);
    }

    [Fact]
    public async Task ConvertTo_ConvertsRubToUsd()
    {
        var vm = new CurrencyConverterViewModel(new FakeService());

        await vm.LoadRatesAsync();

        vm.AmountTo = "180";

        Assert.Equal("2", vm.AmountFrom);
    }

    [Fact]
    public async Task LoadRates_ShowsFallbackDate()
    {
        var vm = new CurrencyConverterViewModel(new FakeService(true));

        await vm.LoadRatesAsync();

        Assert.Contains("Используется курс от", vm.DateMessage);
    }

    private class FakeService : ICurrencyService
    {
        private readonly bool _fallback;

        public FakeService(bool fallback = false)
        {
            _fallback = fallback;
        }

        public Task<RatesResponse> GetRatesAsync(DateTime date)
        {
            var result = new RatesResponse
            {
                RequestedDate = date,
                ActualDate = _fallback
                    ? date.AddDays(-1)
                    : date,

                IsFallback = _fallback,

                Currencies = new List<Currency>
                {
                    new Currency
                    {
                        Code = "RUB",
                        Name = "Российский рубль",
                        Rate = 1
                    },

                    new Currency
                    {
                        Code = "USD",
                        Name = "Доллар США",
                        Rate = 90
                    }
                }
            };

            return Task.FromResult(result);
        }
    }
}
