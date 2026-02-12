using ParkhouseApp.ViewModels;

namespace ParkhouseApp.Views;

public partial class HomePage : ContentPage
{
    private readonly HomeViewModel vm;

    public HomePage(HomeViewModel vm)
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
