namespace CdbCalculator.Domain.Interfaces
{
    public interface ITaxStrategy
    {
        bool IsApplicable(int months);
        decimal GetRate();
    }
}
