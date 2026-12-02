using TesteJoaoSarafim.Application.DTOs;

namespace TesteJoaoSarafim.Application.Interfaces;

// Define o contrato de comunicação com a API Frankfurter
public interface IFrankfurterClient
{
    // Consulta as cotações externas para o par e período informados
    Task<IReadOnlyList<ExternalExchangeRateDto>> GetRatesAsync(
        string from,
        string to,
        DateOnly startDate,
        DateOnly endDate,
        CancellationToken cancellationToken);
}