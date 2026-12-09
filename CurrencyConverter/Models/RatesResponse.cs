
namespace CurrencyConverter.Models;

public class RatesResponse
{
    public DateTime RequestedDate { get; set; }

    public DateTime ActualDate { get; set; }

    public bool IsFallback { get; set; }

    public List<Currency> Currencies { get; set; } = new();
}
