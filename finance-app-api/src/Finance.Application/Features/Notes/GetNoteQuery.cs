using MediatR;

namespace Finance.Application.Features.Notes;

/// <summary>Gets a note by its id.</summary>
public sealed record GetNoteQuery(Guid Id) : IRequest<NoteDto>;
