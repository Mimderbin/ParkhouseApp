using System.Collections.ObjectModel;
using System.Windows.Input;
using ParkhouseApp.Models;
using ParkhouseApp.Services;

namespace ParkhouseApp.ViewModels;

public class HomeViewModel : BaseViewModel
{
    private readonly IParkingService parkingService;

    public ObservableCollection<ParkingSpot> spots { get; } = new();

    private ParkingSpot? selectedSpotField;
    public ParkingSpot? selectedSpot
    {
        get => selectedSpotField;
        set
        {
            if (!set(ref selectedSpotField, value)) return;
            onPropertyChanged(nameof(canStart));
            (startCommand as Command)?.ChangeCanExecute();
        }
    }

    public bool canStart =>
        selectedSpot != null &&
        !selectedSpot.isOccupied &&
        parkingService.getActiveSession() == null;

    public ICommand refreshCommand { get; }
    public ICommand startCommand { get; }

    public HomeViewModel(IParkingService parkingService)
    {
        this.parkingService = parkingService;
        refreshCommand = new Command(refresh);
        startCommand = new Command(start, () => canStart);
        refresh();
    }

    public void refresh()
    {
        spots.Clear();
        foreach (var s in parkingService.getSpots())
            spots.Add(s);

        onPropertyChanged(nameof(canStart));
        (startCommand as Command)?.ChangeCanExecute();
    }

    private void start()
    {
        if (selectedSpot == null) return;
        parkingService.startSession(selectedSpot.id);
        refresh();
    }
}
