using Finance.Domain.Models;

namespace Finance.Application.Features.FinancialInstitutions;

/// <summary>An entry of the catalog of financial entities, as the API returns it.</summary>
public sealed record FinancialInstitutionDto
{
	/// <summary>Id to send as <c>financialInstitutionId</c> of an account.</summary>
	public Guid Id { get; init; }
	/// <summary>Name to show to the user.</summary>
	public required string Name { get; init; }
	/// <summary>Bank, digital wallet, cash or other.</summary>
	public FinancialInstitutionType Type { get; init; }
}
