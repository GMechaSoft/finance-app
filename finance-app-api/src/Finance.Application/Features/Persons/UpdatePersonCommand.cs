using MediatR;

namespace Finance.Application.Features.Persons;

/// <summary>Updates the names of a person.</summary>
public sealed record UpdatePersonCommand : PersonInput, IRequest<PersonDto>;
