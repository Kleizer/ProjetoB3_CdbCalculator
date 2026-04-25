using CdbCalculator.Domain.Interfaces;

namespace CdbCalculator.Domain.Strategies
{
    public sealed class UpToTwentyFourMonthsTaxStrategy : ITaxStrategy
    {
        public bool IsApplicable(int months) => months > 12 && months <= 24;

        public decimal GetRate() => 0.175m;
    }
}
