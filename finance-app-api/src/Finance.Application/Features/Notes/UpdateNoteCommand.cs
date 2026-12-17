using MediatR;

namespace Finance.Application.Features.Notes;

/// <summary>
/// Corrects a note and its effect on the balance. <see cref="NoteInput.AccountId"/> is ignored: a note never moves to another account.
/// </summary>
public sealed record UpdateNoteCommand : NoteInput, IRequest<NoteDto>;
