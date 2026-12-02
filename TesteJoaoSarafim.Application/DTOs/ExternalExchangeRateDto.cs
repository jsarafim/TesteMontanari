namespace TesteJoaoSarafim.Application.DTOs;

// Representa uma cotação recebida da API externa
public sealed class ExternalExchangeRateDto
{
    // Data informada pela Frankfurter
    public DateOnly Date { get; init; }

    // Valor retornado para o par de moedas consultado
    public decimal Rate { get; init; }
}