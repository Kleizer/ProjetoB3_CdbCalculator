using CdbCalculator.Api.Controller;
using CdbCalculator.Application.DTOs;
using CdbCalculator.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CdbCalculator.Tests.Api
{
    public class CdbControllerTests
    {
        private readonly Mock<ICdbAppService> _serviceMock;
        private readonly Mock<ILogger<CdbController>> _loggerMock;
        private readonly CdbController _controller;

        public CdbControllerTests()
        {
            _serviceMock = new Mock<ICdbAppService>();
            _loggerMock = new Mock<ILogger<CdbController>>();

            _controller = new CdbController(
                _serviceMock.Object,
                _loggerMock.Object
            );
        }

        [Fact]
        public void Calculate_ShouldReturnOk_WithExpectedResponse()
        {
            // Arrange
            var request = new CdbRequest(1000m, 12);

            var expectedResponse = new CdbResponse(1200m, 1000m);

            _serviceMock
                .Setup(x => x.Calculate(request))
                .Returns(expectedResponse);

            // Act
            var result = _controller.Calculate(request);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var value = Assert.IsType<CdbResponse>(okResult.Value);

            Assert.Equal(1200m, value.GrossAmount);
            Assert.Equal(1000m, value.NetAmount);

            _serviceMock.Verify(x => x.Calculate(request), Times.Once);
        }

        [Fact]
        public void Calculate_ShouldLogInformation_WhenCalled()
        {
            // Arrange
            var request = new CdbRequest(500m, 6);

            _serviceMock
                .Setup(x => x.Calculate(It.IsAny<CdbRequest>()))
                .Returns(new CdbResponse(600m, 500m));

            // Act
            _controller.Calculate(request);

            // Assert
            _loggerMock.Verify(
            x => x.Log(
                LogLevel.Information,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) =>
                    v == null || v.ToString()!.Contains("Starting CDB calculation")),
                null,
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.Once);

            _loggerMock.Verify(
                x => x.Log(
                    LogLevel.Information,
                    It.IsAny<EventId>(),
                    It.Is<It.IsAnyType>((v, t) =>
                        v == null || v.ToString()!.Contains("CDB calculation completed successfully")),
                    null,
                    It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
                Times.Once);
        }

        [Fact]
        public void Calculate_ShouldReturnOkResult_Type()
        {
            // Arrange
            var request = new CdbRequest(1000m, 12);

            _serviceMock
                .Setup(x => x.Calculate(It.IsAny<CdbRequest>()))
                .Returns(new CdbResponse(1200m, 1000m));

            // Act
            var result = _controller.Calculate(request);

            // Assert
            Assert.IsType<ActionResult<CdbResponse>>(result);
            Assert.IsType<OkObjectResult>(result.Result);
        }
    }
}
