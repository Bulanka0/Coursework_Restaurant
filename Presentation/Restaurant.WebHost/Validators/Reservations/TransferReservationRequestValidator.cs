using FluentValidation;
using Restaurant.WebHost.Requests.Reservations;

namespace Restaurant.WebHost.Validators.Reservations;

public class TransferReservationRequestValidator : AbstractValidator<TransferReservationRequest>
{
    public TransferReservationRequestValidator()
    {
        RuleFor(request => request.NewTableId)
            .GreaterThan(0).WithMessage("NewTableId должен быть больше нуля.");

        RuleFor(request => request.NewStartTime)
            .Must(startTime => startTime > DateTime.UtcNow)
            .WithMessage("Новое время начала должно быть в будущем.");

        RuleFor(request => request.NewEndTime)
            .GreaterThan(request => request.NewStartTime)
            .WithMessage("Новое время окончания должно быть позже времени начала.");

        RuleFor(request => request.NewGuestsCount)
            .GreaterThan(0).WithMessage("Количество гостей должно быть больше нуля.");
    }
}
