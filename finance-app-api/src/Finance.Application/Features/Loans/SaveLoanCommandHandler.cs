using Finance.Application.Sdk.Validations;
using Finance.Domain.Ports.Services;
using Finance.Domain.Sdk.Ports.Providers;
using MediatR;

namespace Finance.Application.Features.Loans;

internal sealed class SaveLoanCommandHandler : IRequestHandler<SaveLoanCommand, LoanDto>
{
	private readonly ILoanService _loanService;
	private readonly ICurrentUserProvider _currentUser;

	public SaveLoanCommandHandler(ILoanService loanService, ICurrentUserProvider currentUser)
	{
		_loanService = loanService;
		_currentUser = currentUser;
	}

	public async Task<LoanDto> Handle(SaveLoanCommand command, CancellationToken cancellationToken)
	{
		await new LoanValidationRules().ValidateAndThrowAsync(command, ValidationRuleSets.FOR_CREATE, cancellationToken);

		var (account, loan) = await _loanService.SaveAsync(_currentUser.UserId, command.AccountId, command.ToInput(), cancellationToken);
		return LoanDto.From(account, loan);
	}
}
