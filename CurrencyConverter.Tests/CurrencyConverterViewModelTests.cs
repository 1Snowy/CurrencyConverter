
using CurrencyConverter.Models;
using CurrencyConverter.Services;
using CurrencyConverter.ViewModels;
using Moq;
using Xunit;

namespace CurrencyConverter.Tests;

public class CurrencyConverterViewModelTests
{
    private Mock<ICurrencyService> CreateMock(bool fallback = false)
    {
        var mock = new Mock<ICurrencyService>();

        mock.Setup(x => x.GetRatesAsync(It.IsAny<DateTime>()))
            .ReturnsAsync((DateTime date) => new RatesResponse
            {
                RequestedDate = date,
                ActualDate = fallback ? date.AddDays(-1) : date,
                IsFallback = fallback,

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
            });

        return mock;
    }

    [Fact]
    public async Task LoadRates_SelectsDefaultCurrencies()
    {
        var mock = CreateMock();
        var vm = new CurrencyConverterViewModel(mock.Object);

        await vm.LoadRatesAsync();

        Assert.Equal("USD", vm.SelectedFrom?.Code);
        Assert.Equal("RUB", vm.SelectedTo?.Code);

        mock.Verify(x => x.GetRatesAsync(It.IsAny<DateTime>()), Times.Once);
    }

    [Fact]
    public async Task ConvertFrom_ConvertsUsdToRub()
    {
        var mock = CreateMock();
        var vm = new CurrencyConverterViewModel(mock.Object);

        await vm.LoadRatesAsync();

        vm.AmountFrom = "2";

        Assert.Equal("180", vm.AmountTo);
    }

    [Fact]
    public async Task ConvertTo_ConvertsRubToUsd()
    {
        var mock = CreateMock();
        var vm = new CurrencyConverterViewModel(mock.Object);

        await vm.LoadRatesAsync();

        vm.AmountTo = "180";

        Assert.Equal("2", vm.AmountFrom);
    }

    [Fact]
    public async Task LoadRates_ShowsFallbackDate()
    {
        var mock = CreateMock(true);
        var vm = new CurrencyConverterViewModel(mock.Object);

        await vm.LoadRatesAsync();

        Assert.Contains("Используется курс от", vm.DateMessage);
    }
}
