using MediatR;

namespace Finance.Application.Features.FinancialInstitutions;

/// <summary>Gets the whole catalog of financial entities, ordered by type and then by name.</summary>
public sealed record ListFinancialInstitutionsQuery : IRequest<FinancialInstitutionDto[]>;
