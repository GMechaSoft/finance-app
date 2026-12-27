using Finance.Application.Sdk.Validations;
using Finance.Domain.Ports.Services;
using Finance.Domain.Sdk.Ports.Providers;
using MediatR;

namespace Finance.Application.Features.Loans;

internal sealed class PreviewPrepaymentQueryHandler : IRequestHandler<PreviewPrepaymentQuery, PrepaymentOptionsDto>
{
	private readonly ILoanService _loanService;
	private readonly ICurrentUserProvider _currentUser;

	public PreviewPrepaymentQueryHandler(ILoanService loanService, ICurrentUserProvider currentUser)
	{
		_loanService = loanService;
		_currentUser = currentUser;
	}

	public async Task<PrepaymentOptionsDto> Handle(PreviewPrepaymentQuery query, CancellationToken cancellationToken)
	{
		await new PrepaymentValidationRules().ValidateAndThrowAsync(query, ValidationRuleSets.ALL_EXCEPT_ID, cancellationToken);

		return PrepaymentOptionsDto.From(await _loanService.PreviewPrepaymentAsync(_currentUser.UserId, query.AccountId, query.Amount, query.Date, cancellationToken));
	}
}
