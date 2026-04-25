using CdbCalculator.Domain.Strategies;
using FluentAssertions;

namespace CdbCalculator.Tests.Domain.Strategies
{
    public class UpToTwentyFourMonthsTaxStrategyTests
    {
        private readonly UpToTwentyFourMonthsTaxStrategy _strategy = new();

        [Theory]
        [InlineData(13)]
        [InlineData(24)]
        public void IsApplicable_ShouldReturnTrue_WhenMonthsBetween13And24(int months)
        {
            _strategy.IsApplicable(months).Should().BeTrue();
        }

        [Theory]
        [InlineData(12)]
        [InlineData(25)]
        public void IsApplicable_ShouldReturnFalse_WhenOutOfRange(int months)
        {
            _strategy.IsApplicable(months).Should().BeFalse();
        }

        [Fact]
        public void GetRate_ShouldReturnCorrectValue()
        {
            _strategy.GetRate().Should().Be(0.175m);
        }
    }
}
