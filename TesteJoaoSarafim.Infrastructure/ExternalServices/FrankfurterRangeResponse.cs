using System.Text.Json.Serialization;

namespace TesteJoaoSarafim.Infrastructure.ExternalServices;

// Representa somente o formato retornado pela API externa
// A classe é interna porque não faz parte do contrato público da aplicação
internal sealed class FrankfurterRangeResponse
{
    [JsonPropertyName("amount")]
    public decimal Amount { get; init; }

    [JsonPropertyName("base")]
    public string BaseCurrency { get; init; } = string.Empty;

    [JsonPropertyName("start_date")]
    public DateOnly? StartDate { get; init; }

    [JsonPropertyName("end_date")]
    public DateOnly? EndDate { get; init; }

    // A primeira chave representa a data e a segunda representa
    // o código da moeda de destino
    [JsonPropertyName("rates")]
    public Dictionary<string, Dictionary<string, decimal>> Rates
    {
        get;
        init;
    } = new();
}