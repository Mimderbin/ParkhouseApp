using System.Collections.ObjectModel;
using System.Windows.Input;
using ParkhouseApp.Models;
using ParkhouseApp.Services;

namespace ParkhouseApp.ViewModels;

public class HistoryViewModel : BaseViewModel
{
    private readonly IParkingService parkingService;

    public ObservableCollection<ParkingSession> sessions { get; } = new();

    public ICommand refreshCommand { get; }

    public HistoryViewModel(IParkingService parkingService)
    {
        this.parkingService = parkingService;
        refreshCommand = new Command(refresh);
        refresh();
    }

    public void refresh()
    {
        sessions.Clear();
        foreach (var s in parkingService.getHistory())
            sessions.Add(s);
    }
}
