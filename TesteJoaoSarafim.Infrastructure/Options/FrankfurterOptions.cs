namespace TesteJoaoSarafim.Infrastructure.Options;

public sealed class FrankfurterOptions
{
    // Nome da seção correspondente no appsettings.json
    public const string SectionName = "Frankfurter";

    public string BaseUrl { get; set; }
        = "https://api.frankfurter.app/";

    // Tempo máximo de espera por uma resposta da API externa
    public int TimeoutSeconds { get; set; } = 10;
}