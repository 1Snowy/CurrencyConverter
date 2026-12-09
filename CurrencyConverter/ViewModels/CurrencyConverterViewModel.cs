
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.CompilerServices;
using CurrencyConverter.Models;
using CurrencyConverter.Services;

namespace CurrencyConverter.ViewModels;

public class CurrencyConverterViewModel : INotifyPropertyChanged
{
    private readonly ICurrencyService _service;

    private bool _updating;

    private string _amountFrom = "1";
    private string _amountTo = "";

    private Currency? _selectedFrom;
    private Currency? _selectedTo;

    private DateTime _selectedDate = DateTime.Today;

    private string _dateMessage = "";
    private string _errorMessage = "";

    public event PropertyChangedEventHandler? PropertyChanged;

    public ObservableCollection<Currency> Currencies { get; } = new();

    public string AmountFrom
    {
        get => _amountFrom;
        set
        {
            if (Set(ref _amountFrom, value))
                ConvertFrom();
        }
    }

    public string AmountTo
    {
        get => _amountTo;
        set
        {
            if (Set(ref _amountTo, value))
                ConvertTo();
        }
    }

    public Currency? SelectedFrom
    {
        get => _selectedFrom;
        set
        {
            if (Set(ref _selectedFrom, value))
                ConvertFrom();
        }
    }

    public Currency? SelectedTo
    {
        get => _selectedTo;
        set
        {
            if (Set(ref _selectedTo, value))
                ConvertFrom();
        }
    }

    public DateTime SelectedDate
    {
        get => _selectedDate;
        set => Set(ref _selectedDate, value.Date);
    }

    public string DateMessage
    {
        get => _dateMessage;
        set => Set(ref _dateMessage, value);
    }

    public string ErrorMessage
    {
        get => _errorMessage;
        set => Set(ref _errorMessage, value);
    }

    public CurrencyConverterViewModel(ICurrencyService service)
    {
        _service = service;
    }

    public async Task LoadRatesAsync()
    {
        try
        {
            ErrorMessage = "";

            var result = await _service.GetRatesAsync(SelectedDate);

            Currencies.Clear();

            foreach (var currency in result.Currencies)
                Currencies.Add(currency);

            SelectedFrom = Currencies.FirstOrDefault(x => x.Code == "USD")
                ?? Currencies.FirstOrDefault();

            SelectedTo = Currencies.FirstOrDefault(x => x.Code == "RUB")
                ?? Currencies.FirstOrDefault();

            if (result.IsFallback)
            {
                DateMessage =
                    $"Курс на эту дату не найден. Используется курс от {result.ActualDate:dd.MM.yyyy}.";
            }
            else
            {
                DateMessage =
                    $"Курсы на {result.ActualDate:dd.MM.yyyy}.";
            }

            ConvertFrom();
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Ошибка загрузки курсов: {ex.Message}";
        }
    }

    public void ConvertFrom()
    {
        if (_updating || SelectedFrom == null || SelectedTo == null)
            return;

        if (!TryParse(AmountFrom, out decimal amount))
        {
            SetAmountTo("");
            return;
        }

        decimal result = amount * SelectedFrom.Rate / SelectedTo.Rate;

        SetAmountTo(Format(result));
    }

    public void ConvertTo()
    {
        if (_updating || SelectedFrom == null || SelectedTo == null)
            return;

        if (!TryParse(AmountTo, out decimal amount))
        {
            SetAmountFrom("");
            return;
        }

        decimal result = amount * SelectedTo.Rate / SelectedFrom.Rate;

        SetAmountFrom(Format(result));
    }

    private void SetAmountTo(string value)
    {
        _updating = true;
        AmountTo = value;
        _updating = false;
    }

    private void SetAmountFrom(string value)
    {
        _updating = true;
        AmountFrom = value;
        _updating = false;
    }

    private static bool TryParse(string value, out decimal amount)
    {
        return decimal.TryParse(
                   value,
                   NumberStyles.Number,
                   CultureInfo.CurrentCulture,
                   out amount)
               ||
               decimal.TryParse(
                   value,
                   NumberStyles.Number,
                   CultureInfo.InvariantCulture,
                   out amount);
    }

    private static string Format(decimal value)
    {
        return value.ToString("0.####", CultureInfo.CurrentCulture);
    }

    private bool Set<T>(
        ref T field,
        T value,
        [CallerMemberName] string? name = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value))
            return false;

        field = value;

        PropertyChanged?.Invoke(
            this,
            new PropertyChangedEventArgs(name));

        return true;
    }
}
