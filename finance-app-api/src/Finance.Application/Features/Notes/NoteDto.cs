using Finance.Domain.Models;

namespace Finance.Application.Features.Notes
{
	/// <summary>A stored note, as the API returns it.</summary>
	public sealed record NoteDto
	{
		/// <summary>Note id, assigned by persistence.</summary>
		public Guid Id { get; init; }
		/// <summary>Amount: greater than zero, with at most two decimals.</summary>
		public decimal Amount { get; init; }
		/// <summary>A credit adds the amount to the account balance; a debit subtracts it.</summary>
		public NoteType Type { get; init; }
		/// <summary>Date of the movement.</summary>
		public DateOnly Date { get; init; }
		/// <summary>Comment; <see langword="null"/> if there is none.</summary>
		public string? Comment { get; init; }
		/// <summary>Account the note belongs to.</summary>
		public Guid AccountId { get; init; }
		/// <summary>Category; <see langword="null"/> if it is not classified.</summary>
		public Guid? CategoryId { get; init; }
		/// <summary>Concept inside the category; <see langword="null"/> if it has none.</summary>
		public Guid? ConceptId { get; init; }
		/// <summary>Same value in the two notes of a transfer; <see langword="null"/> if it is not part of one.</summary>
		public Guid? TransferId { get; init; }
		/// <summary>Account of the other note of the transfer; <see langword="null"/> if it is not part of one.</summary>
		public Guid? CounterpartAccountId { get; init; }
		/// <summary>Instalments of a card purchase, which is always a debit; <see langword="null"/> in any other note.</summary>
		public int? InstalmentCount { get; init; }

		/// <summary>Set on an extra payment to the principal of a loan; null on any other note.</summary>
		public PrepaymentEffect? PrepaymentEffect { get; init; }
	}
}
