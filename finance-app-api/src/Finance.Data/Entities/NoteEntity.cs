using Finance.Data.Sdk.Entities;
using Finance.Domain.Models;

namespace Finance.Data.Entities
{
	/// <summary>
	/// Table of notes. The provider layer configures its constraints with the constants of
	/// <see cref="Note"/>.
	/// </summary>
	public sealed class NoteEntity : IDomainEntity
	{
		/// <summary>Id column.</summary>
		public Guid Id { get; set; }
		/// <summary>Amount column.</summary>
		public decimal Amount { get; set; }
		/// <summary>Type column.</summary>
		public NoteType Type { get; set; }
		/// <summary>Comment column.</summary>
		public string? Comment { get; set; }
		/// <summary>Date column.</summary>
		public DateOnly Date { get; set; }
		/// <summary>AccountId column.</summary>
		public Guid AccountId { get; set; }
		/// <summary>CategoryId column; NULL if it is not classified.</summary>
		public Guid? CategoryId { get; set; }
		/// <summary>ConceptId column; NULL if it has none.</summary>
		public Guid? ConceptId { get; set; }
		/// <summary>TransferId column, the same in both notes of a transfer; NULL if it is not part of one.</summary>
		public Guid? TransferId { get; set; }
		/// <summary>CounterpartAccountId column: account of the other note of the transfer; NULL if it is not part of one.</summary>
		public Guid? CounterpartAccountId { get; set; }
		/// <summary>InstalmentCount column. The four columns of the instalment plan are NULL when the note has none.</summary>
		public int? InstalmentCount { get; set; }
		/// <summary>MonthlyRate column: percentage.</summary>
		public decimal? MonthlyRate { get; set; }
		/// <summary>IsAdvance column.</summary>
		public bool? IsAdvance { get; set; }
		/// <summary>FilingNumber column; also NULL when the plan has no filing number.</summary>
		public string? FilingNumber { get; set; }
		/// <summary>InterestClosingDate column: statement whose interest the note charges; NULL in any other note.</summary>
		public DateOnly? InterestClosingDate { get; set; }
		/// <summary>PrepaymentEffect column: set on an early payment of principal; NULL in any other note.</summary>
		public PrepaymentEffect? PrepaymentEffect { get; set; }
		/// <summary>PrepaidNoteId column: card purchase an early payment pays; NULL on a loan and in any other note.</summary>
		public Guid? PrepaidNoteId { get; set; }
	}
}
