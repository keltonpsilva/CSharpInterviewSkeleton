using FluentValidation;
using SEKEN.Billing.Contracts.Requests;

namespace SEKEN.Billing.Validators;

public class GetBillRequestValidator : AbstractValidator<GetBillRequest>
{
    public GetBillRequestValidator()
    {
        RuleFor(x => x.CustomerId).GreaterThan(0);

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
