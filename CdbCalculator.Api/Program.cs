using CdbCalculator.Api.Configuration;
using CdbCalculator.Api.Middlewares;
using System.Diagnostics.CodeAnalysis;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddServiceConfiguration();
builder.Services.AddFluentValidatorsConfiguration();
builder.Services.AddStrategyConfiguration();

var app = builder.Build();

app.UseAllowCorsConfiguration();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseMiddleware<ExceptionMiddleware>();

app.MapControllers();

await app.RunAsync().ConfigureAwait(false);

[ExcludeFromCodeCoverage]
public partial class Program { protected Program() { } }
