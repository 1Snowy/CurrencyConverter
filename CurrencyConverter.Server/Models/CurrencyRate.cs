
namespace CurrencyConverter.Server.Models;

public class CurrencyRate
{
    public string Code { get; set; } = "";
    public string Name { get; set; } = "";
    public decimal Rate { get; set; }
}

public class RatesResponse
{
    public DateTime RequestedDate { get; set; }
    public DateTime ActualDate { get; set; }
    public bool IsFallback { get; set; }

    public List<CurrencyRate> Currencies { get; set; } = new();
}
