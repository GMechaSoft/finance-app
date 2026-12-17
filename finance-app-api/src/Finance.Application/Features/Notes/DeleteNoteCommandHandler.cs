using Finance.Domain.Ports.Services;
using Finance.Domain.Sdk.Ports.Providers;
using MediatR;

namespace Finance.Application.Features.Notes;

internal sealed class DeleteNoteCommandHandler : IRequestHandler<DeleteNoteCommand>
{
	private readonly INoteService _noteService;
	private readonly ICurrentUserProvider _currentUser;

	public DeleteNoteCommandHandler(INoteService noteService, ICurrentUserProvider currentUser)
	{
		_noteService = noteService;
		_currentUser = currentUser;
	}

	public Task Handle(DeleteNoteCommand command, CancellationToken cancellationToken)
		=> _noteService.DeleteAsync(_currentUser.UserId, command.Id, cancellationToken);
}
