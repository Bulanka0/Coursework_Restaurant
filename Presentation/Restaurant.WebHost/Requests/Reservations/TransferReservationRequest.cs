namespace Restaurant.WebHost.Requests.Reservations;

public record class TransferReservationRequest(
    int NewTableId,
    DateTime NewStartTime,
    DateTime NewEndTime,
    int NewGuestsCount);
