using MediatR;

namespace Finance.Application.Features.ScheduledMovements;

/// <summary>Changes every editable value of a pending plan of the authenticated user.</summary>
public sealed record UpdateScheduledMovementCommand : ScheduledMovementInput, IRequest<ScheduledMovementDto>;
