using FluentValidation;
using Restaurant.WebHost.Requests.Reservations;

namespace Restaurant.WebHost.Validators.Reservations;

public class CreateReservationRequestValidator : AbstractValidator<CreateReservationRequest>
{
    public CreateReservationRequestValidator()
    {
        RuleFor(request => request.ClientId)
            .NotEmpty().WithMessage("ClientId обязателен.");

        RuleFor(request => request.TableId)
            .GreaterThan(0).WithMessage("TableId должен быть больше нуля.");

        RuleFor(request => request.StartTime)
            .Must(startTime => startTime > DateTime.UtcNow)
            .WithMessage("Время начала должно быть в будущем.");

        RuleFor(request => request.EndTime)
            .GreaterThan(request => request.StartTime)
            .WithMessage("Время окончания должно быть позже времени начала.");

        RuleFor(request => request.GuestsCount)
            .GreaterThan(0).WithMessage("Количество гостей должно быть больше нуля.");
    }
}
