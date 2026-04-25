using CdbCalculator.Domain.Interfaces;
using CdbCalculator.Domain.Strategies;
using System.Diagnostics.CodeAnalysis;

namespace CdbCalculator.Api.Configuration
{
    [ExcludeFromCodeCoverage]
    public static class StrategyConfiguration
    {
        public static IServiceCollection AddStrategyConfiguration(this IServiceCollection services)
        {
            services.AddScoped<ITaxStrategy, UpToSixMonthsTaxStrategy>();
            services.AddScoped<ITaxStrategy, UpToTwelveMonthsTaxStrategy>();
            services.AddScoped<ITaxStrategy, UpToTwentyFourMonthsTaxStrategy>();
            services.AddScoped<ITaxStrategy, AboveTwentyFourMonthsTaxStrategy>();

            return services;
        }
    }
}