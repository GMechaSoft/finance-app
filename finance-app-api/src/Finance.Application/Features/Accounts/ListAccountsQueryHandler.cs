using AutoMapper;
using Finance.Domain.Ports.Services;
using Finance.Domain.Sdk.Ports.Providers;
using MediatR;

namespace Finance.Application.Features.Accounts;

internal sealed class ListAccountsQueryHandler : IRequestHandler<ListAccountsQuery, AccountDto[]>
{
	private readonly IAccountService _accountService;
	private readonly ICurrentUserProvider _currentUser;
	private readonly IMapper _mapper;

	public ListAccountsQueryHandler(IAccountService accountService, ICurrentUserProvider currentUser, IMapper mapper)
	{
		_accountService = accountService;
		_currentUser = currentUser;
		_mapper = mapper;
	}

	public async Task<AccountDto[]> Handle(ListAccountsQuery query, CancellationToken cancellationToken)
		=> _mapper.Map<AccountDto[]>(await _accountService.ListAsync(_currentUser.UserId, query.PersonId, cancellationToken));
}
