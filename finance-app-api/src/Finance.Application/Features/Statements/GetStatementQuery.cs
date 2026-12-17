using MediatR;

namespace Finance.Application.Features.Statements;

/// <summary>Gets the statement of a card that bills a date; without it, the last one closed.</summary>
public sealed record GetStatementQuery(Guid AccountId, DateOnly? Date) : IRequest<StatementDto>;
