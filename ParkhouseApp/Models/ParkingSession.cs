namespace ParkhouseApp.Models;

public class ParkingSession
{
    public int spotId { get; set; }
    public DateTime startTime { get; set; }
    public DateTime? endTime { get; set; }
    public decimal price { get; set; }
}
