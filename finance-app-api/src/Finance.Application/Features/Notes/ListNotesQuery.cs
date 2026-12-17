using MediatR;

namespace Finance.Application.Features.Notes;

/// <summary>Gets every note of the authenticated user, or only those of <paramref name="AccountId"/> when it is given. Newest first.</summary>
public sealed record ListNotesQuery(Guid? AccountId = null) : IRequest<NoteDto[]>;
