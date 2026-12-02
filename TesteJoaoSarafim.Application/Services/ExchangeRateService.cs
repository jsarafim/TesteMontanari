using TesteJoaoSarafim.Application.DTOs;
using TesteJoaoSarafim.Application.Exceptions;
using TesteJoaoSarafim.Application.Interfaces;
using TesteJoaoSarafim.Domain.Entities;

namespace TesteJoaoSarafim.Application.Services;

public sealed class ExchangeRateService : IExchangeRateService
{
    // Evita consultas muito grandes na API externa
    private const int MaximumRangeDays = 366;

    private readonly IExchangeRateRepository _repository;
    private readonly IFrankfurterClient _frankfurterClient;

    public ExchangeRateService(
        IExchangeRateRepository repository,
        IFrankfurterClient frankfurterClient)
    {
        _repository = repository;
        _frankfurterClient = frankfurterClient;
    }

    public async Task<ExchangeRateRangeResponse> GetRatesAsync(
        string from,
        string to,
        DateOnly startDate,
        DateOnly endDate,
        CancellationToken cancellationToken)
    {
        // Padroniza os códigos antes de realizar as validações
        from = NormalizeCurrency(from);
        to = NormalizeCurrency(to);

        ValidateRequest(from, to, startDate, endDate);

        var currencyFrom = await _repository.FindCurrencyAsync(
            from,
            cancellationToken);

        var currencyTo = await _repository.FindCurrencyAsync(
            to,
            cancellationToken);

        IReadOnlyList<ExchangeRate> existingRates =
            Array.Empty<ExchangeRate>();

        // O banco só pode ser consultado quando as duas moedas já estão cadastradas
        if (currencyFrom is not null && currencyTo is not null)
        {
            existingRates = await _repository.GetRangeAsync(
                currencyFrom.Id,
                currencyTo.Id,
                startDate,
                endDate,
                cancellationToken);
        }

        var existingDates = existingRates
            .Select(rate => rate.RateDate)
            .ToHashSet();

        // Separa somente os períodos que ainda precisam ser consultados
        var missingRanges = BuildMissingRanges(
            startDate,
            endDate,
            existingDates);

        var importedRates = new List<ExternalExchangeRateDto>();

        foreach (var missingRange in missingRanges)
        {
            var externalRates =
                await _frankfurterClient.GetRatesAsync(
                    from,
                    to,
                    missingRange.StartDate,
                    missingRange.EndDate,
                    cancellationToken);

            importedRates.AddRange(externalRates);
        }

        if (importedRates.Count > 0)
        {
            // As moedas são cadastradas apenas quando a API retorna cotações
            currencyFrom ??=
                await _repository.GetOrCreateCurrencyAsync(
                    from,
                    cancellationToken);

            currencyTo ??=
                await _repository.GetOrCreateCurrencyAsync(
                    to,
                    cancellationToken);

            // Remove datas já armazenadas e possíveis repetições da resposta externa
            var newRates = importedRates
                .Where(rate =>
                    rate.Date >= startDate &&
                    rate.Date <= endDate &&
                    !existingDates.Contains(rate.Date))
                .GroupBy(rate => rate.Date)
                .Select(group => group.First())
                .ToList();

            await _repository.InsertIfMissingAsync(
                currencyFrom.Id,
                currencyTo.Id,
                newRates,
                cancellationToken);
        }

        IReadOnlyList<ExchangeRate> finalRates =
            Array.Empty<ExchangeRate>();

        // Realiza uma nova consulta para devolver dados antigos e recém inseridos
        if (currencyFrom is not null && currencyTo is not null)
        {
            finalRates = await _repository.GetRangeAsync(
                currencyFrom.Id,
                currencyTo.Id,
                startDate,
                endDate,
                cancellationToken);
        }

        return new ExchangeRateRangeResponse
        {
            From = from,
            To = to,
            StartDate = startDate,
            EndDate = endDate,
            Rates = finalRates
                .OrderBy(rate => rate.RateDate)
                .Select(rate => new ExchangeRateItemDto
                {
                    Date = rate.RateDate,
                    Rate = rate.Rate
                })
                .ToList()
        };
    }

    private static string NormalizeCurrency(string currency)
    {
        return (currency ?? string.Empty)
            .Trim()
            .ToUpperInvariant();
    }

    private static void ValidateRequest(
        string from,
        string to,
        DateOnly startDate,
        DateOnly endDate)
    {
        if (!IsValidCurrencyCode(from))
        {
            throw new RequestValidationException(
                "A moeda de origem deve possuir três letras.");
        }

        if (!IsValidCurrencyCode(to))
        {
            throw new RequestValidationException(
                "A moeda de destino deve possuir três letras.");
        }

        if (from == to)
        {
            throw new RequestValidationException(
                "As moedas de origem e destino devem ser diferentes.");
        }

        if (startDate > endDate)
        {
            throw new RequestValidationException(
                "A data inicial não pode ser posterior à data final.");
        }

        var numberOfDays =
            endDate.DayNumber - startDate.DayNumber + 1;

        if (numberOfDays > MaximumRangeDays)
        {
            throw new RequestValidationException(
                $"O intervalo máximo permitido é de {MaximumRangeDays} dias.");
        }

        var today = DateOnly.FromDateTime(DateTime.UtcNow);

        if (endDate > today)
        {
            throw new RequestValidationException(
                "A data final não pode estar no futuro.");
        }
    }

    private static bool IsValidCurrencyCode(string code)
    {
        // Aceita somente códigos formados por três letras maiúsculas
        return code.Length == 3 &&
               code.All(character =>
                   character is >= 'A' and <= 'Z');
    }

    private static IReadOnlyList<DateRange> BuildMissingRanges(
        DateOnly startDate,
        DateOnly endDate,
        HashSet<DateOnly> existingDates)
    {
        var missingDates = new List<DateOnly>();

        // Localiza cada data que ainda não possui cotação no banco
        for (var date = startDate;
             date <= endDate;
             date = date.AddDays(1))
        {
            if (!existingDates.Contains(date))
            {
                missingDates.Add(date);
            }
        }

        if (missingDates.Count == 0)
        {
            return Array.Empty<DateRange>();
        }

        var ranges = new List<DateRange>();
        var rangeStart = missingDates[0];
        var rangeEnd = missingDates[0];

        // Agrupa datas consecutivas para reduzir a quantidade de chamadas externas
        for (var index = 1; index < missingDates.Count; index++)
        {
            var currentDate = missingDates[index];

            if (currentDate == rangeEnd.AddDays(1))
            {
                rangeEnd = currentDate;
                continue;
            }

            ranges.Add(new DateRange(
                rangeStart,
                rangeEnd));

            rangeStart = currentDate;
            rangeEnd = currentDate;
        }

        // Inclui o último intervalo encontrado
        ranges.Add(new DateRange(
            rangeStart,
            rangeEnd));

        return ranges;
    }
}