using Finance.Domain.Models;
using Finance.Domain.Ports.Services;
using Finance.Domain.Sdk.Ports.Providers;
using MediatR;

namespace Finance.Application.Features.Loans;

internal sealed class GetLoanScheduleQueryHandler : IRequestHandler<GetLoanScheduleQuery, LoanScheduleDto>
{
	private readonly ILoanService _loanService;
	private readonly INoteService _noteService;
	private readonly ICurrentUserProvider _currentUser;

	public GetLoanScheduleQueryHandler(ILoanService loanService, INoteService noteService, ICurrentUserProvider currentUser)
	{
		_loanService = loanService;
		_noteService = noteService;
		_currentUser = currentUser;
	}

	public async Task<LoanScheduleDto> Handle(GetLoanScheduleQuery query, CancellationToken cancellationToken)
	{
		var (_, loan) = await _loanService.GetRequiredAsync(_currentUser.UserId, query.AccountId, cancellationToken);
		Note[] notes = await _noteService.ListAsync(_currentUser.UserId, query.AccountId, cancellationToken);
		return LoanScheduleDto.From(new AmortizationSchedule(loan, notes));
	}
}
