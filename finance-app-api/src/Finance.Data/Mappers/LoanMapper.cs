using Finance.Data.Entities;
using Finance.Data.Sdk.Mappers;
using Finance.Domain.Models;

namespace Finance.Data.Mappers
{
	/// <summary>Converts between <see cref="Loan"/> and <see cref="LoanEntity"/>.</summary>
	public sealed class LoanMapper : IEntityMapper<Loan, LoanEntity>
	{
		/// <summary>Shared instance: the mapper has no state.</summary>
		public static readonly LoanMapper Instance = new();

		private LoanMapper()
		{
		}

		/// <inheritdoc />
		public LoanEntity ToEntity(Loan model) => new()
		{
			Id = model.Id,
			Type = (short)model.Type,
			Principal = model.Principal,
			DisbursementDate = model.DisbursementDate,
			FirstPaymentDate = model.FirstPaymentDate,
			PaymentDay = model.PaymentDay,
			InstalmentCount = model.InstalmentCount,
			Method = (short)model.Method,
			RateAnnual = model.Rate.EffectiveAnnual,
			RateIndex = (short?)model.RateIndex,
			Spread = model.Spread,
			DayCountBasis = (short)model.DayCountBasis,
			RoundingDecimals = model.RoundingDecimals
		};

		/// <inheritdoc />
		public Loan ToModel(LoanEntity entity)
			=> new(entity.Id, (LoanType)entity.Type, entity.Principal, entity.DisbursementDate, entity.FirstPaymentDate, entity.PaymentDay,
				entity.InstalmentCount, (AmortizationMethod)entity.Method, InterestRate.FromEffectiveAnnual(entity.RateAnnual),
				(RateIndex?)entity.RateIndex, entity.Spread, (DayCountBasis)entity.DayCountBasis, entity.RoundingDecimals);
	}
}
