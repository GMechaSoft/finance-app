using AutoMapper;
using Finance.Application.Sdk.Validations;
using Finance.Domain.Models;
using Finance.Domain.Ports.Services;
using Finance.Domain.Sdk.Ports.Providers;
using MediatR;

namespace Finance.Application.Features.Accounts;

internal sealed class CreateAccountCommandHandler : IRequestHandler<CreateAccountCommand, AccountDto>
{
	private readonly IAccountService _accountService;
	private readonly ICurrentUserProvider _currentUser;
	private readonly IMapper _mapper;

	public CreateAccountCommandHandler(IAccountService accountService, ICurrentUserProvider currentUser, IMapper mapper)
	{
		_accountService = accountService;
		_currentUser = currentUser;
		_mapper = mapper;
	}

	public async Task<AccountDto> Handle(CreateAccountCommand command, CancellationToken cancellationToken)
	{
		await new AccountValidationRules().ValidateAndThrowAsync(command, ValidationRuleSets.FOR_CREATE, cancellationToken);

		Account account = _mapper.Map<CreateAccountCommand, Account>(command);
		Account registered = await _accountService.CreateAsync(_currentUser.UserId, account, cancellationToken);
		return _mapper.Map<AccountDto>(registered);
	}
}
