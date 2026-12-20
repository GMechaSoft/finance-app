using Finance.Domain.Models;

namespace Finance.Application.Features.Rates;

/// <summary>The same rate in its three forms, as percentages.</summary>
/// <param name="EffectiveAnnual">Effective annual rate (EA).</param>
/// <param name="Monthly">Monthly rate (MV).</param>
/// <param name="NominalAnnual">Nominal annual rate paid monthly (NMV): twelve times the monthly rate.</param>
public sealed record RateDto(decimal EffectiveAnnual, decimal Monthly, decimal NominalAnnual)
{
	internal static RateDto From(InterestRate rate) => new(rate.EffectiveAnnual, rate.Monthly, rate.NominalAnnual);
}
