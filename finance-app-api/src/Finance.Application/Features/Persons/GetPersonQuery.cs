using MediatR;

namespace Finance.Application.Features.Persons;

/// <summary>Gets a person by its id.</summary>
public sealed record GetPersonQuery(Guid Id) : IRequest<PersonDto>;
