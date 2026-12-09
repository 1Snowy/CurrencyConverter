
namespace CurrencyConverter.Models;

public class Currency
{
    public string Code { get; set; } = "";
    public string Name { get; set; } = "";
    public decimal Rate { get; set; }

    public string DisplayName => $"{Code} — {Name}";
}
