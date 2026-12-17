using AutoMapper;
using Finance.Application.Sdk.Validations;
using Finance.Domain.Models;
using Finance.Domain.Ports.Services;
using Finance.Domain.Sdk.Ports.Providers;
using MediatR;

namespace Finance.Application.Features.Accounts;

internal sealed class UpdateAccountCommandHandler : IRequestHandler<UpdateAccountCommand, AccountDto>
{
	private readonly IAccountService _accountService;
	private readonly ICurrentUserProvider _currentUser;
	private readonly IMapper _mapper;

	public UpdateAccountCommandHandler(IAccountService accountService, ICurrentUserProvider currentUser, IMapper mapper)
	{
		_accountService = accountService;
		_currentUser = currentUser;
		_mapper = mapper;
	}

	public async Task<AccountDto> Handle(UpdateAccountCommand command, CancellationToken cancellationToken)
	{
		await new AccountValidationRules().ValidateAndThrowAsync(command, ValidationRuleSets.FOR_UPDATE, cancellationToken);

		Account updated = await _accountService.UpdateAsync(
			_currentUser.UserId, command.Id, command.Name, command.Type, command.Currency, command.FinancialInstitutionId, command.CutoffDate, command.Remarks, cancellationToken);
		return _mapper.Map<AccountDto>(updated);
	}
}
