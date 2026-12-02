namespace TesteJoaoSarafim.Application.Exceptions;

// Representa uma entrada que não atende as regras da consulta
public sealed class RequestValidationException : Exception
{
    public RequestValidationException(string message)
        : base(message)
    {
    }
}