using System.Globalization;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using TesteJoaoSarafim.Application.DTOs;
using TesteJoaoSarafim.Application.Exceptions;
using TesteJoaoSarafim.Application.Interfaces;

namespace TesteJoaoSarafim.Infrastructure.ExternalServices;

public sealed class FrankfurterClient : IFrankfurterClient
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<FrankfurterClient> _logger;

    public FrankfurterClient(
        HttpClient httpClient,
        ILogger<FrankfurterClient> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task<IReadOnlyList<ExternalExchangeRateDto>>
        GetRatesAsync(
            string from,
            string to,
            DateOnly startDate,
            DateOnly endDate,
            CancellationToken cancellationToken)
    {
        // A Frankfurter recebe o intervalo no próprio endereço da requisição
        var path =
            $"{startDate:yyyy-MM-dd}..{endDate:yyyy-MM-dd}" +
            $"?from={Uri.EscapeDataString(from)}" +
            $"&to={Uri.EscapeDataString(to)}";

        try
        {
            _logger.LogInformation(
                "Consultando Frankfurter para {From}/{To}, " +
                "de {StartDate} até {EndDate}.",
                from,
                to,
                startDate,
                endDate);

            using var response = await _httpClient.GetAsync(
                path,
                cancellationToken);

            // Esses códigos normalmente indicam moeda inválida
            // ou uma combinação não aceita pela API
            if (response.StatusCode is
                HttpStatusCode.BadRequest or
                HttpStatusCode.NotFound or
                HttpStatusCode.UnprocessableEntity)
            {
                throw new CurrencyNotSupportedException(
                    $"A Frankfurter não aceitou o par {from}/{to}.");
            }

            if (!response.IsSuccessStatusCode)
            {
                throw new ExternalServiceException(
                    "A Frankfurter retornou o status " +
                    $"{(int)response.StatusCode}.");
            }

            var payload = await response.Content
                .ReadFromJsonAsync<FrankfurterRangeResponse>(
                    cancellationToken: cancellationToken);

            if (payload is null)
            {
                throw new ExternalServiceException(
                    "A Frankfurter retornou uma resposta vazia.");
            }

            var result = new List<ExternalExchangeRateDto>();

            // A resposta é agrupada por data e, dentro de cada data
            // contém as moedas de destino e seus respectivos valores
            foreach (var rateByDate in payload.Rates)
            {
                if (!DateOnly.TryParseExact(
                        rateByDate.Key,
                        "yyyy-MM-dd",
                        CultureInfo.InvariantCulture,
                        DateTimeStyles.None,
                        out var date))
                {
                    continue;
                }

                var targetRate = rateByDate.Value
                    .FirstOrDefault(item =>
                        string.Equals(
                            item.Key,
                            to,
                            StringComparison.OrdinalIgnoreCase));

                if (string.IsNullOrWhiteSpace(targetRate.Key))
                {
                    continue;
                }

                result.Add(new ExternalExchangeRateDto
                {
                    Date = date,
                    Rate = targetRate.Value
                });
            }

            return result
                .OrderBy(item => item.Date)
                .ToList();
        }
        catch (OperationCanceledException)
            when (!cancellationToken.IsCancellationRequested)
        {
            // Se o token não foi cancelado pelo cliente
            // o cancelamento ocorreu pelo timeout do HttpClient
            throw new ExternalServiceException(
                "A consulta à Frankfurter excedeu o tempo limite.");
        }
        catch (HttpRequestException exception)
        {
            throw new ExternalServiceException(
                "Não foi possível acessar a Frankfurter.",
                exception);
        }
        catch (JsonException exception)
        {
            throw new ExternalServiceException(
                "A Frankfurter retornou uma resposta inválida.",
                exception);
        }
    }
}