namespace TesteJoaoSarafim.Domain.Entities;

public class Currency
{
    public int Id { get; set; }

    // Código ISO da moeda, como USD, BRL ou EUR
    public string Code { get; set; } = string.Empty;

    // Cotações em que esta moeda aparece como moeda de origem
    public ICollection<ExchangeRate> RatesFrom { get; set; }
        = new List<ExchangeRate>();

    // Cotações em que esta moeda aparece como moeda de destino
    public ICollection<ExchangeRate> RatesTo { get; set; }
        = new List<ExchangeRate>();
}