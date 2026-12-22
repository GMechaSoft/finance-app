using Finance.Application.Sdk.Validations;
using Finance.Domain.Ports.Services;
using Finance.Domain.Sdk.Ports.Providers;
using MediatR;

namespace Finance.Application.Features.Prepayments;

internal sealed class PreviewPrepaymentQueryHandler : IRequestHandler<PreviewPrepaymentQuery, PrepaymentOptionsDto>
{
	private readonly IPrepaymentService _prepaymentService;
	private readonly ICurrentUserProvider _currentUser;

	public PreviewPrepaymentQueryHandler(IPrepaymentService prepaymentService, ICurrentUserProvider currentUser)
	{
		_prepaymentService = prepaymentService;
		_currentUser = currentUser;
	}

	public async Task<PrepaymentOptionsDto> Handle(PreviewPrepaymentQuery query, CancellationToken cancellationToken)
	{
		await new PrepaymentValidationRules().ValidateAndThrowAsync(query, ValidationRuleSets.ALL_EXCEPT_ID, cancellationToken);

		return PrepaymentOptionsDto.From(await _prepaymentService.PreviewAsync(_currentUser.UserId, query.AccountId, query.PurchaseId, query.Amount, query.Date, cancellationToken));
	}
}
