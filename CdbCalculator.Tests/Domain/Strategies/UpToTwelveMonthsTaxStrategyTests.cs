using CdbCalculator.Domain.Strategies;
using FluentAssertions;

namespace CdbCalculator.Tests.Domain.Strategies
{
    public class UpToTwelveMonthsTaxStrategyTests
    {
        private readonly UpToTwelveMonthsTaxStrategy _strategy = new();

        [Theory]
        [InlineData(7)]
        [InlineData(12)]
        public void IsApplicable_ShouldReturnTrue_WhenMonthsBetween7And12(int months)
        {
            _strategy.IsApplicable(months).Should().BeTrue();
        }

        [Theory]
        [InlineData(6)]
        [InlineData(13)]
        public void IsApplicable_ShouldReturnFalse_WhenOutOfRange(int months)
        {
            _strategy.IsApplicable(months).Should().BeFalse();
        }

        [Fact]
        public void GetRate_ShouldReturnCorrectValue()
        {
            _strategy.GetRate().Should().Be(0.20m);
        }
    }
}
