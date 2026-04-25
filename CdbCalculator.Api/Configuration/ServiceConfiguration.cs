using CdbCalculator.Application.Interfaces;
using CdbCalculator.Application.Services;
using CdbCalculator.Domain.Interfaces;
using CdbCalculator.Domain.Services;
using System.Diagnostics.CodeAnalysis;

namespace CdbCalculator.Api.Configuration
{
    [ExcludeFromCodeCoverage]
    public static class ServiceConfiguration
    {
        public static IServiceCollection AddServiceConfiguration(this IServiceCollection services)
        {
            services.AddScoped<ITaxService, TaxService>();
            services.AddScoped<ICdbCalculationService, CdbCalculationService>();
            services.AddScoped<ICdbAppService, CdbAppService>();

            return services;
        }
    }
}