using Finance.Domain.Models;

namespace Finance.Application.Features.ScheduledMovements
{
	/// <summary>A stored scheduled movement, as the API returns it.</summary>
	public sealed record ScheduledMovementDto
	{
		/// <summary>Id, assigned by persistence.</summary>
		public Guid Id { get; init; }
		/// <summary>Income, expense or transfer.</summary>
		public ScheduledMovementKind Kind { get; init; }
		/// <summary>Day it is expected.</summary>
		public DateOnly Date { get; init; }
		/// <summary>Planned amount; the real one is in its note once it is done.</summary>
		public decimal Amount { get; init; }
		/// <summary>The amount is not known yet.</summary>
		public bool IsEstimate { get; init; }
		/// <summary>It belongs to the previous period.</summary>
		public bool IsPreviousMonth { get; init; }
		/// <summary>Comment; <see langword="null"/> if there is none.</summary>
		public string? Comment { get; init; }
		/// <summary>Planned account (origin of a transfer); <see langword="null"/> while it is not decided.</summary>
		public Guid? AccountId { get; init; }
		/// <summary>Planned destination of a transfer; <see langword="null"/> while it is not decided or when it is not a transfer.</summary>
		public Guid? DestinationAccountId { get; init; }
		/// <summary>Category; <see langword="null"/> if it is not classified.</summary>
		public Guid? CategoryId { get; init; }
		/// <summary>Concept inside the category; <see langword="null"/> if it has none.</summary>
		public Guid? ConceptId { get; init; }
		/// <summary>Whether it was done.</summary>
		public bool IsDone { get; init; }
		/// <summary>Note it produced (the debit of a transfer); <see langword="null"/> while it is pending.</summary>
		public Guid? NoteId { get; init; }
		/// <summary>Day it was marked done; <see langword="null"/> while it is pending.</summary>
		public DateOnly? DoneDate { get; init; }
	}
}
