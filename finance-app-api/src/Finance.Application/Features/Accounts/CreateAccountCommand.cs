using MediatR;

namespace Finance.Application.Features.Accounts
{
	/// <summary>Creates an account with a balance of 0: what it starts with is a note that the user registers afterwards.</summary>
	public sealed record CreateAccountCommand : AccountInput, IRequest<AccountDto>;
}
