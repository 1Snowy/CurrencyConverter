using CurrencyConverter.Services;
using CurrencyConverter.ViewModels;

namespace CurrencyConverter;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();

        builder.UseMauiApp<App>();

        var handler = new HttpClientHandler
        {
            UseProxy = false
        };

        builder.Services.AddSingleton(new HttpClient(handler)
        {
            BaseAddress = new Uri("http://localhost:5000/"),
            Timeout = TimeSpan.FromSeconds(20)
        });

        builder.Services.AddSingleton<ICurrencyService, CurrencyService>();

        builder.Services.AddTransient<CurrencyConverterViewModel>();

        builder.Services.AddTransient<MainPage>();

        return builder.Build();
    }
}