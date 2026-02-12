using ParkhouseApp.ViewModels;

namespace ParkhouseApp.Views;

public partial class HistoryPage : ContentPage
{
    private readonly HistoryViewModel vm;

    public HistoryPage(HistoryViewModel vm)
    {
        InitializeComponent();
        this.vm = vm;
        BindingContext = vm;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        try { vm.refresh(); }
        catch (Exception ex) { await DisplayAlert("Error", ex.Message, "OK"); }
    }
}
