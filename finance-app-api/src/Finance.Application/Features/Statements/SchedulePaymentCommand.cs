using Finance.Application.Features.ScheduledMovements;
using MediatR;

namespace Finance.Application.Features.Statements;

/// <summary>
/// Schedules the payment of a statement: a pending transfer to the card for what is left to pay, dated on its payment
/// due date, with no origin yet. Without <paramref name="Date"/>, the last statement closed.
/// </summary>
public sealed record SchedulePaymentCommand(Guid AccountId, DateOnly? Date) : IRequest<ScheduledMovementDto>;
