using CdbCalculator.Domain.Strategies;
using FluentAssertions;

namespace CdbCalculator.Tests.Domain.Strategies
{
    public class UpToSixMonthsTaxStrategyTests
    {
        private readonly UpToSixMonthsTaxStrategy _strategy = new();

        [Theory]
        [InlineData(1)]
        [InlineData(6)]
        public void ShouldBeApplicable_WhenMonthsUpToSix(int months)
        {
            _strategy.IsApplicable(months).Should().BeTrue();
        }

        [Theory]
        [InlineData(7)]
        [InlineData(12)]
        public void ShouldNotBeApplicable_WhenMonthsGreaterThanSix(int months)
        {
            _strategy.IsApplicable(months).Should().BeFalse();
        }

        [Fact]
        public void ShouldReturnCorrectRate()
        {
            _strategy.GetRate().Should().Be(0.225m);
        }
    }
}
