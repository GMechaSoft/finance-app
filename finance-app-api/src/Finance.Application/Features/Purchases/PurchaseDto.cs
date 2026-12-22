using Finance.Application.Features.Rates;
using Finance.Domain.Models;

namespace Finance.Application.Features.Purchases;

/// <summary>A purchase with its instalments, and what is pending today.</summary>
public sealed record PurchaseDto
{
	/// <summary>Id of the purchase: the one of its debit note.</summary>
	public Guid Id { get; init; }
	/// <summary>Account of the card.</summary>
	public Guid AccountId { get; init; }
	/// <summary>Date of the purchase.</summary>
	public DateOnly Date { get; init; }
	/// <summary>Description; <see langword="null"/> in a debit that was registered as a plain movement without comment.</summary>
	public string? Description { get; init; }
	/// <summary>Total value.</summary>
	public decimal Amount { get; init; }
	/// <summary>Number of instalments.</summary>
	public int InstalmentCount { get; init; }
	/// <summary>Rate in its two forms; <see langword="null"/> in a debit that was registered as a plain movement.</summary>
	public RateDto? Rate { get; init; }
	/// <summary>It is a cash advance.</summary>
	public bool IsAdvance { get; init; }
	/// <summary>Filing number; <see langword="null"/> if there is none.</summary>
	public string? FilingNumber { get; init; }
	/// <summary>Category; <see langword="null"/> if it is not classified.</summary>
	public Guid? CategoryId { get; init; }
	/// <summary>Concept; <see langword="null"/> if it has none.</summary>
	public Guid? ConceptId { get; init; }
	/// <summary>Value of each instalment, without interest.</summary>
	public decimal InstalmentAmount { get; init; }
	/// <summary>Instalments in statements already closed.</summary>
	public int BilledInstalments { get; init; }
	/// <summary>Total value minus the instalments already billed.</summary>
	public decimal Balance { get; init; }
	/// <summary>Interest of the whole purchase.</summary>
	public decimal TotalInterest { get; init; }
	/// <summary>Principal paid early.</summary>
	public decimal Prepaid { get; init; }
	/// <summary>Most that can be paid early today.</summary>
	public decimal PrepayableAmount { get; init; }

	/// <summary>Every instalment, in order.</summary>
	public required IReadOnlyList<PurchaseInstalment> Instalments { get; init; }

	internal static PurchaseDto From(CardPurchase purchase, DateOnly today)
	{
		Note note = purchase.Note;
		return new PurchaseDto
		{
			Id = note.Id,
			AccountId = note.AccountId,
			Date = note.Date,
			Description = note.Comment,
			Amount = note.Amount,
			InstalmentCount = note.InstalmentPlan?.InstalmentCount ?? 1,
			Rate = note.InstalmentPlan is { } plan ? new RateDto(plan.EffectiveAnnualRate, plan.MonthlyRate, plan.NominalAnnualRate) : null,
			IsAdvance = note.InstalmentPlan?.IsAdvance ?? false,
			FilingNumber = note.InstalmentPlan?.FilingNumber,
			CategoryId = note.CategoryId,
			ConceptId = note.ConceptId,
			InstalmentAmount = purchase.InstalmentAmount,
			BilledInstalments = purchase.BilledInstalments(today),
			Balance = purchase.OutstandingBalance(today),
			TotalInterest = purchase.TotalInterest,
			Instalments = purchase.Instalments,
			Prepaid = purchase.Prepaid,
			PrepayableAmount = purchase.PrepayableAt(today)
		};
	}
}
