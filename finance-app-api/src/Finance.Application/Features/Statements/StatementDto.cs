using Finance.Domain.Models;

namespace Finance.Application.Features.Statements;

/// <summary>Statement of a card: what it bills and how much of it is paid.</summary>
public sealed record StatementDto
{
	/// <summary>Day in which it closes.</summary>
	public DateOnly ClosingDate { get; init; }
	/// <summary>Date of the statement before this one.</summary>
	public DateOnly PreviousClosingDate { get; init; }
	/// <summary>Date of the statement after this one.</summary>
	public DateOnly NextClosingDate { get; init; }
	/// <summary>Last day to pay it.</summary>
	public DateOnly PaymentDueDate { get; init; }
	/// <summary>Situation today.</summary>
	public StatementStatus Status { get; init; }
	/// <summary>Instalments billed, from the newest purchase to the oldest.</summary>
	public required IReadOnlyList<StatementInstalmentDto> Instalments { get; init; }
	/// <summary>Sum of the instalments, without interest.</summary>
	public decimal InstalmentsAmount { get; init; }
	/// <summary>Sum of the interest that the app computes for the instalments.</summary>
	public decimal Interest { get; init; }
	/// <summary>Total of the month: instalments plus the registered interest, or the computed one without it.</summary>
	public decimal Total { get; init; }
	/// <summary>Interest already charged to the balance of the card.</summary>
	public decimal RegisteredInterest { get; init; }
	/// <summary>Unpaid when it closed, from the opening debt and earlier statements; negative when the payments were ahead.</summary>
	public decimal PreviousBalance { get; init; }
	/// <summary>Part of the payments received after it closed that covers it, at any later date.</summary>
	public decimal Paid { get; init; }
	/// <summary>What is left to pay, with what came from before.</summary>
	public decimal Pending { get; init; }

	internal static StatementDto From(CardStatement statement, DateOnly today) => new()
	{
		ClosingDate = statement.ClosingDate,
		PreviousClosingDate = statement.PreviousClosingDate,
		NextClosingDate = statement.NextClosingDate,
		PaymentDueDate = statement.PaymentDueDate,
		Status = statement.Status(today),
		Instalments = statement.Lines.Select(StatementInstalmentDto.From).ToArray(),
		InstalmentsAmount = statement.InstalmentsAmount,
		Interest = statement.Interest,
		Total = statement.Total,
		RegisteredInterest = statement.RegisteredInterest,
		PreviousBalance = statement.PreviousBalance,
		Paid = statement.Paid,
		Pending = statement.Pending
	};
}

/// <summary>An instalment in a statement.</summary>
public sealed record StatementInstalmentDto
{
	/// <summary>Purchase it belongs to.</summary>
	public Guid PurchaseId { get; init; }
	/// <summary>Date of the purchase.</summary>
	public DateOnly Date { get; init; }
	/// <summary>Description of the purchase; <see langword="null"/> if it has none.</summary>
	public string? Description { get; init; }
	/// <summary>It is a new purchase: this is its first instalment.</summary>
	public bool IsNew { get; init; }
	/// <summary>Position of the instalment, from 1.</summary>
	public int Number { get; init; }
	/// <summary>Number of instalments of the purchase.</summary>
	public int InstalmentCount { get; init; }
	/// <summary>Value of the instalment, without interest.</summary>
	public decimal Amount { get; init; }
	/// <summary>Interest billed with it.</summary>
	public decimal Interest { get; init; }
	/// <summary>Value plus interest.</summary>
	public decimal Total { get; init; }
	/// <summary>What is left of the purchase for later statements.</summary>
	public decimal RemainingBalance { get; init; }

	/// <summary>Principal of this purchase paid early in the period.</summary>
	public decimal Prepaid { get; init; }

	internal static StatementInstalmentDto From(StatementLine line) => new()
	{
		PurchaseId = line.Purchase.Note.Id,
		Date = line.Purchase.Note.Date,
		Description = line.Purchase.Note.Comment,
		IsNew = line.IsNew,
		Number = line.Instalment.Number,
		InstalmentCount = line.Purchase.Instalments.Count,
		Amount = line.Instalment.Amount,
		Interest = line.Instalment.Interest,
		Total = line.Instalment.Total,
		RemainingBalance = line.Instalment.Balance - line.Instalment.Amount,
		Prepaid = line.Instalment.Prepaid
	};
}
