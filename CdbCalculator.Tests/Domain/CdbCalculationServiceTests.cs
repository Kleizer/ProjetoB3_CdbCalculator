using CdbCalculator.Domain.Interfaces;
using CdbCalculator.Domain.Services;
using FluentAssertions;
using Moq;

namespace CdbCalculator.Tests.Domain
{
    public class CdbCalculationServiceTests
    {
        private readonly Mock<ITaxService> _taxServiceMock;
        private readonly CdbCalculationService _service;

        public CdbCalculationServiceTests()
        {
            _taxServiceMock = new Mock<ITaxService>();
            _service = new CdbCalculationService(_taxServiceMock.Object);
        }

        #region Constructor

        [Fact]
        public void Constructor_ShouldThrow_WhenTaxServiceIsNull()
        {
            Action act = () => _ = new CdbCalculationService(null!);

            act.Should().Throw<ArgumentNullException>()
                .WithParameterName("taxService");
        }

        #endregion

        #region Validation

        [Theory]
        [InlineData(0)]
        [InlineData(-100)]
        public void Calculate_ShouldThrow_WhenInitialValueIsInvalid(decimal initialValue)
        {
            Action act = () => _service.Calculate(initialValue, 12);

            act.Should().Throw<ArgumentOutOfRangeException>()
                .WithParameterName(nameof(initialValue))
                .WithMessage("*maior que zero*");
        }

        [Theory]
        [InlineData(0)]
        [InlineData(1)]
        public void Calculate_ShouldThrow_WhenMonthsIsInvalid(int months)
        {
            Action act = () => _service.Calculate(1000, months);

            act.Should().Throw<ArgumentOutOfRangeException>()
                .WithParameterName(nameof(months))
                .WithMessage("*maior que 1 mês*");
        }

        #endregion

        #region Calculation

        [Fact]
        public void Calculate_ShouldReturnCorrectValues()
        {
            // Arrange
            decimal initialValue = 1000;
            int months = 12;
            decimal taxRate = 0.20m;

            _taxServiceMock
                .Setup(x => x.GetTaxRate(months))
                .Returns(taxRate);

            const decimal cdi = 0.009m;
            const decimal tb = 1.08m;

            decimal expectedValue = initialValue;

            for (int i = 0; i < months; i++)
            {
                expectedValue *= 1 + cdi * tb;
            }

            decimal expectedIncome = expectedValue - initialValue;
            decimal expectedTax = expectedIncome * taxRate;
            decimal expectedNet = expectedValue - expectedTax;

            // Act
            var result = _service.Calculate(initialValue, months);

            // Assert
            result.Should().NotBeNull();
            result.GrossAmount.Should().BeApproximately(expectedValue, 0.01m);
            result.NetAmount.Should().BeApproximately(expectedNet, 0.01m);
            result.TaxAmount.Should().BeApproximately(expectedTax, 0.01m);
        }

        #endregion

        #region TaxService Interaction

        [Fact]
        public void Calculate_ShouldCallTaxServiceOnce()
        {
            // Arrange
            int months = 10;

            _taxServiceMock
                .Setup(x => x.GetTaxRate(months))
                .Returns(0.2m);

            // Act
            _service.Calculate(1000, months);

            // Assert
            _taxServiceMock.Verify(
                x => x.GetTaxRate(months),
                Times.Once);
        }

        #endregion

        #region Edge Cases

        [Fact]
        public void Calculate_ShouldWorkWithLargeValues()
        {
            // Arrange
            decimal initialValue = 1_000_000;
            int months = 36;

            _taxServiceMock
                .Setup(x => x.GetTaxRate(months))
                .Returns(0.15m);

            // Act
            var result = _service.Calculate(initialValue, months);

            // Assert
            result.GrossAmount.Should().BeGreaterThan(initialValue);
            result.NetAmount.Should().BeLessThan(result.GrossAmount);
            result.TaxAmount.Should().BeGreaterThan(0);
        }

        #endregion
    }
}