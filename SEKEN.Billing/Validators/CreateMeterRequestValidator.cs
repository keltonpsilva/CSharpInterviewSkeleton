using FluentValidation;
using SEKEN.Billing.Contracts.Requests;

namespace SEKEN.Billing.Validators;

public class CreateMeterRequestValidator : AbstractValidator<CreateMeterRequest>
{
    public CreateMeterRequestValidator()
    {
        RuleFor(x => x.CustomerId).GreaterThan(0);

        RuleFor(x => x.Amount)
            .GreaterThan(0)
            .WithMessage("Amount must be greater than zero.");

        RuleFor(x => x.StartDate)
            .NotEmpty()
            .WithMessage("Start date is required.");

        RuleFor(x => x.EndDate)
            .NotEmpty()
            .WithMessage("End date is required.")
            .GreaterThan(x => x.StartDate)
            .WithMessage("End date must be after start date.");
    }
}
