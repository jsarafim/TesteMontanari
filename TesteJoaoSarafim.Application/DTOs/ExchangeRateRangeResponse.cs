namespace TesteJoaoSarafim.Application.DTOs;

public sealed class ExchangeRateRangeResponse
{
    // Código da moeda de origem
    public string From { get; init; } = string.Empty;

    // Código da moeda de destino
    public string To { get; init; } = string.Empty;

    // Período considerado na consulta
    public DateOnly StartDate { get; init; }

    public DateOnly EndDate { get; init; }

    // Cotações encontradas em ordem de data
    public IReadOnlyList<ExchangeRateItemDto> Rates { get; init; }
        = Array.Empty<ExchangeRateItemDto>();
}