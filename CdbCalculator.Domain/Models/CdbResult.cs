namespace CdbCalculator.Domain.Models
{
    public sealed record CdbResult(decimal GrossAmount, decimal NetAmount, decimal TaxAmount);
}
