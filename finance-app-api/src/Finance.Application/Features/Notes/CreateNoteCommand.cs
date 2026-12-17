using MediatR;

namespace Finance.Application.Features.Notes;

/// <summary>Registers a note and applies it to the balance of its account. <see cref="NoteInput.Id"/> is ignored.</summary>
public sealed record CreateNoteCommand : NoteInput, IRequest<NoteDto>;
