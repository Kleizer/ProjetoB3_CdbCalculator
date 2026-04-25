using CdbCalculator.Domain.Models;

namespace CdbCalculator.Domain.Interfaces
{
    public interface ICdbCalculationService
    {
        CdbResult Calculate(decimal initialValue, int months);
    }
}
