using CdbCalculator.Application.DTOs;

namespace CdbCalculator.Application.Interfaces
{
    public interface ICdbAppService
    {
        CdbResponse Calculate(CdbRequest request);
    }
}
