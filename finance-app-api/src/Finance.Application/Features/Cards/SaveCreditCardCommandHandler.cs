using Finance.Application.Sdk.Validations;
using Finance.Domain.Ports.Services;
using Finance.Domain.Sdk.Ports;
using Finance.Domain.Sdk.Ports.Providers;
using MediatR;

namespace Finance.Application.Features.Cards;

internal sealed class SaveCreditCardCommandHandler : IRequestHandler<SaveCreditCardCommand, CreditCardDto>
{
	private readonly ICreditCardService _creditCardService;
	private readonly ICurrentUserProvider _currentUser;
	private readonly IDateTimeProvider _clock;

	public SaveCreditCardCommandHandler(ICreditCardService creditCardService, ICurrentUserProvider currentUser, IDateTimeProvider clock)
	{
		_creditCardService = creditCardService;
		_currentUser = currentUser;
		_clock = clock;
	}

	public async Task<CreditCardDto> Handle(SaveCreditCardCommand command, CancellationToken cancellationToken)
	{
		await new CreditCardValidationRules().ValidateAndThrowAsync(command, ValidationRuleSets.FOR_CREATE, cancellationToken);

		var (account, card) = await _creditCardService.SaveAsync(
			_currentUser.UserId, command.AccountId, command.ClosingDay, command.PaymentDueDay, command.CreditLimit, command.PurchaseRate, command.AdvanceRate, cancellationToken);
		return CreditCardDto.From(account, card, DateOnly.FromDateTime(_clock.Today));
	}
}
