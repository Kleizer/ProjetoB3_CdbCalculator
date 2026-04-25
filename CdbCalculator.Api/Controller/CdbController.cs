using CdbCalculator.Application.DTOs;
using CdbCalculator.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CdbCalculator.Api.Controller
{
    [ApiController]
    [Route("api/[controller]")]
    public class CdbController : ControllerBase
    {
        private readonly ICdbAppService _service;
        private readonly ILogger<CdbController> _logger;

        public CdbController(ICdbAppService service, ILogger<CdbController> logger)
        {
            _service = service;
            _logger = logger;
        }

        /// <summary>
        /// Calcula o rendimento de um investimento CDB
        /// </summary>
        /// <param name="request">Dados do investimento</param>
        /// <returns>Resultado do cálculo</returns>
        [HttpPost("calculate")]
        [ProducesResponseType(typeof(CdbResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public ActionResult<CdbResponse> Calculate([FromBody] CdbRequest request)
        {
            _logger.LogInformation(
                "Starting CDB calculation for value: {Value}, months: {Months}",
                request.InitialValue,
                request.Months);

            var result = _service.Calculate(request);

            _logger.LogInformation("CDB calculation completed successfully");

            return Ok(result);
        }
    }
}
