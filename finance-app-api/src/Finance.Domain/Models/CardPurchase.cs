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
	/// stored; everything is computed from the note, the card and, through <see cref="CardLedger"/>, the payments of the
	/// card. A debit without <see cref="InstalmentPlan"/> (a fee, or a movement registered before) counts as a purchase of
	/// one instalment without interest.
	/// </summary>
	public sealed class CardPurchase
	{
		/// <summary>Days of the commercial month, used to take the part of a monthly rate.</summary>
		public const int DaysInMonth = 30;

		private readonly InstalmentPlan _plan;
		private readonly CreditCard _card;
		private readonly List<PurchaseInstalment> _instalments = [];
		private readonly List<(DateOnly Date, decimal Amount)> _prepayments = [];
		// The period being billed: principal left, what was paid early in it and the interest that part earned.
		private decimal _balance;
		private decimal _prepaid;
		private decimal _accrued;
		private DateOnly _periodStart;
		private DateOnly _closingDate;

		/// <summary>Computes the instalments of a purchase that nothing pays early.</summary>
		/// <exception cref="ArgumentException">The note is not a debit of that card.</exception>
		public CardPurchase(Note note, CreditCard card)
			: this(card, note)
		{
			while (IsOpen) Bill();
		}

		// Leaves it unbilled, for the ledger to bill it statement by statement along with the payments.
		private CardPurchase(CreditCard card, Note note)
		{
			if (note.AccountId != card.Id) throw new ArgumentException("The note belongs to another account.", nameof(note));
			if (!IsPurchase(note)) throw new ArgumentException("The note is not a purchase.", nameof(note));

			Note = note;
			_card = card;
			_plan = note.InstalmentPlan ?? new InstalmentPlan(instalmentCount: 1, monthlyRate: 0m, isAdvance: false, filingNumber: null);
			// Rounded down, so the last instalment takes what is left and is never negative.
			InstalmentAmount = decimal.Round(note.Amount / _plan.InstalmentCount, Note.AmountMaxDecimals, MidpointRounding.ToZero);
			_balance = note.Amount;
			_periodStart = note.Date;
			_closingDate = card.ClosingDateFor(note.Date);
		}

		internal static CardPurchase Unbilled(Note note, CreditCard card) => new(card, note);

		/// <summary>The debit note that holds its value, date and description.</summary>
		public Note Note { get; }
		/// <summary>Value of each instalment without interest. The last one takes what is left.</summary>
		public decimal InstalmentAmount { get; }
		/// <summary>Every instalment, in order.</summary>
		public IReadOnlyList<PurchaseInstalment> Instalments => _instalments;
		/// <summary>Interest that the whole purchase costs.</summary>
		public decimal TotalInterest => Instalments.Sum(instalment => instalment.Interest);
		/// <summary>Principal paid early.</summary>
		public decimal Prepaid => _prepayments.Sum(prepayment => prepayment.Amount);

		internal bool IsOpen => _balance > 0m || _prepaid > 0m;

		/// <summary>Tells whether a note of a card is a purchase: any debit, except the interest of a statement.</summary>
		public static bool IsPurchase(Note note) => note.Type == NoteType.Debit && note.InterestClosingDate is null;

		/// <summary>Instalments in statements already closed. A statement closes at the end of its day.</summary>
		public int BilledInstalments(DateOnly today) => Instalments.Count(instalment => instalment.ClosingDate < today);

		/// <summary>Value of the purchase minus the instalments already billed and what was paid early.</summary>
		public decimal OutstandingBalance(DateOnly today)
			=> Note.Amount - Instalments.Where(instalment => instalment.ClosingDate < today).Sum(instalment => instalment.Amount)
				- _prepayments.Where(prepayment => prepayment.Date <= today).Sum(prepayment => prepayment.Amount);

		// Pays principal early, as much as it has left, and returns how much that was. Fewer instalments are billed.
		internal decimal Prepay(DateOnly date, decimal amount)
		{
			decimal principal = Math.Min(amount, _balance);
			if (principal <= 0m) return 0m;

			_balance -= principal;
			_prepaid += principal;
			_prepayments.Add((date, principal));
			// What was paid early earns interest only until the day it was paid.
			int days = Math.Max(0, date.DayNumber - _periodStart.DayNumber);
			if (_instalments.Count > 0) days = Math.Min(days, DaysInMonth);
			_accrued += principal * _plan.MonthlyRate / 100m * days / DaysInMonth;
			return principal;
		}

		internal PurchaseInstalment Bill()
		{
			int number = _instalments.Count + 1;
			decimal amount = number >= _plan.InstalmentCount || _balance <= InstalmentAmount ? _balance : InstalmentAmount;
			var instalment = new PurchaseInstalment(number, _closingDate, _balance, amount, Interest(number), _prepaid);
			_instalments.Add(instalment);

			_balance -= amount;
			_prepaid = 0m;
			_accrued = 0m;
			_periodStart = _closingDate;
			_closingDate = _card.NextClosingDate(_closingDate);
			return instalment;
		}

		private decimal Interest(int number)
		{
			if (_plan.InstalmentCount == 1 && !_plan.IsAdvance) return 0m;

			decimal interest = _balance * _plan.MonthlyRate / 100m;
			if (number == 1) interest = interest * (_closingDate.DayNumber - Note.Date.DayNumber) / DaysInMonth;
			return decimal.Round(interest + _accrued, Note.AmountMaxDecimals, MidpointRounding.AwayFromZero);
		}
	}
}
