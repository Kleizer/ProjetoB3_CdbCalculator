using CdbCalculator.Domain.Interfaces;

namespace CdbCalculator.Domain.Services
{
    public sealed class TaxService : ITaxService
    {
        private readonly IEnumerable<ITaxStrategy> _strategies;

        public TaxService(IEnumerable<ITaxStrategy> strategies)
        {
            _strategies = strategies;
        }

        public decimal GetTaxRate(int months)
        {
            var strategy = _strategies.FirstOrDefault(s => s.IsApplicable(months));

            return strategy is null ? throw new InvalidOperationException("No tax strategy found") : strategy.GetRate();
        }
    }
}
