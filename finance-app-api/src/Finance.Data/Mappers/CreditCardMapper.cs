using Finance.Data.Entities;
using Finance.Data.Sdk.Mappers;
using Finance.Domain.Models;

namespace Finance.Data.Mappers
{
	/// <summary>Converts between <see cref="CreditCard"/> and <see cref="CreditCardEntity"/>.</summary>
	public sealed class CreditCardMapper : IEntityMapper<CreditCard, CreditCardEntity>
	{
		/// <summary>Shared instance: the mapper has no state.</summary>
		public static readonly CreditCardMapper Instance = new();

		private CreditCardMapper()
		{
		}

		/// <inheritdoc />
		public CreditCardEntity ToEntity(CreditCard model) => new()
		{
			Id = model.Id,
			ClosingDay = model.ClosingDay,
			PaymentDueDay = model.PaymentDueDay,
			CreditLimit = model.CreditLimit,
			PurchaseRateAnnual = model.PurchaseRate.EffectiveAnnual,
			AdvanceRateAnnual = model.AdvanceRate.EffectiveAnnual
		};

		/// <inheritdoc />
		public CreditCard ToModel(CreditCardEntity entity)
			=> new(entity.Id, entity.ClosingDay, entity.PaymentDueDay, entity.CreditLimit,
				InterestRate.FromEffectiveAnnual(entity.PurchaseRateAnnual), InterestRate.FromEffectiveAnnual(entity.AdvanceRateAnnual));
	}
}
