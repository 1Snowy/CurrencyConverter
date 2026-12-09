
using CurrencyConverter.ViewModels;

namespace CurrencyConverter;

public partial class MainPage : ContentPage
{
    private readonly CurrencyConverterViewModel _viewModel;
    private bool _loaded;

    public MainPage(CurrencyConverterViewModel viewModel)
    {
        InitializeComponent();

        _viewModel = viewModel;
        BindingContext = _viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (!_loaded)
        {
            _loaded = true;
            await _viewModel.LoadRatesAsync();
        }
    }

    private async void OnDateSelected(
        object? sender,
        DateChangedEventArgs e)
    {
        _viewModel.SelectedDate = e.NewDate ?? DateTime.Today;

        await _viewModel.LoadRatesAsync();
    }

    private async void OnRefreshClicked(
        object? sender,
        EventArgs e)
    {
        await _viewModel.LoadRatesAsync();
    }
}
