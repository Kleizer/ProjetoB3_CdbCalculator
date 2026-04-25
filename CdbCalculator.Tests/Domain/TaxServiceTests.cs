using CdbCalculator.Domain.Interfaces;
using CdbCalculator.Domain.Services;
using FluentAssertions;
using Moq;

namespace CdbCalculator.Tests.Domain
{
    public class TaxServiceTests
    {
        [Fact]
        public void ShouldReturnCorrectRate_ForSixMonths()
        {
            // Arrange
            var strategyMock = new Mock<ITaxStrategy>();

            strategyMock.Setup(x => x.IsApplicable(6)).Returns(true);
            strategyMock.Setup(x => x.GetRate()).Returns(0.225m);

            var service = new TaxService([strategyMock.Object]);

            // Act
            var result = service.GetTaxRate(6);

            // Assert
            result.Should().Be(0.225m);
        }

        [Fact]
        public void ShouldUseFirstApplicableStrategy()
        {
            var first = new Mock<ITaxStrategy>();
            var second = new Mock<ITaxStrategy>();

            first.Setup(x => x.IsApplicable(It.IsAny<int>())).Returns(true);
            first.Setup(x => x.GetRate()).Returns(0.20m);

            second.Setup(x => x.IsApplicable(It.IsAny<int>())).Returns(true);
            second.Setup(x => x.GetRate()).Returns(0.15m);

            var service = new TaxService([first.Object, second.Object]);

            var result = service.GetTaxRate(10);

            result.Should().Be(0.20m);

            first.Verify(x => x.GetRate(), Times.Once);
            second.Verify(x => x.GetRate(), Times.Never);
        }

        [Fact]
        public void ShouldThrow_WhenNoStrategyFound()
        {
            var strategy = new Mock<ITaxStrategy>();
            strategy.Setup(x => x.IsApplicable(It.IsAny<int>())).Returns(false);

            var service = new TaxService([strategy.Object]);

            Action act = () => service.GetTaxRate(10);

            act.Should().Throw<InvalidOperationException>();
        }

        [Fact]
        public void ShouldCallIsApplicable()
        {
            var strategy = new Mock<ITaxStrategy>();

            strategy.Setup(x => x.IsApplicable(It.IsAny<int>())).Returns(true);
            strategy.Setup(x => x.GetRate()).Returns(0.2m);

            var service = new TaxService([strategy.Object]);

            service.GetTaxRate(12);

            strategy.Verify(x => x.IsApplicable(12), Times.Once);
        }
    }
}