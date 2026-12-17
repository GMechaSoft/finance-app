using MediatR;

namespace Finance.Application.Features.Notes;

/// <summary>Deletes a note and removes its effect from the balance of its account.</summary>
public sealed record DeleteNoteCommand(Guid Id) : IRequest;
