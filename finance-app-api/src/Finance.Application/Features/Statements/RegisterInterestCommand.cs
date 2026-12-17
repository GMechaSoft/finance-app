using MediatR;

namespace Finance.Application.Features.Statements;

/// <summary>Charges the interest of a closed statement to the balance of the card. It can be repeated.</summary>
public sealed record RegisterInterestCommand(Guid AccountId, DateOnly? Date) : IRequest<StatementDto>;
