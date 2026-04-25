using FluentValidation;

namespace CdbCalculator.Application.DTOs.Validators
{
    public class CdbRequestValidator : AbstractValidator<CdbRequest>
    {
        public CdbRequestValidator()
        {
            RuleFor(x => x.InitialValue)
                .GreaterThan(0);

            RuleFor(x => x.Months)
                .GreaterThan(1);
        }
    }
}
