using AutoMapper;
using Finance.Domain.Ports.Services;
using Finance.Domain.Sdk.Ports.Providers;
using MediatR;

namespace Finance.Application.Features.Accounts;

internal sealed class GetAccountQueryHandler : IRequestHandler<GetAccountQuery, AccountDto>
{
	private readonly IAccountService _accountService;
	private readonly ICurrentUserProvider _currentUser;
	private readonly IMapper _mapper;

	public GetAccountQueryHandler(IAccountService accountService, ICurrentUserProvider currentUser, IMapper mapper)
	{
		_accountService = accountService;
		_currentUser = currentUser;
		_mapper = mapper;
	}

	public async Task<AccountDto> Handle(GetAccountQuery query, CancellationToken cancellationToken)
		=> _mapper.Map<AccountDto>(await _accountService.GetByIdAsync(_currentUser.UserId, query.Id, cancellationToken));
}
