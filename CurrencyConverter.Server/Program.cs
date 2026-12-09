using CurrencyConverter.Server.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddMemoryCache();

builder.Services.AddHttpClient<CurrencyRateService>(client =>
{
    client.BaseAddress = new Uri("https://cbr-xml-daily.ru");
    client.Timeout = TimeSpan.FromSeconds(20);
})
.ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler
{
    UseProxy = false
});

var app = builder.Build();

app.MapGet("/", () =>
{
    return Results.Ok("Currency Converter Server is running");
});

app.MapGet("/api/rates", async (
    DateTime? date,
    CurrencyRateService service,
    CancellationToken token) =>
{
    DateTime selectedDate = (date ?? DateTime.Today).Date;

    if (selectedDate > DateTime.Today)
    {
        return Results.BadRequest(
            "Нельзя выбрать будущую дату");
    }

    var result = await service.GetRatesAsync(
        selectedDate, token);

    if (result == null)
    {
        return Results.NotFound(
            "Курсы за последние 30 дней не найдены");
    }

    return Results.Ok(result);
});

app.Run();