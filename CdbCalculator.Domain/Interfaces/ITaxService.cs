namespace CdbCalculator.Domain.Interfaces
{
    public interface ITaxService
    {
        decimal GetTaxRate(int months);
    }
}
