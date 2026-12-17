using MediatR;

namespace Finance.Application.Features.Persons;

/// <summary>Registers a person for the authenticated user. <see cref="PersonInput.Id"/> is ignored.</summary>
public sealed record CreatePersonCommand : PersonInput, IRequest<PersonDto>;
