using AutoMapper;
using Finance.Domain.Ports.Services;
using Finance.Domain.Sdk.Ports.Providers;
using MediatR;

namespace Finance.Application.Features.Accounts;

internal sealed class RecalculateAccountBalanceCommandHandler : IRequestHandler<RecalculateAccountBalanceCommand, AccountDto>
{
	private readonly IAccountService _accountService;
	private readonly ICurrentUserProvider _currentUser;
	private readonly IMapper _mapper;

	public RecalculateAccountBalanceCommandHandler(IAccountService accountService, ICurrentUserProvider currentUser, IMapper mapper)
	{
		_accountService = accountService;
		_currentUser = currentUser;
		_mapper = mapper;
	}

	public async Task<AccountDto> Handle(RecalculateAccountBalanceCommand command, CancellationToken cancellationToken)
		=> _mapper.Map<AccountDto>(await _accountService.RecalculateBalanceAsync(_currentUser.UserId, command.Id, cancellationToken));
}
