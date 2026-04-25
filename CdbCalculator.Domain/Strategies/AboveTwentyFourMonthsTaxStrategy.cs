using CdbCalculator.Domain.Interfaces;

namespace CdbCalculator.Domain.Strategies
{
    public sealed class AboveTwentyFourMonthsTaxStrategy : ITaxStrategy
    {
        public bool IsApplicable(int months) => months > 24;

        public decimal GetRate() => 0.15m;
    }
}
