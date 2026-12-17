using MediatR;

namespace Finance.Application.Features.Persons;

/// <summary>Deletes a person that has no accounts.</summary>
public sealed record DeletePersonCommand(Guid Id) : IRequest;
