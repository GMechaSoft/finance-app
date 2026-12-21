using MediatR;

namespace Finance.Application.Features.ScheduledMovements;

/// <summary>Deletes a plan of the authenticated user. The note of a done plan stays.</summary>
public sealed record DeleteScheduledMovementCommand(Guid Id) : IRequest;
