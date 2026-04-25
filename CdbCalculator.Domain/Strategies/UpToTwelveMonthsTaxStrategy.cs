using CdbCalculator.Domain.Interfaces;

namespace CdbCalculator.Domain.Strategies
{
    public sealed class UpToTwelveMonthsTaxStrategy : ITaxStrategy
    {
        public bool IsApplicable(int months) => months > 6 && months <= 12;

        public decimal GetRate() => 0.20m;
    }
}
