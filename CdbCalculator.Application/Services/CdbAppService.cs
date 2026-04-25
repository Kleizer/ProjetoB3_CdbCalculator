using CdbCalculator.Application.DTOs;
using CdbCalculator.Application.Interfaces;
using CdbCalculator.Domain.Interfaces;
using FluentValidation;

namespace CdbCalculator.Application.Services
{
    public sealed class CdbAppService : ICdbAppService
    {
        private readonly ICdbCalculationService _calculator;
        private readonly IValidator<CdbRequest> _validator;

        public CdbAppService(ICdbCalculationService calculator, IValidator<CdbRequest> validator)
        {
            _calculator = calculator;
            _validator = validator;
        }

        public CdbResponse Calculate(CdbRequest request)
        {
            var validation = _validator.Validate(request);

            if (!validation.IsValid)
                throw new ValidationException(validation.Errors);

            var result = _calculator.Calculate(request.InitialValue, request.Months);

            return new CdbResponse(result.GrossAmount, result.NetAmount);
        }
    }
}
