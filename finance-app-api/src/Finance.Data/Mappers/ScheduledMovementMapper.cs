using Finance.Data.Entities;
using Finance.Data.Sdk.Mappers;
using Finance.Domain.Models;

namespace Finance.Data.Mappers
{
	/// <summary>Converts between <see cref="ScheduledMovement"/> and <see cref="ScheduledMovementEntity"/>.</summary>
	public sealed class ScheduledMovementMapper : IEntityMapper<ScheduledMovement, ScheduledMovementEntity>
	{
		/// <summary>Shared instance: the mapper has no state.</summary>
		public static readonly ScheduledMovementMapper Instance = new();

		private ScheduledMovementMapper()
		{
		}

		/// <inheritdoc />
		public ScheduledMovementEntity ToEntity(ScheduledMovement model) => new()
		{
			Id = model.Id,
			UserId = model.UserId,
			Kind = model.Kind,
			Date = model.Date,
			Amount = model.Amount,
			IsEstimate = model.IsEstimate,
			IsPreviousMonth = model.IsPreviousMonth,
			Comment = model.Comment,
			AccountId = model.AccountId,
			DestinationAccountId = model.DestinationAccountId,
			CategoryId = model.CategoryId,
			ConceptId = model.ConceptId,
			NoteId = model.NoteId,
			DoneDate = model.DoneDate
		};

		/// <inheritdoc />
		public ScheduledMovement ToModel(ScheduledMovementEntity entity) => new(
			entity.Id, entity.UserId, entity.Kind, entity.Date, entity.Amount, entity.IsEstimate, entity.IsPreviousMonth, entity.Comment,
			entity.AccountId, entity.DestinationAccountId, entity.CategoryId, entity.ConceptId, entity.NoteId, entity.DoneDate);
	}
}
