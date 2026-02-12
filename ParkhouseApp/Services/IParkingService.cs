using ParkhouseApp.Models;

namespace ParkhouseApp.Services;

public interface IParkingService
{
    IReadOnlyList<ParkingSpot> getSpots();
    ParkingSession? getActiveSession();
    IReadOnlyList<ParkingSession> getHistory();
    void startSession(int spotId);
    void stopSession();
}
