namespace TesteJoaoSarafim.Application.DTOs;

// Representa um período que ainda precisa ser consultado
public sealed record DateRange(
    DateOnly StartDate,
    DateOnly EndDate);