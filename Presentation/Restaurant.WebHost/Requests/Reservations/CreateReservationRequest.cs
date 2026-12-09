namespace Restaurant.WebHost.Requests.Reservations;

public record class CreateReservationRequest(
    Guid ClientId,
    int TableId,
    DateTime StartTime,
    DateTime EndTime,
    int GuestsCount);
