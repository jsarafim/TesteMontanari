using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.OpenApi;
using Serilog;
using TesteJoaoSarafim.Api.Middleware;
using TesteJoaoSarafim.Application.Interfaces;
using TesteJoaoSarafim.Application.Services;
using TesteJoaoSarafim.Infrastructure.ExternalServices;
using TesteJoaoSarafim.Infrastructure.Options;
using TesteJoaoSarafim.Infrastructure.Persistence;
using TesteJoaoSarafim.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .WriteTo.File(
        "logs/exchange-rates-.txt",
        rollingInterval: RollingInterval.Day,
        retainedFileCountLimit: 7)
    .CreateLogger();

builder.Host.UseSerilog();

var connectionString =
    builder.Configuration.GetConnectionString(
        "DefaultConnection")
    ?? throw new InvalidOperationException(
        "A connection string DefaultConnection " +
        "não foi configurada.");

builder.Services.AddDbContext<ApplicationDbContext>(
    options =>
    {
        options.UseSqlServer(
            connectionString,
            sqlOptions =>
            {
                sqlOptions.EnableRetryOnFailure(
                    maxRetryCount: 3,
                    maxRetryDelay: TimeSpan.FromSeconds(5),
                    errorNumbersToAdd: null);
            });
    });

builder.Services
    .AddOptions<FrankfurterOptions>()
    .Bind(
        builder.Configuration.GetSection(
            FrankfurterOptions.SectionName))
    .Validate(
        options =>
            Uri.TryCreate(
                options.BaseUrl,
                UriKind.Absolute,
                out _),
        "A URL da Frankfurter é inválida.")
    .Validate(
        options => options.TimeoutSeconds > 0,
        "O timeout deve ser maior que zero.")
    .ValidateOnStart();

builder.Services.AddScoped<
    IExchangeRateRepository,
    ExchangeRateRepository>();

builder.Services.AddScoped<
    IExchangeRateService,
    ExchangeRateService>();

builder.Services.AddHttpClient<
    IFrankfurterClient,
    FrankfurterClient>(
    (serviceProvider, httpClient) =>
    {
        var options = serviceProvider
            .GetRequiredService<
                IOptions<FrankfurterOptions>>()
            .Value;

        httpClient.BaseAddress =
            new Uri(options.BaseUrl);

        httpClient.Timeout =
            TimeSpan.FromSeconds(
                options.TimeoutSeconds);

        httpClient.DefaultRequestHeaders.UserAgent.ParseAdd(
            "ExchangeRates/1.0");
    });

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc(
        "v1",
        new OpenApiInfo
        {
            Title = "Exchange Rates API",
            Version = "v1",
            Description =
                "Consulta e armazenamento de cotações cambiais."
        });
});

var app = builder.Build();

app.UseMiddleware<ExceptionMiddleware>();

app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();

app.MapControllers();

app.Run();