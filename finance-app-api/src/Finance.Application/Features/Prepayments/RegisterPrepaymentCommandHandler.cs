using AutoMapper;
using Finance.Application.Features.Notes;
using Finance.Application.Sdk.Validations;
using Finance.Domain.Models;
using Finance.Domain.Ports.Services;
using Finance.Domain.Sdk.Ports.Providers;
using MediatR;

namespace Finance.Application.Features.Prepayments;

internal sealed class RegisterPrepaymentCommandHandler : IRequestHandler<RegisterPrepaymentCommand, NoteDto>
{
	private readonly INoteService _noteService;
	private readonly ICurrentUserProvider _currentUser;
	private readonly IMapper _mapper;

	public RegisterPrepaymentCommandHandler(INoteService noteService, ICurrentUserProvider currentUser, IMapper mapper)
	{
		_noteService = noteService;
		_currentUser = currentUser;
		_mapper = mapper;
	}

	public async Task<NoteDto> Handle(RegisterPrepaymentCommand command, CancellationToken cancellationToken)
	{
		await new PrepaymentValidationRules().ValidateAndThrowAsync(command, ValidationRuleSets.ALL_EXCEPT_ID, cancellationToken);
		await new RegisterPrepaymentValidationRules().ValidateAndThrowAsync(command, ValidationRuleSets.FOR_CREATE, cancellationToken);

		Note prepayment = Note.ForPrepayment(command.AccountId, command.PurchaseId, command.Effect, command.Amount, command.Date, command.Comment);
		return _mapper.Map<NoteDto>(await _noteService.PrepayAsync(_currentUser.UserId, prepayment, command.SourceAccountId, cancellationToken));
	}
}
