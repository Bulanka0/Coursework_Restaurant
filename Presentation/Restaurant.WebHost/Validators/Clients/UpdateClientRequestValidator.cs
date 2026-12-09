using FluentValidation;
using Restaurant.WebHost.Requests.Clients;

namespace Restaurant.WebHost.Validators.Clients;

public class UpdateClientRequestValidator : AbstractValidator<UpdateClientRequest>
{
    public UpdateClientRequestValidator()
    {
        RuleFor(request => request.Name)
            .NotEmpty().WithMessage("Имя обязательно.")
            .Length(2, 100).WithMessage("Имя должно быть от 2 до 100 символов.");

        RuleFor(request => request.Phone)
            .NotEmpty().WithMessage("Телефон обязателен.")
            .Matches(@"^\+?[78]\d{10}$")
            .WithMessage("Телефон должен быть в формате +7XXXXXXXXXX или 8XXXXXXXXXX.");
    }
}
