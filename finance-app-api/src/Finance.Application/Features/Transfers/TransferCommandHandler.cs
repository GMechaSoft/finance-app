using AutoMapper;
using Finance.Application.Features.Notes;
using Finance.Application.Sdk.Validations;
using Finance.Domain.Ports.Services;
using Finance.Domain.Sdk.Ports.Providers;
using Finance.Domain.Sdk.Validations;
using MediatR;

namespace Finance.Application.Features.Transfers;

internal sealed class TransferCommandHandler : IRequestHandler<TransferCommand, TransferDto>
{
	private readonly INoteService _noteService;
	private readonly ICurrentUserProvider _currentUser;
	private readonly IMapper _mapper;

	public TransferCommandHandler(INoteService noteService, ICurrentUserProvider currentUser, IMapper mapper)
	{
		_noteService = noteService;
		_currentUser = currentUser;
		_mapper = mapper;
	}

	public async Task<TransferDto> Handle(TransferCommand command, CancellationToken cancellationToken)
	{
		await new TransferValidationRules().ValidateAndThrowAsync(command, ValidationRuleSets.FOR_CREATE, cancellationToken);

		var (source, destination) = await _noteService.TransferAsync(
			_currentUser.UserId, Validated.Required(command.SourceAccountId), Validated.Required(command.DestinationAccountId),
			command.Amount, command.Date, command.Comment, cancellationToken);
		return new TransferDto { Source = _mapper.Map<NoteDto>(source), Destination = _mapper.Map<NoteDto>(destination) };
	}
}
