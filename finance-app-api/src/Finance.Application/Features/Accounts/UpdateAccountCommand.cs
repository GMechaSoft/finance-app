using MediatR;

namespace Finance.Application.Features.Accounts;

/// <summary>
/// Updates the editable data of an account. <see cref="AccountInput.PersonId"/> is ignored: the owner never changes.
/// The balance is not part of it: it only moves through notes.
/// </summary>
public sealed record UpdateAccountCommand : AccountInput, IRequest<AccountDto>;
