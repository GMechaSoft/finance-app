using Finance.Data.Entities;
using Finance.Data.Sdk.Mappers;
using Finance.Domain.Models;

namespace Finance.Data.Mappers
{
	/// <summary>
	/// Converts between <see cref="Note"/> and <see cref="NoteEntity"/>.
	/// </summary>
	public sealed class NoteMapper : IEntityMapper<Note, NoteEntity>
	{
		/// <summary>Shared instance: the mapper has no state.</summary>
		public static readonly NoteMapper Instance = new();

		private NoteMapper()
		{
		}

		/// <inheritdoc />
		public NoteEntity ToEntity(Note model) => new()
		{
			Id = model.Id,
			Amount = model.Amount,
			Type = model.Type,
			Comment = model.Comment,
			Date = model.Date,
			AccountId = model.AccountId,
			CategoryId = model.CategoryId,
			ConceptId = model.ConceptId,
			TransferId = model.TransferId,
			CounterpartAccountId = model.CounterpartAccountId,
			InstalmentCount = model.InstalmentPlan?.InstalmentCount,
			MonthlyRate = model.InstalmentPlan?.MonthlyRate,
			IsAdvance = model.InstalmentPlan?.IsAdvance,
			FilingNumber = model.InstalmentPlan?.FilingNumber,
			InterestClosingDate = model.InterestClosingDate,
			PrepaymentEffect = model.Prepayment?.Effect,
			PrepaidNoteId = model.Prepayment?.PurchaseId
		};

		/// <inheritdoc />
		public Note ToModel(NoteEntity entity)
			=> new(entity.Id, entity.Amount, entity.Type, entity.Date, entity.Comment, entity.AccountId,
				entity.CategoryId, entity.ConceptId, entity.TransferId, entity.CounterpartAccountId, ToPlan(entity), entity.InterestClosingDate,
				entity.PrepaymentEffect is PrepaymentEffect effect ? new Prepayment(effect, entity.PrepaidNoteId) : null);

		/// <summary>A partial plan cannot be stored: the table has a check for it.</summary>
		private static InstalmentPlan? ToPlan(NoteEntity entity)
			=> entity is { InstalmentCount: int instalments, MonthlyRate: decimal rate, IsAdvance: bool isAdvance }
				? new InstalmentPlan(instalments, rate, isAdvance, entity.FilingNumber)
				: null;
	}
}
