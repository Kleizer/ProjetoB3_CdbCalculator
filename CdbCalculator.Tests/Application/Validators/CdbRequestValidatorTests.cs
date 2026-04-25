using CdbCalculator.Application.DTOs;
using CdbCalculator.Application.DTOs.Validators;
using FluentValidation.TestHelper;

namespace CdbCalculator.Tests.Application.Validators
{


    public class CdbRequestValidatorTests
    {
        private readonly CdbRequestValidator _validator;

        public CdbRequestValidatorTests()
        {
            _validator = new CdbRequestValidator();
        }

        [Fact]
        public void Should_Have_Error_When_InitialValue_Is_Less_Or_Equal_Zero()
        {
            var model = new CdbRequest(0, 10);

            var result = _validator.TestValidate(model);

            result.ShouldHaveValidationErrorFor(x => x.InitialValue);
        }

        [Fact]
        public void Should_Not_Have_Error_When_InitialValue_Is_Greater_Than_Zero()
        {
            var model = new CdbRequest(1, 10);

            var result = _validator.TestValidate(model);

            result.ShouldNotHaveValidationErrorFor(x => x.InitialValue);
        }

        [Fact]
        public void Should_Have_Error_When_Months_Is_Less_Or_Equal_One()
        {
            var model = new CdbRequest(100, 1);

            var result = _validator.TestValidate(model);

            result.ShouldHaveValidationErrorFor(x => x.Months);
        }

        [Fact]
        public void Should_Not_Have_Error_When_Months_Is_Greater_Than_One()
        {
            var model = new CdbRequest(100, 2);

            var result = _validator.TestValidate(model);

            result.ShouldNotHaveValidationErrorFor(x => x.Months);
        }

        [Fact]
        public void Should_Have_Multiple_Errors_When_Request_Is_Invalid()
        {
            var model = new CdbRequest(0, 1);

            var result = _validator.TestValidate(model);

            result.ShouldHaveValidationErrorFor(x => x.InitialValue);
            result.ShouldHaveValidationErrorFor(x => x.Months);

            Assert.Equal(2, result.Errors.Count);
        }

        [Fact]
        public void Should_Not_Have_Errors_When_Request_Is_Valid()
        {
            var model = new CdbRequest(1000, 12);

            var result = _validator.TestValidate(model);

            result.ShouldNotHaveAnyValidationErrors();
        }
    }
}
