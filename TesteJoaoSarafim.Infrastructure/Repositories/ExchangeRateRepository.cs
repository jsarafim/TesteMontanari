using Microsoft.EntityFrameworkCore;
using TesteJoaoSarafim.Application.DTOs;
using TesteJoaoSarafim.Application.Interfaces;
using TesteJoaoSarafim.Domain.Entities;
using TesteJoaoSarafim.Infrastructure.Persistence;
using System.Data;
using Microsoft.Data.SqlClient;

namespace TesteJoaoSarafim.Infrastructure.Repositories;

public sealed class ExchangeRateRepository
    : IExchangeRateRepository
{
    private readonly ApplicationDbContext _context;

    public ExchangeRateRepository(
        ApplicationDbContext context)
    {
        _context = context;
    }

    public Task<Currency?> FindCurrencyAsync(
        string code,
        CancellationToken cancellationToken)
    {
        // A consulta não precisa acompanhar alterações na entidade
        return _context.Currencies
            .AsNoTracking()
            .SingleOrDefaultAsync(
                currency => currency.Code == code,
                cancellationToken);
    }

    public async Task<Currency> GetOrCreateCurrencyAsync(
        string code,
        CancellationToken cancellationToken)
    {
        var existing = await _context.Currencies
            .AsNoTracking()
            .SingleOrDefaultAsync(
                currency => currency.Code == code,
                cancellationToken);

        if (existing is not null)
        {
            return existing;
        }

        // Os bloqueios evitam que duas requisições cadastrem a mesma moeda
        await _context.Database.ExecuteSqlInterpolatedAsync(
            $"""
            IF NOT EXISTS
            (
                SELECT 1
                FROM dbo.Currencies WITH (UPDLOCK, HOLDLOCK)
                WHERE Code = {code}
            )
            BEGIN
                INSERT INTO dbo.Currencies (Code)
                VALUES ({code});
            END
            """,
            cancellationToken);

        return await _context.Currencies
            .AsNoTracking()
            .SingleAsync(
                currency => currency.Code == code,
                cancellationToken);
    }

    public async Task<IReadOnlyList<ExchangeRate>> GetRangeAsync(
        int currencyFromId,
        int currencyToId,
        DateOnly startDate,
        DateOnly endDate,
        CancellationToken cancellationToken)
    {
        // Retorna somente as cotações do par e período solicitados
        return await _context.ExchangeRates
            .AsNoTracking()
            .Where(rate =>
                rate.CurrencyFromId == currencyFromId &&
                rate.CurrencyToId == currencyToId &&
                rate.RateDate >= startDate &&
                rate.RateDate <= endDate)
            .OrderBy(rate => rate.RateDate)
            .ToListAsync(cancellationToken);
    }

    public async Task InsertIfMissingAsync(
    int currencyFromId,
    int currencyToId,
    IEnumerable<ExternalExchangeRateDto> rates,
    CancellationToken cancellationToken)
    {
        const string sql =
            """
        IF NOT EXISTS
        (
            SELECT 1
            FROM dbo.ExchangeRates WITH (UPDLOCK, HOLDLOCK)
            WHERE RateDate = @RateDate
              AND CurrencyFromId = @CurrencyFromId
              AND CurrencyToId = @CurrencyToId
        )
        BEGIN
            INSERT INTO dbo.ExchangeRates
            (
                RateDate,
                CurrencyFromId,
                CurrencyToId,
                Rate
            )
            VALUES
            (
                @RateDate,
                @CurrencyFromId,
                @CurrencyToId,
                @Rate
            );
        END
        """;

        foreach (var item in rates)
        {
            var rateDateParameter = new SqlParameter(
                "@RateDate",
                SqlDbType.Date)
            {
                Value = item.Date.ToDateTime(TimeOnly.MinValue)
            };

            var currencyFromParameter = new SqlParameter(
                "@CurrencyFromId",
                SqlDbType.Int)
            {
                Value = currencyFromId
            };

            var currencyToParameter = new SqlParameter(
                "@CurrencyToId",
                SqlDbType.Int)
            {
                Value = currencyToId
            };

            // Define explicitamente a precisão usada na coluna do banco
            var rateParameter = new SqlParameter(
                "@Rate",
                SqlDbType.Decimal)
            {
                Precision = 19,
                Scale = 8,
                Value = item.Rate
            };

            var parameters = new object[]
            {
            rateDateParameter,
            currencyFromParameter,
            currencyToParameter,
            rateParameter
            };

            await _context.Database.ExecuteSqlRawAsync(
                sql,
                parameters,
                cancellationToken);
        }
    }
}