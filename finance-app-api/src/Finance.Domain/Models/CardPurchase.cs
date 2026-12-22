namespace Finance.Domain.Models
{
	/// <summary>An instalment of a purchase, billed in a statement.</summary>
	/// <param name="Number">Position in the plan, from 1.</param>
	/// <param name="ClosingDate">Date of the statement that bills it.</param>
	/// <param name="Balance">What was pending of the purchase before this instalment.</param>
	/// <param name="Amount">Part of the purchase that it pays.</param>
	/// <param name="Interest">Interest billed with it, including what the principal paid early earned until it was paid.</param>
	/// <param name="Prepaid">Principal paid early in its period, already out of <paramref name="Balance"/>.</param>
	public sealed record PurchaseInstalment(int Number, DateOnly ClosingDate, decimal Balance, decimal Amount, decimal Interest, decimal Prepaid = 0m)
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
		private readonly Note[] _prepayments;
		private readonly List<(DateOnly Date, decimal Amount)> _excess = [];

		/// <summary>Computes the instalments of a purchase.</summary>
		/// <param name="note">The debit note of the purchase.</param>
		/// <param name="card">Its card.</param>
		/// <param name="notes">Notes of the card; only the early payments of this purchase are read.</param>
		/// <exception cref="ArgumentException">The note is not a debit of that card.</exception>
		public CardPurchase(Note note, CreditCard card, IEnumerable<Note>? notes = null)
		{
			if (note.AccountId != card.Id) throw new ArgumentException("The note belongs to another account.", nameof(note));
			if (!IsPurchase(note)) throw new ArgumentException("The note is not a purchase.", nameof(note));

			Note = note;
			_plan = note.InstalmentPlan ?? new InstalmentPlan(instalmentCount: 1, monthlyRate: 0m, isAdvance: false, filingNumber: null);
			_prepayments = (notes ?? [])
				.Where(other => other.Prepayment is { PurchaseId: Guid purchaseId } && purchaseId == note.Id)
				.OrderBy(other => other.Date)
				.ToArray();
			// Rounded down, so the last instalment takes what is left and is never negative.
			InstalmentAmount = RoundDown(note.Amount / _plan.InstalmentCount);
			Instalments = ComputeInstalments(card);
		}

		/// <summary>The debit note that holds its value, date and description.</summary>
		public Note Note { get; }
		/// <summary>
		/// Value of each instalment without interest, after the early payments. The last one also takes the cents lost to
		/// rounding.
		/// </summary>
		public decimal InstalmentAmount { get; private set; }
		/// <summary>Every instalment, in order.</summary>
		public IReadOnlyList<PurchaseInstalment> Instalments { get; }
		/// <summary>Interest that the whole purchase costs.</summary>
		public decimal TotalInterest => Instalments.Sum(instalment => instalment.Interest);
		/// <summary>Principal paid early.</summary>
		public decimal Prepaid => Instalments.Sum(instalment => instalment.Prepaid);
		/// <summary>
		/// Parts of early payments that found no principal left (the dates of the card changed afterwards): they count as
		/// ordinary payments.
		/// </summary>
		public IReadOnlyList<(DateOnly Date, decimal Amount)> Excess => _excess;

		/// <summary>Tells whether a note of a card is a purchase: any debit, except the interest of a statement.</summary>
		public static bool IsPurchase(Note note) => note.Type == NoteType.Debit && note.InterestClosingDate is null;

		/// <summary>Instalments in statements already closed. A statement closes at the end of its day.</summary>
		public int BilledInstalments(DateOnly today) => Instalments.Count(instalment => instalment.ClosingDate < today);

		/// <summary>Value of the purchase minus the instalments already billed and what was paid early.</summary>
		public decimal OutstandingBalance(DateOnly today)
			=> Note.Amount - Billed(today) - _prepayments.Where(prepayment => prepayment.Date <= today).Sum(prepayment => prepayment.Amount)
				+ _excess.Where(excess => excess.Date <= today).Sum(excess => excess.Amount);

		/// <summary>Most that can be paid early on a date: what no statement has billed and no other payment took.</summary>
		public decimal PrepayableAt(DateOnly date) => Math.Max(0m, Note.Amount - Billed(date) - Prepaid);

		/// <summary>What is left to pay from a date on.</summary>
		public PlanOutlook OutlookFrom(DateOnly date)
		{
			PurchaseInstalment[] future = Instalments.Where(instalment => instalment.ClosingDate >= date).ToArray();
			PurchaseInstalment[] paying = future.Where(instalment => instalment.Amount > 0m).ToArray();
			return new PlanOutlook(paying.Length, paying.FirstOrDefault()?.Amount ?? 0m, future.Sum(instalment => instalment.Interest), paying.LastOrDefault()?.ClosingDate);
		}

		private decimal Billed(DateOnly date) => Instalments.Where(instalment => instalment.ClosingDate < date).Sum(instalment => instalment.Amount);

		private PurchaseInstalment[] ComputeInstalments(CreditCard card)
		{
			var instalments = new List<PurchaseInstalment>();
			DateOnly closingDate = card.ClosingDateFor(Note.Date);
			DateOnly periodStart = Note.Date;
			decimal balance = Note.Amount;
			int remaining = _plan.InstalmentCount;
			int next = 0;
			for (int number = 1; balance > 0m; number++)
			{
				decimal prepaid = 0m;
				decimal accrued = 0m;
				for (; next < _prepayments.Length && _prepayments[next].Date <= closingDate; next++)
				{
					Note prepayment = _prepayments[next];
					decimal principal = Math.Min(prepayment.Amount, balance);
					if (principal < prepayment.Amount) _excess.Add((prepayment.Date, prepayment.Amount - principal));
					balance -= principal;
					prepaid += principal;
					// What was paid early earns interest only until the day it was paid.
					int days = Math.Max(0, prepayment.Date.DayNumber - periodStart.DayNumber);
					accrued += principal * _plan.MonthlyRate / 100m * (number == 1 ? days : Math.Min(days, DaysInMonth)) / DaysInMonth;
					if (prepayment.Prepayment!.Effect == PrepaymentEffect.ReduceInstalment) InstalmentAmount = RoundDown(balance / remaining);
				}

				decimal amount = remaining <= 1 || balance <= InstalmentAmount ? balance : InstalmentAmount;
				instalments.Add(new PurchaseInstalment(number, closingDate, balance, amount, Interest(number, closingDate, balance, accrued), prepaid));
				balance -= amount;
				remaining--;
				periodStart = closingDate;
				closingDate = card.NextClosingDate(closingDate);
			}

			for (; next < _prepayments.Length; next++) _excess.Add((_prepayments[next].Date, _prepayments[next].Amount));
			return instalments.ToArray();
		}

		private decimal Interest(int number, DateOnly closingDate, decimal balance, decimal accrued)
		{
			if (_plan.InstalmentCount == 1 && !_plan.IsAdvance) return 0m;

			decimal interest = balance * _plan.MonthlyRate / 100m;
			if (number == 1) interest = interest * (closingDate.DayNumber - Note.Date.DayNumber) / DaysInMonth;
			return decimal.Round(interest + accrued, Note.AmountMaxDecimals, MidpointRounding.AwayFromZero);
		}

		private static decimal RoundDown(decimal value) => decimal.Round(value, Note.AmountMaxDecimals, MidpointRounding.ToZero);
	}
}
