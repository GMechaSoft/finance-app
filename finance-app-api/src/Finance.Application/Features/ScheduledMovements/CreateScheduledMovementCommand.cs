using MediatR;

namespace Finance.Application.Features.ScheduledMovements;

/// <summary>Stores a pending plan of the authenticated user. <see cref="ScheduledMovementInput.Id"/> is ignored.</summary>
public sealed record CreateScheduledMovementCommand : ScheduledMovementInput, IRequest<ScheduledMovementDto>;
