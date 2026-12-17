using MediatR;

namespace Finance.Application.Features.Accounts
{
	/// <summary>Creates an account; <see cref="AccountInput.Balance"/> is its opening balance.</summary>
	public sealed record CreateAccountCommand : AccountInput, IRequest<AccountDto>;
}
