using AutoMapper;
using Finance.Application.Sdk.Validations;
using Finance.Domain.Models;
using Finance.Domain.Ports.Services;
using Finance.Domain.Sdk.Ports.Providers;
using MediatR;

namespace Finance.Application.Features.Notes;

internal sealed class CreateNoteCommandHandler : IRequestHandler<CreateNoteCommand, NoteDto>
{
	private readonly INoteService _noteService;
	private readonly ICurrentUserProvider _currentUser;
	private readonly IMapper _mapper;

	public CreateNoteCommandHandler(INoteService noteService, ICurrentUserProvider currentUser, IMapper mapper)
	{
		_noteService = noteService;
		_currentUser = currentUser;
		_mapper = mapper;
	}

	public async Task<NoteDto> Handle(CreateNoteCommand command, CancellationToken cancellationToken)
	{
		await new NoteValidationRules().ValidateAndThrowAsync(command, ValidationRuleSets.FOR_CREATE, cancellationToken);

		Note note = _mapper.Map<CreateNoteCommand, Note>(command);
		Note registered = await _noteService.CreateAsync(_currentUser.UserId, note, cancellationToken);
		return _mapper.Map<NoteDto>(registered);
	}
}
