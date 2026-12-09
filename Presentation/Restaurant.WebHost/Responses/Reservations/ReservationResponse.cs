namespace Restaurant.WebHost.Responses.Reservations;

public record class ReservationResponse(
    Guid Id,
    Guid ClientId,
    int TableId,
    DateTime StartTime,
    DateTime EndTime,
    int GuestsCount,
    string Status);
