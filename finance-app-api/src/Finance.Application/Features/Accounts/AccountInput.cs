using Finance.Domain.Models;

namespace Finance.Application.Features.Accounts
{
	/// <summary>
	/// Account data received from the client. Any field may be missing (<see langword="null"/>): the validators and
	/// the domain report which ones are required, instead of the request carrying made-up defaults (a missing
	/// currency must not silently become the first one of the enum).
	/// </summary>
	public abstract record AccountInput
	{
		/// <summary>Account id; only used to update (the route sets it), ignored on create.</summary>
		public Guid Id { get; init; }
		/// <summary>Account name (required).</summary>
		public string? Name { get; init; }
		/// <summary>Account type (required); it decides whether the balance may go negative.</summary>
		public AccountType? Type { get; init; }
		/// <summary>Person that owns the account (required on create); ignored on update, the owner never changes.</summary>
		public Guid? PersonId { get; init; }
		/// <summary>Opening balance (required on create); ignored on update, the balance only moves through notes.</summary>
		public decimal? Balance { get; init; }
		/// <summary>Currency of the balance (required).</summary>
		public Currency? Currency { get; init; }
		/// <summary>Financial institution that holds the account (required).</summary>
		public Guid? FinancialInstitutionId { get; init; }
		/// <summary>Statement closing date (required).</summary>
		public DateOnly? CutoffDate { get; init; }
		/// <summary>Free-text remark (optional).</summary>
		public string? Remarks { get; init; }
	}
}
