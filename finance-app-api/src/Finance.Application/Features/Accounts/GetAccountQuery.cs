using MediatR;

namespace Finance.Application.Features.Accounts;

/// <summary>Gets an account by its id.</summary>
public sealed record GetAccountQuery(Guid Id) : IRequest<AccountDto>;
