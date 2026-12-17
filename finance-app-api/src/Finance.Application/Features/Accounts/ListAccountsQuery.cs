using MediatR;

namespace Finance.Application.Features.Accounts;

/// <summary>Gets every account of the authenticated user, or only those of <paramref name="PersonId"/> when it is given.</summary>
public sealed record ListAccountsQuery(Guid? PersonId = null) : IRequest<AccountDto[]>;
