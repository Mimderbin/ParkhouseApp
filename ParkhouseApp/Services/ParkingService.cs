using ParkhouseApp.Models;

namespace ParkhouseApp.Services;

public class ParkingService : IParkingService
{
    private readonly List<ParkingSpot> spots;
    private readonly List<ParkingSession> history;
    private ParkingSession? active;

    private const decimal pricePerMinute = 0.05m;

    public ParkingService()
    {
        spots = Enumerable.Range(1, 20)
            .Select(i => new ParkingSpot { id = i, isOccupied = false })
            .ToList();

        history = new List<ParkingSession>();
    }

    public IReadOnlyList<ParkingSpot> getSpots() => spots;
    public ParkingSession? getActiveSession() => active;
    public IReadOnlyList<ParkingSession> getHistory() => history;

    public void startSession(int spotId)
    {
        if (active != null) throw new InvalidOperationException("Es läuft bereits eine Session.");

        var spot = spots.FirstOrDefault(s => s.id == spotId);
        if (spot == null) throw new InvalidOperationException("Spot existiert nicht.");
        if (spot.isOccupied) throw new InvalidOperationException("Spot ist bereits belegt.");

        spot.isOccupied = true;

        active = new ParkingSession
        {
            spotId = spotId,
            startTime = DateTime.Now
        };
    }

    public void stopSession()
    {
        if (active == null) throw new InvalidOperationException("Keine aktive Session.");

        active.endTime = DateTime.Now;

        var duration = active.endTime.Value - active.startTime;
        if (duration.TotalMinutes < 0) duration = TimeSpan.Zero;

        active.price = Math.Round((decimal)duration.TotalMinutes * pricePerMinute, 2);

        var spot = spots.First(s => s.id == active.spotId);
        spot.isOccupied = false;

        history.Insert(0, active);
        active = null;
    }
}
