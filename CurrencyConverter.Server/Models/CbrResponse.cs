
using System.Text.Json.Serialization;

namespace CurrencyConverter.Server.Models;

public class CbrResponse
{
    [JsonPropertyName("Date")]
    public DateTime Date { get; set; }

    [JsonPropertyName("Valute")]
    public Dictionary<string, CbrCurrency> Valute { get; set; } = new();
}

public class CbrCurrency
{
    [JsonPropertyName("CharCode")]
    public string CharCode { get; set; } = "";

    [JsonPropertyName("Name")]
    public string Name { get; set; } = "";

    [JsonPropertyName("Nominal")]
    public decimal Nominal { get; set; }

    [JsonPropertyName("Value")]
    public decimal Value { get; set; }
}
