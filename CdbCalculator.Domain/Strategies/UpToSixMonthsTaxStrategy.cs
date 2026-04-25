using CdbCalculator.Domain.Interfaces;

namespace CdbCalculator.Domain.Strategies
{
    public sealed class UpToSixMonthsTaxStrategy : ITaxStrategy
    {
        public bool IsApplicable(int months) => months <= 6;

        public decimal GetRate() => 0.225m;
    }
}
