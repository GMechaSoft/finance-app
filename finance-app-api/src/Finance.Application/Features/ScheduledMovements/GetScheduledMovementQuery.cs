using MediatR;

namespace Finance.Application.Features.ScheduledMovements;

/// <summary>Gets a plan of the authenticated user.</summary>
public sealed record GetScheduledMovementQuery(Guid Id) : IRequest<ScheduledMovementDto>;
