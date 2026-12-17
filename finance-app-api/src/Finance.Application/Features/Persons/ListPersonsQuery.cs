using MediatR;

namespace Finance.Application.Features.Persons;

/// <summary>Gets every person of the authenticated user.</summary>
public sealed record ListPersonsQuery : IRequest<PersonDto[]>;
