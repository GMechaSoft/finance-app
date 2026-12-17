using AutoMapper;
using Finance.Application.Sdk.Validations;
using Finance.Domain.Models;
using Finance.Domain.Ports.Services;
using Finance.Domain.Sdk.Ports.Providers;
using MediatR;

namespace Finance.Application.Features.Notes;

internal sealed class UpdateNoteCommandHandler : IRequestHandler<UpdateNoteCommand, NoteDto>
{
	private readonly INoteService _noteService;
	private readonly ICurrentUserProvider _currentUser;
	private readonly IMapper _mapper;

	public UpdateNoteCommandHandler(INoteService noteService, ICurrentUserProvider currentUser, IMapper mapper)
	{
		_noteService = noteService;
		_currentUser = currentUser;
		_mapper = mapper;
	}

	public async Task<NoteDto> Handle(UpdateNoteCommand command, CancellationToken cancellationToken)
	{
		await new NoteValidationRules().ValidateAndThrowAsync(command, ValidationRuleSets.FOR_UPDATE, cancellationToken);

		Note updated = await _noteService.UpdateAsync(
			_currentUser.UserId, command.Id, command.Amount, command.Type, command.Date, command.Comment, command.CategoryId, command.ConceptId, plan: null, cancellationToken);
		return _mapper.Map<NoteDto>(updated);
	}
}
