namespace TesteJoaoSarafim.Application.Exceptions;

// Indica que uma das moedas não é aceita pela API de cotações
public sealed class CurrencyNotSupportedException : Exception
{
    public CurrencyNotSupportedException(string message)
        : base(message)
    {
    }
}