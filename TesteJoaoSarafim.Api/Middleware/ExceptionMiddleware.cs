using Microsoft.AspNetCore.Mvc;
using TesteJoaoSarafim.Application.Exceptions;

namespace TesteJoaoSarafim.Api.Middleware;

public sealed class ExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionMiddleware> _logger;

    public ExceptionMiddleware(
        RequestDelegate next,
        ILogger<ExceptionMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (OperationCanceledException)
            when (context.RequestAborted.IsCancellationRequested)
        {
            _logger.LogInformation(
                "A requisição foi cancelada pelo cliente.");
        }
        catch (Exception exception)
        {
            await HandleExceptionAsync(context, exception);
        }
    }

    private async Task HandleExceptionAsync(
        HttpContext context,
        Exception exception)
    {
        var statusCode = exception switch
        {
            RequestValidationException =>
                StatusCodes.Status400BadRequest,

            CurrencyNotSupportedException =>
                StatusCodes.Status422UnprocessableEntity,

            ExternalServiceException =>
                StatusCodes.Status502BadGateway,

            _ => StatusCodes.Status500InternalServerError
        };

        if (statusCode >= 500)
        {
            _logger.LogError(
                exception,
                "Erro ao processar {Method} {Path}.",
                context.Request.Method,
                context.Request.Path);
        }
        else
        {
            _logger.LogWarning(
                "Requisição recusada em {Method} {Path}: {Message}",
                context.Request.Method,
                context.Request.Path,
                exception.Message);
        }

        var message = statusCode ==
                      StatusCodes.Status500InternalServerError
            ? "Não foi possível concluir a operação."
            : exception.Message;

        var problem = new ProblemDetails
        {
            Status = statusCode,
            Title = GetTitle(statusCode),
            Detail = message,
            Instance = context.Request.Path
        };

        problem.Extensions["traceId"] =
            context.TraceIdentifier;

        context.Response.StatusCode = statusCode;
        context.Response.ContentType =
            "application/problem+json";

        await context.Response.WriteAsJsonAsync(problem);
    }

    private static string GetTitle(int statusCode)
    {
        return statusCode switch
        {
            StatusCodes.Status400BadRequest =>
                "Requisição inválida",

            StatusCodes.Status422UnprocessableEntity =>
                "Moeda não suportada",

            StatusCodes.Status502BadGateway =>
                "Erro no serviço de cotações",

            _ => "Erro interno"
        };
    }
}
