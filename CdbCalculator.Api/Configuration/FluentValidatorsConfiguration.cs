using CdbCalculator.Application.DTOs;
using CdbCalculator.Application.DTOs.Validators;
using FluentValidation;
using System.Diagnostics.CodeAnalysis;

namespace CdbCalculator.Api.Configuration
{
    [ExcludeFromCodeCoverage]
    public static class FluentValidatorsConfiguration
    {
        public static IServiceCollection AddFluentValidatorsConfiguration(this IServiceCollection services)
        {
            services.AddScoped<IValidator<CdbRequest>, CdbRequestValidator>();

            return services;
        }
    }
}