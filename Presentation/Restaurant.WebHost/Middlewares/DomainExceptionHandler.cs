using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Restaurant.Domain.Exceptions;

namespace Restaurant.WebHost.Middlewares;

public class DomainExceptionHandler(ILogger<DomainExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        var (statusCode, title) = exception switch
        {
            KeyNotFoundException => (StatusCodes.Status404NotFound, "Not found"),

            TableNotAvailableException
                or ReservationAlreadyCancelledException
                or InvalidReservationStatusException => (StatusCodes.Status409Conflict, "Business rule violation"),

            DbUpdateException => (StatusCodes.Status409Conflict, "Data conflict"),

            ArgumentNullValueException
                or InvalidBookingHoursException
                or InvalidGuestsCountException
                or InvalidReservationTimeException
                or ReservationOutsideTableBookingHoursException
                or TableSeatsExceededException
                or FormatException => (StatusCodes.Status400BadRequest, "Invalid data"),

            _ => (0, string.Empty)
        };

        if (statusCode == 0)
            return false;

        logger.LogInformation("Request failed with {StatusCode}: {Message}", statusCode, exception.Message);

        var problem = new ProblemDetails
        {
            Status = statusCode,
            Title = title,
            Detail = exception.Message,
            Instance = httpContext.Request.Path
        };

        httpContext.Response.StatusCode = statusCode;
        await httpContext.Response.WriteAsJsonAsync(
            problem,
            options: null,
            contentType: "application/problem+json",
            cancellationToken);

        return true;
    }
}
