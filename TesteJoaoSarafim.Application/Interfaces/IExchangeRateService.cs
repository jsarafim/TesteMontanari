using TesteJoaoSarafim.Application.DTOs;

namespace TesteJoaoSarafim.Application.Interfaces;

// Define a consulta de cotações disponibilizada pela aplicação
public interface IExchangeRateService
{
    // Retorna as cotações do par de moedas dentro do período solicitado
    Task<ExchangeRateRangeResponse> GetRatesAsync(
        string from,
        string to,
        DateOnly startDate,
        DateOnly endDate,
        CancellationToken cancellationToken);
}