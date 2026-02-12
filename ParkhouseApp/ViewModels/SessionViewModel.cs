using System.Windows.Input;
using ParkhouseApp.Models;
using ParkhouseApp.Services;

namespace ParkhouseApp.ViewModels;

public class SessionViewModel : BaseViewModel
{
    private readonly IParkingService parkingService;

    private ParkingSession? activeField;
    public ParkingSession? active
    {
        get => activeField;
        private set
        {
            if (!set(ref activeField, value)) return;
            onPropertyChanged(nameof(hasActive));
            onPropertyChanged(nameof(spotText));
            onPropertyChanged(nameof(startText));
            (stopCommand as Command)?.ChangeCanExecute();
        }
    }

    public bool hasActive => active != null;
    public string spotText => active == null ? "-" : $"Spot: {active.spotId}";
    public string startText => active == null ? "-" : $"Start: {active.startTime:dd.MM.yyyy HH:mm}";

    public ICommand refreshCommand { get; }
    public ICommand stopCommand { get; }

    public SessionViewModel(IParkingService parkingService)
    {
        this.parkingService = parkingService;
        refreshCommand = new Command(refresh);
        stopCommand = new Command(stop, () => hasActive);
        refresh();
    }

    public void refresh() => active = parkingService.getActiveSession();

    private void stop()
    {
        parkingService.stopSession();
        refresh();
    }
}
