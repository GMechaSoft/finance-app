using Finance.Domain.Ports.Services;
using Finance.Domain.Sdk.Ports.Providers;
using MediatR;

namespace Finance.Application.Features.Loans;

internal sealed class GetLoanQueryHandler : IRequestHandler<GetLoanQuery, LoanDto?>
{
	private readonly ILoanService _loanService;
	private readonly ICurrentUserProvider _currentUser;

	public GetLoanQueryHandler(ILoanService loanService, ICurrentUserProvider currentUser)
	{
		_loanService = loanService;
		_currentUser = currentUser;
	}

	public async Task<LoanDto?> Handle(GetLoanQuery query, CancellationToken cancellationToken)
	{
		var (account, loan) = await _loanService.GetAsync(_currentUser.UserId, query.AccountId, cancellationToken);
		return loan is null ? null : LoanDto.From(account, loan);
	}
}
