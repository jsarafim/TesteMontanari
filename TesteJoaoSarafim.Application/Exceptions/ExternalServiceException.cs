namespace TesteJoaoSarafim.Application.Exceptions;

// Representa uma falha ao acessar ou interpretar um serviço externo
public sealed class ExternalServiceException : Exception
{
    public ExternalServiceException(string message)
        : base(message)
    {
    }

    // Mantém a exceção original para facilitar a análise nos logs
    public ExternalServiceException(
        string message,
        Exception innerException)
        : base(message, innerException)
    {
    }
}