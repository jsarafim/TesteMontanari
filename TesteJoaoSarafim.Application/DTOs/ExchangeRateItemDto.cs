namespace TesteJoaoSarafim.Application.DTOs;

public sealed class ExchangeRateItemDto
{
    // Data de referência da cotação
    public DateOnly Date { get; init; }

    // Valor da moeda de origem em relação à moeda de destino
    public decimal Rate { get; init; }
}