using CdbCalculator.Api.Middlewares;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Moq;
using System.Text;

namespace CdbCalculator.Tests.Api
{
    public class ExceptionMiddlewareTests
    {
        private static DefaultHttpContext CreateHttpContext()
        {
            var context = new DefaultHttpContext();
            context.Response.Body = new MemoryStream();
            return context;
        }

        [Fact]
        public async Task InvokeAsync_ShouldCallNext_WhenNoException()
        {
            // Arrange
            var context = CreateHttpContext();

            var nextMock = new Mock<RequestDelegate>();
            nextMock.Setup(x => x(context)).Returns(Task.CompletedTask);

            var loggerMock = new Mock<ILogger<ExceptionMiddleware>>();

            var middleware = new ExceptionMiddleware(nextMock.Object, loggerMock.Object);

            // Act
            await middleware.InvokeAsync(context);

            // Assert
            nextMock.Verify(x => x(context), Times.Once);
        }

        [Fact]
        public async Task InvokeAsync_ShouldReturnBadRequest_WhenArgumentException()
        {
            // Arrange
            var context = CreateHttpContext();

            var exception = new ArgumentException("Invalid field");

            var nextMock = new Mock<RequestDelegate>();
            nextMock.Setup(x => x(context)).Throws(exception);

            var loggerMock = new Mock<ILogger<ExceptionMiddleware>>();

            var middleware = new ExceptionMiddleware(nextMock.Object, loggerMock.Object);

            // Act
            await middleware.InvokeAsync(context);

            // Assert
            Assert.Equal(400, context.Response.StatusCode);

            var body = await ReadResponseBody(context);

            Assert.Contains("Invalid request", body);
            Assert.Contains("Invalid field", body);
        }

        [Fact]
        public async Task InvokeAsync_ShouldReturnBadRequest_WhenInvalidOperationException()
        {
            // Arrange
            var context = CreateHttpContext();

            var exception = new InvalidOperationException("Business error");

            var nextMock = new Mock<RequestDelegate>();
            nextMock.Setup(x => x(context)).Throws(exception);

            var loggerMock = new Mock<ILogger<ExceptionMiddleware>>();

            var middleware = new ExceptionMiddleware(nextMock.Object, loggerMock.Object);

            // Act
            await middleware.InvokeAsync(context);

            // Assert
            Assert.Equal(400, context.Response.StatusCode);

            var body = await ReadResponseBody(context);

            Assert.Contains("Business rule violation", body);
        }

        [Fact]
        public async Task InvokeAsync_ShouldReturnInternalServerError_WhenUnexpectedException()
        {
            // Arrange
            var context = CreateHttpContext();

            var exception = new Exception("Unexpected error");

            var nextMock = new Mock<RequestDelegate>();
            nextMock.Setup(x => x(context)).Throws(exception);

            var loggerMock = new Mock<ILogger<ExceptionMiddleware>>();

            var middleware = new ExceptionMiddleware(nextMock.Object, loggerMock.Object);

            // Act
            await middleware.InvokeAsync(context);

            // Assert
            Assert.Equal(500, context.Response.StatusCode);

            var body = await ReadResponseBody(context);

            Assert.Contains("Internal server error", body);
        }

        [Fact]
        public async Task InvokeAsync_ShouldLogError_WhenExceptionOccurs()
        {
            // Arrange
            var context = CreateHttpContext();

            var exception = new Exception("fail");

            var nextMock = new Mock<RequestDelegate>();
            nextMock.Setup(x => x(context)).Throws(exception);

            var loggerMock = new Mock<ILogger<ExceptionMiddleware>>();

            var middleware = new ExceptionMiddleware(nextMock.Object, loggerMock.Object);

            // Act
            await middleware.InvokeAsync(context);

            // Assert
            loggerMock.Verify(
                x => x.Log(
                    LogLevel.Error,
                    It.IsAny<EventId>(),
                    It.Is<It.IsAnyType>((v, t) =>
                        v == null || v.ToString()!.Contains("Unhandled exception occurred")),
                    exception,
                    It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
                Times.Once);
        }

        [Fact]
        public async Task InvokeAsync_ShouldReturnBadRequest_WithValidationErrors_WhenValidationException()
        {
            // Arrange
            var context = CreateHttpContext();

            var failures = new List<ValidationFailure>
            {
                new("InitialValue", "Initial Value deve ser superior a 0"),
                new("Months", "Months deve ser superior a 1")
            };

            var exception = new ValidationException(failures);

            var nextMock = new Mock<RequestDelegate>();
            nextMock.Setup(x => x(context)).Throws(exception);

            var loggerMock = new Mock<ILogger<ExceptionMiddleware>>();

            var middleware = new ExceptionMiddleware(nextMock.Object, loggerMock.Object);

            // Act
            await middleware.InvokeAsync(context);

            // Assert
            Assert.Equal(400, context.Response.StatusCode);

            var body = await ReadResponseBody(context);

            Assert.Contains("Validation error", body);

            // valida estrutura de erro
            Assert.Contains("InitialValue", body);
            Assert.Contains("Months", body);

            //valida mensagens
            Assert.Contains("superior a 0", body);
            Assert.Contains("superior a 1", body);
        }

        private static async Task<string> ReadResponseBody(HttpContext context)
        {
            context.Response.Body.Seek(0, SeekOrigin.Begin);
            using var reader = new StreamReader(context.Response.Body, Encoding.UTF8);
            return await reader.ReadToEndAsync().ConfigureAwait(false);
        }

    }
}
