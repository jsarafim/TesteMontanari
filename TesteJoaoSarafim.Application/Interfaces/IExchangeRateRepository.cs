using TesteJoaoSarafim.Application.DTOs;
using TesteJoaoSarafim.Domain.Entities;

namespace TesteJoaoSarafim.Application.Interfaces;

// Define as operações de persistência usadas pelo serviço de cotações
public interface IExchangeRateRepository
{
    // Procura uma moeda pelo código sem criar um novo registro
    Task<Currency?> FindCurrencyAsync(
        string code,
        CancellationToken cancellationToken);

    // Retorna a moeda existente ou realiza o cadastro quando necessário
    Task<Currency> GetOrCreateCurrencyAsync(
        string code,
        CancellationToken cancellationToken);

    // Consulta as cotações armazenadas para o par e período informados
    Task<IReadOnlyList<ExchangeRate>> GetRangeAsync(
        int currencyFromId,
        int currencyToId,
        DateOnly startDate,
        DateOnly endDate,
        CancellationToken cancellationToken);

    // Persiste apenas as cotações que ainda não existem no banco
    Task InsertIfMissingAsync(
        int currencyFromId,
        int currencyToId,
        IEnumerable<ExternalExchangeRateDto> rates,
        CancellationToken cancellationToken);
}