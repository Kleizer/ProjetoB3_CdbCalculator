using CdbCalculator.Domain.Strategies;
using FluentAssertions;

namespace CdbCalculator.Tests.Domain.Strategies
{
    public class AboveTwentyFourMonthsTaxStrategyTests
    {
        private readonly AboveTwentyFourMonthsTaxStrategy _strategy = new();

        [Theory]
        [InlineData(25)]
        [InlineData(36)]
        public void IsApplicable_ShouldReturnTrue_WhenMonthsAbove24(int months)
        {
            _strategy.IsApplicable(months).Should().BeTrue();
        }

        [Theory]
        [InlineData(24)]
        [InlineData(10)]
        public void IsApplicable_ShouldReturnFalse_WhenMonthsLessOrEqual24(int months)
        {
            _strategy.IsApplicable(months).Should().BeFalse();
        }

        [Fact]
        public void GetRate_ShouldReturnCorrectValue()
        {
            _strategy.GetRate().Should().Be(0.15m);
        }
    }
}
