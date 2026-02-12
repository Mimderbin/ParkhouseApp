using ParkhouseApp.ViewModels;

namespace ParkhouseApp.Views;

public partial class SessionPage : ContentPage
{
    private readonly SessionViewModel vm;

    public SessionPage(SessionViewModel vm)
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
