using CdbCalculator.Domain.Interfaces;
using CdbCalculator.Domain.Models;

namespace CdbCalculator.Domain.Services
{
    public sealed class CdbCalculationService : ICdbCalculationService
    {
        private const decimal Cdi = 0.009m;
        private const decimal Tb = 1.08m;

        private readonly ITaxService _taxService;

        public CdbCalculationService(ITaxService taxService)
        {
            _taxService = taxService ?? throw new ArgumentNullException(nameof(taxService));
        }

        public CdbResult Calculate(decimal initialValue, int months)
        {
            if (initialValue <= 0)
                throw new ArgumentOutOfRangeException(nameof(initialValue), initialValue, "O valor inicial deve ser maior que zero.");

            if (months <= 1)
                throw new ArgumentOutOfRangeException(nameof(months), months, "O prazo deve ser maior que 1 mês.");

            decimal value = initialValue;

            for (int i = 0; i < months; i++)
            {
                value *= 1 + (Cdi * Tb);
            }

            decimal income = value - initialValue;
            decimal taxRate = _taxService.GetTaxRate(months);
            decimal tax = income * taxRate;

            return new CdbResult(value, value - tax, tax);
        }
    }
}
