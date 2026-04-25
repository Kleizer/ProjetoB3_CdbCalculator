using System.Diagnostics.CodeAnalysis;

namespace CdbCalculator.Api.Configuration
{
    [ExcludeFromCodeCoverage]
    public static class CorsConfiguration
    {
        public static void UseAllowCorsConfiguration(this WebApplication app)
        {
            app.UseCors(x =>
            {
                x.AllowAnyHeader();
                x.AllowAnyMethod();
                x.AllowAnyOrigin();
            });

        }
    }
}
