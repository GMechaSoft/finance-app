namespace Finance.Domain.Models
{
	/// <summary>An instalment of a purchase, billed in a statement.</summary>
	/// <param name="Number">Position in the plan, from 1.</param>
	/// <param name="ClosingDate">Date of the statement that bills it.</param>
	/// <param name="Balance">What was pending of the purchase before this instalment.</param>
	/// <param name="Amount">Part of the purchase that it pays.</param>
	/// <param name="Interest">Interest billed with it.</param>
	public sealed record PurchaseInstalment(int Number, DateOnly ClosingDate, decimal Balance, decimal Amount, decimal Interest)
	{
		/// <summary>What the statement charges: value plus interest.</summary>
		public decimal Total => Amount + Interest;
	}

	/// <summary>
	/// A purchase or cash advance: a debit note of a card, seen with the statement dates of the card. Nothing here is
	/// stored; everything is computed from the note and the card. A debit without <see cref="InstalmentPlan"/> (a fee, or a
	/// movement registered before) counts as a purchase of one instalment without interest.
	/// </summary>
	public sealed class CardPurchase
	{
		/// <summary>Days of the commercial month, used to take the part of a monthly rate.</summary>
		public const int DaysInMonth = 30;

		private readonly InstalmentPlan _plan;

		/// <summary>Computes the instalments of a purchase.</summary>
		/// <exception cref="ArgumentException">The note is not a debit of that card.</exception>
		public CardPurchase(Note note, CreditCard card)
		{
			if (note.AccountId != card.Id) throw new ArgumentException("The note belongs to another account.", nameof(note));
			if (!IsPurchase(note)) throw new ArgumentException("The note is not a purchase.", nameof(note));

			Note = note;
			_plan = note.InstalmentPlan ?? new InstalmentPlan(instalmentCount: 1, monthlyRate: 0m, isAdvance: false, filingNumber: null);
			// Rounded down, so the last instalment takes what is left and is never negative.
			InstalmentAmount = decimal.Round(note.Amount / _plan.InstalmentCount, Note.AmountMaxDecimals, MidpointRounding.ToZero);
			Instalments = ComputeInstalments(card).ToArray();
		}

		/// <summary>The debit note that holds its value, date and description.</summary>
		public Note Note { get; }
		/// <summary>Value of each instalment without interest. The last one also takes the cents lost to rounding.</summary>
		public decimal InstalmentAmount { get; }
		/// <summary>Every instalment, in order.</summary>
		public IReadOnlyList<PurchaseInstalment> Instalments { get; }
		/// <summary>Interest that the whole purchase costs.</summary>
		public decimal TotalInterest => Instalments.Sum(instalment => instalment.Interest);

		/// <summary>Tells whether a note of a card is a purchase: any debit, except the interest of a statement.</summary>
		public static bool IsPurchase(Note note) => note.Type == NoteType.Debit && note.InterestClosingDate is null;

		/// <summary>Instalments in statements already closed. A statement closes at the end of its day.</summary>
		public int BilledInstalments(DateOnly today) => Instalments.Count(instalment => instalment.ClosingDate < today);

		/// <summary>Value of the purchase minus the instalments already billed.</summary>
		public decimal OutstandingBalance(DateOnly today) => Note.Amount - Instalments.Where(instalment => instalment.ClosingDate < today).Sum(instalment => instalment.Amount);

		private IEnumerable<PurchaseInstalment> ComputeInstalments(CreditCard card)
		{
			DateOnly closingDate = card.ClosingDateFor(Note.Date);
			decimal balance = Note.Amount;
			for (int number = 1; number <= _plan.InstalmentCount; number++)
			{
				decimal amount = number == _plan.InstalmentCount ? balance : InstalmentAmount;
				yield return new PurchaseInstalment(number, closingDate, balance, amount, Interest(number, closingDate, balance));
				balance -= amount;
				closingDate = card.NextClosingDate(closingDate);
			}
		}

		private decimal Interest(int number, DateOnly closingDate, decimal balance)
		{
			if (_plan.InstalmentCount == 1 && !_plan.IsAdvance) return 0m;

			decimal interest = balance * _plan.MonthlyRate / 100m;
			if (number == 1) interest = interest * (closingDate.DayNumber - Note.Date.DayNumber) / DaysInMonth;
			return decimal.Round(interest, Note.AmountMaxDecimals, MidpointRounding.AwayFromZero);
		}
	}
}
