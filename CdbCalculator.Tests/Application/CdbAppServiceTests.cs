using CdbCalculator.Application.DTOs;
using CdbCalculator.Application.Services;
using CdbCalculator.Domain.Interfaces;
using CdbCalculator.Domain.Models;
using Moq;

namespace CdbCalculator.Tests.Application
{

    using FluentValidation;
    using FluentValidation.Results;
    using Moq;
    using Xunit;

    public class CdbAppServiceTests
    {
        private readonly Mock<ICdbCalculationService> _calculatorMock;
        private readonly Mock<IValidator<CdbRequest>> _validatorMock;
        private readonly CdbAppService _service;

        public CdbAppServiceTests()
        {
            _calculatorMock = new Mock<ICdbCalculationService>();
            _validatorMock = new Mock<IValidator<CdbRequest>>();

            _service = new CdbAppService(
                _calculatorMock.Object,
                _validatorMock.Object);
        }

        [Fact]
        public void Calculate_ShouldReturnMappedResponse_WhenValidRequest()
        {
            // Arrange
            var request = new CdbRequest(1000m, 12);

            var validationResult = new ValidationResult(); // válido

            _validatorMock
                .Setup(v => v.Validate(request))
                .Returns(validationResult);

            var cdbResult = new CdbResult(1200m, 1000m, 200m);

            _calculatorMock
                .Setup(x => x.Calculate(request.InitialValue, request.Months))
                .Returns(cdbResult);

            // Act
            var result = _service.Calculate(request);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(1200m, result.GrossAmount);
            Assert.Equal(1000m, result.NetAmount);

            _calculatorMock.Verify(
                x => x.Calculate(request.InitialValue, request.Months),
                Times.Once);
        }

        [Fact]
        public void Calculate_ShouldThrowValidationException_WhenInvalidRequest()
        {
            // Arrange
            var request = new CdbRequest(0, 1);

            var failures = new List<ValidationFailure>
            {
                new("InitialValue", "Initial Value deve ser superior a 0"),
                new("Months", "Months deve ser superior a 1")
            };

            var validationResult = new ValidationResult(failures);

            _validatorMock
                .Setup(v => v.Validate(request))
                .Returns(validationResult);

            // Act & Assert
            var exception = Assert.Throws<ValidationException>(() =>
                _service.Calculate(request));

            Assert.Equal(2, exception.Errors.Count());
        }

        [Fact]
        public void Calculate_ShouldNotCallCalculator_WhenValidationFails()
        {
            // Arrange
            var request = new CdbRequest(0, 1);

            var failures = new List<ValidationFailure>
            {
                new("InitialValue", "erro")
            };

            var validationResult = new ValidationResult(failures);

            _validatorMock
                .Setup(v => v.Validate(request))
                .Returns(validationResult);

            // Act
            Assert.Throws<ValidationException>(() =>
                _service.Calculate(request));

            // Assert
            _calculatorMock.Verify(
                x => x.Calculate(It.IsAny<decimal>(), It.IsAny<int>()),
                Times.Never);
        }

        [Fact]
        public void Calculate_ShouldCallCalculatorWithCorrectParameters()
        {
            // Arrange
            var request = new CdbRequest(500m, 6);

            _validatorMock
                .Setup(v => v.Validate(request))
                .Returns(new ValidationResult());

            _calculatorMock
                .Setup(x => x.Calculate(It.IsAny<decimal>(), It.IsAny<int>()))
                .Returns(new CdbResult(600m, 500m, 100m));

            // Act
            _service.Calculate(request);

            // Assert
            _calculatorMock.Verify(
                x => x.Calculate(500m, 6),
                Times.Once);
        }

        [Fact]
        public void Calculate_ShouldIgnoreTaxAmount_FromCalculationResult()
        {
            // Arrange
            var request = new CdbRequest(1000m, 12);

            _validatorMock
                .Setup(v => v.Validate(request))
                .Returns(new ValidationResult());

            var cdbResult = new CdbResult(1200m, 1000m, 9999m);

            _calculatorMock
                .Setup(x => x.Calculate(It.IsAny<decimal>(), It.IsAny<int>()))
                .Returns(cdbResult);

            // Act
            var result = _service.Calculate(request);

            // Assert
            Assert.Equal(1200m, result.GrossAmount);
            Assert.Equal(1000m, result.NetAmount);
        }
    }
}
