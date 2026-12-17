using MediatR;

namespace Finance.Application.Features.Accounts;

/// <summary>
/// Updates the editable data of an account. <see cref="AccountInput.PersonId"/> and
/// <see cref="AccountInput.Balance"/> are ignored: the owner never changes and the balance only moves through notes.
/// </summary>
public sealed record UpdateAccountCommand : AccountInput, IRequest<AccountDto>;
