namespace Finance.Domain.Models
{
	/// <summary>Situation of a statement on a given day.</summary>
	public enum StatementStatus : short
	{
		/// <summary>It has not closed: more purchases may enter.</summary>
		Open = 1,
		/// <summary>Closed, with something left to pay, and the payment date has not passed.</summary>
		Pending = 2,
		/// <summary>The payment date passed with something left to pay.</summary>
		Overdue = 3,
		/// <summary>Nothing left to pay.</summary>
		Paid = 4,
	}

	/// <summary>An instalment in a statement, with the purchase it belongs to.</summary>
	public sealed record StatementLine(CardPurchase Purchase, PurchaseInstalment Instalment)
	{
		/// <summary>The purchase appears for the first time.</summary>
		public bool IsNew => Instalment.Number == 1;
	}

	/// <summary>
	/// What a card bills on a statement date and how much of it is paid. Nothing is stored: it is computed from the notes,
	/// so the next statement has the next instalment of each purchase without any closing process (see docs/adr/0018).
	/// </summary>
	public sealed class CardStatement
	{
		/// <summary>Computes a statement.</summary>
		/// <param name="card">Card data, for its dates.</param>
		/// <param name="notes">Every note of the account.</param>
		/// <param name="closingDate">A statement date of the card.</param>
		public CardStatement(CreditCard card, IReadOnlyCollection<Note> notes, DateOnly closingDate)
		{
			ClosingDate = closingDate;
			PreviousClosingDate = card.PreviousClosingDate(closingDate);
			NextClosingDate = card.NextClosingDate(closingDate);
			PaymentDueDate = card.PaymentDueDate(closingDate);

			CardPurchase[] purchases = notes.Where(CardPurchase.IsPurchase).Select(note => new CardPurchase(note, card, notes)).ToArray();
			Lines = purchases.SelectMany(purchase => purchase.Instalments.Where(instalment => instalment.ClosingDate == closingDate).Select(instalment => new StatementLine(purchase, instalment))).ToArray();
			InstalmentsAmount = Lines.Sum(line => line.Instalment.Amount);
			Interest = Lines.Sum(line => line.Instalment.Interest);
			RegisteredInterest = notes.Where(note => note.InterestClosingDate == closingDate).Sum(note => note.Amount);

			decimal billedBefore = purchases.SelectMany(purchase => purchase.Instalments).Where(instalment => instalment.ClosingDate < closingDate).Sum(instalment => instalment.Total);
			// An early payment lowers the principal of future instalments, so it does not cover what statements billed; only
			// what found no principal left counts as an ordinary payment.
			(DateOnly Date, decimal Amount)[] payments = notes.Where(note => note.Type == NoteType.Credit && note.Prepayment is null)
				.Select(note => (note.Date, note.Amount))
				.Concat(purchases.SelectMany(purchase => purchase.Excess))
				.ToArray();
			PreviousBalance = billedBefore - payments.Where(payment => payment.Date <= closingDate).Sum(payment => payment.Amount);
			// A payment covers the oldest debt first, so a late one settles this statement before the next. What exceeds it is
			// a balance in favour in the next one.
			decimal laterPayments = payments.Where(payment => payment.Date > closingDate).Sum(payment => payment.Amount);
			Paid = Math.Min(laterPayments, Math.Max(0m, PreviousBalance + Total));
		}

		/// <summary>Day in which it closes.</summary>
		public DateOnly ClosingDate { get; }
		/// <summary>Date of the statement before this one.</summary>
		public DateOnly PreviousClosingDate { get; }
		/// <summary>Date of the statement after this one.</summary>
		public DateOnly NextClosingDate { get; }
		/// <summary>Last day to pay it.</summary>
		public DateOnly PaymentDueDate { get; }
		/// <summary>Instalments billed: new purchases and the ones that come from earlier statements.</summary>
		public IReadOnlyList<StatementLine> Lines { get; }
		/// <summary>Sum of the instalments, without interest.</summary>
		public decimal InstalmentsAmount { get; }
		/// <summary>Sum of the interest.</summary>
		public decimal Interest { get; }
		/// <summary>Total of the month: instalments plus interest.</summary>
		public decimal Total => InstalmentsAmount + Interest;
		/// <summary>Interest of this statement already charged to the balance of the card.</summary>
		public decimal RegisteredInterest { get; }
		/// <summary>
		/// What was left unpaid when it closed: opening debt plus earlier statements minus payments. Negative when the
		/// payments were ahead, and then it reduces what is left to pay.
		/// </summary>
		public decimal PreviousBalance { get; }
		/// <summary>Part of the payments received after it closed that covers it, at any later date.</summary>
		public decimal Paid { get; }
		/// <summary>What is left to pay, with what came from before.</summary>
		public decimal Pending => Math.Max(0m, PreviousBalance + Total - Paid);

		/// <summary>Tells whether it has closed: that happens at the end of its day.</summary>
		public bool IsClosed(DateOnly today) => today > ClosingDate;

		/// <summary>Situation on a given day.</summary>
		public StatementStatus Status(DateOnly today)
		{
			if (!IsClosed(today)) return StatementStatus.Open;
			if (Pending == 0m) return StatementStatus.Paid;
			return today > PaymentDueDate ? StatementStatus.Overdue : StatementStatus.Pending;
		}
	}
}
