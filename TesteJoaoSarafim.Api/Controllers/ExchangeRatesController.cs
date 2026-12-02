using Microsoft.AspNetCore.Mvc;
using TesteJoaoSarafim.Application.DTOs;
using TesteJoaoSarafim.Application.Interfaces;

namespace TesteJoaoSarafim.Api.Controllers;

[ApiController]
[Route("api/exchange-rates")]
public sealed class ExchangeRatesController : ControllerBase
{
    private readonly IExchangeRateService _service;

    public ExchangeRatesController(
        IExchangeRateService service)
    {
        _service = service;
    }

    /// <summary>
    /// Retorna as cotações diárias do período solicitado
    /// </summary>
    /// <param name="from">
    /// Código da moeda de origem como USD
    /// </param>
    /// <param name="to">
    /// Código da moeda de destino como BRL
    /// </param>
    /// <param name="startDate">
    /// Data inicial no formato yyyy-MM-dd
    /// </param>
    /// <param name="endDate">
    /// Data final no formato yyyy-MM-dd
    /// </param>
    [HttpGet]
    [ProducesResponseType(
        typeof(ExchangeRateRangeResponse),
        StatusCodes.Status200OK)]
    [ProducesResponseType(
        typeof(ProblemDetails),
        StatusCodes.Status400BadRequest)]
    [ProducesResponseType(
        typeof(ProblemDetails),
        StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType(
        typeof(ProblemDetails),
        StatusCodes.Status502BadGateway)]
    public async Task<ActionResult<ExchangeRateRangeResponse>> Get(
        [FromQuery] string from,
        [FromQuery] string to,
        [FromQuery] DateOnly startDate,
        [FromQuery] DateOnly endDate,
        CancellationToken cancellationToken)
    {
        // O serviço concentra as validações e a busca das cotações
        var response = await _service.GetRatesAsync(
            from,
            to,
            startDate,
            endDate,
            cancellationToken);

        return Ok(response);
    }
}