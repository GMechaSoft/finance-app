using MediatR;

namespace Finance.Application.Features.Notas;

/// <summary>Deletes a note and removes its effect from the balance of its account.</summary>
public sealed record EliminarNotaContableCommand(Guid Id) : IRequest;
