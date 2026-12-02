namespace TesteJoaoSarafim.Domain.Entities;

public class ExchangeRate
{
    public int Id { get; set; }

    // Data de referência da cotação
    public DateOnly RateDate { get; set; }

    // Moeda usada como origem da conversão
    public int CurrencyFromId { get; set; }
    public Currency CurrencyFrom { get; set; } = null!;

    // Moeda usada como destino da conversão
    public int CurrencyToId { get; set; }
    public Currency CurrencyTo { get; set; } = null!;

    // Valor de uma unidade da moeda de origem na moeda de destino
    public decimal Rate { get; set; }

    // Data em que a cotação foi armazenada no sistema
    public DateTime CreatedAt { get; set; }
}