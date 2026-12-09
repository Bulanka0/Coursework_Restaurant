namespace Restaurant.WebHost.Responses.Tables;

public record class TableResponse(
    int Id,
    int Number,
    int Seats,
    bool IsAvailable,
    TimeSpan BookableFrom,
    TimeSpan BookableTo);
