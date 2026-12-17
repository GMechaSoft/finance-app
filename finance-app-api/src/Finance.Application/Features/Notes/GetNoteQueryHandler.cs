using AutoMapper;
using Finance.Domain.Ports.Services;
using Finance.Domain.Sdk.Ports.Providers;
using MediatR;

namespace Finance.Application.Features.Notes;

internal sealed class GetNoteQueryHandler : IRequestHandler<GetNoteQuery, NoteDto>
{
	private readonly INoteService _noteService;
	private readonly ICurrentUserProvider _currentUser;
	private readonly IMapper _mapper;

	public GetNoteQueryHandler(INoteService noteService, ICurrentUserProvider currentUser, IMapper mapper)
	{
		_noteService = noteService;
		_currentUser = currentUser;
		_mapper = mapper;
	}

	public async Task<NoteDto> Handle(GetNoteQuery query, CancellationToken cancellationToken)
		=> _mapper.Map<NoteDto>(await _noteService.GetByIdAsync(_currentUser.UserId, query.Id, cancellationToken));
}
