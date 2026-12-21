using Finance.Data.Sdk.Entities;
using Finance.Domain.Models;

namespace Finance.Data.Entities
{
	/// <summary>Table of scheduled movements. The provider layer configures it with the constants of <see cref="ScheduledMovement"/>.</summary>
	public sealed class ScheduledMovementEntity : IDomainEntity
	{
		/// <summary>Id column.</summary>
		public Guid Id { get; set; }
		/// <summary>UserId column: owner.</summary>
		public Guid UserId { get; set; }
		/// <summary>Kind column: income, expense or transfer.</summary>
		public ScheduledMovementKind Kind { get; set; }
		/// <summary>Date column: day it is expected.</summary>
		public DateOnly Date { get; set; }
		/// <summary>Amount column: planned amount.</summary>
		public decimal Amount { get; set; }
		/// <summary>IsEstimate column.</summary>
		public bool IsEstimate { get; set; }
		/// <summary>IsPreviousMonth column.</summary>
		public bool IsPreviousMonth { get; set; }
		/// <summary>Comment column; NULL when there is none.</summary>
		public string? Comment { get; set; }
		/// <summary>AccountId column; NULL while it is not decided.</summary>
		public Guid? AccountId { get; set; }
		/// <summary>DestinationAccountId column; NULL while it is not decided or when it is not a transfer.</summary>
		public Guid? DestinationAccountId { get; set; }
		/// <summary>CategoryId column; NULL if it is not classified.</summary>
		public Guid? CategoryId { get; set; }
		/// <summary>ConceptId column; NULL if it has no concept.</summary>
		public Guid? ConceptId { get; set; }
		/// <summary>NoteId column: note it produced; NULL while it is pending.</summary>
		public Guid? NoteId { get; set; }
		/// <summary>DoneDate column; NULL while it is pending.</summary>
		public DateOnly? DoneDate { get; set; }
	}
}
