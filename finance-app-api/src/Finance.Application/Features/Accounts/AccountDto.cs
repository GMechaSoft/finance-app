using Finance.Domain.Models;

namespace Finance.Application.Features.Accounts
{
	/// <summary>A stored account, as the API returns it.</summary>
	public sealed record AccountDto
	{
		/// <summary>Account id, assigned by persistence.</summary>
		public Guid Id { get; init; }
		/// <summary>Account name.</summary>
		public required string Name { get; init; }
		/// <summary>Account type; it decides whether the balance may go negative.</summary>
		public AccountType Type { get; init; }
		/// <summary>Person that owns the account.</summary>
		public Guid PersonId { get; init; }
		/// <summary>Current balance; it only moves through notes.</summary>
		public decimal Balance { get; init; }
		/// <summary>Opening balance.</summary>
		public decimal InitialBalance { get; init; }
		/// <summary>Currency of the balance.</summary>
		public Currency Currency { get; init; }
		/// <summary>Financial institution that holds the account.</summary>
		public Guid FinancialInstitutionId { get; init; }
		/// <summary>Statement closing date.</summary>
		public DateOnly CutoffDate { get; init; }
		/// <summary>Free-text remark; <see langword="null"/> if there is none.</summary>
		public string? Remarks { get; init; }
	}
}
