using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace ParkhouseApp.Models;

public class ParkingSpot : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;

    private bool isOccupiedField;
    public bool isOccupied
    {
        get => isOccupiedField;
        set
        {
            if (isOccupiedField == value) return;
            isOccupiedField = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(isOccupied)));
        }
    }

    public int id { get; set; }
}
