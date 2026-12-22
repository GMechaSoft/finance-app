namespace Finance.Domain.Models
{
	/// <summary>
	/// The purchases and payments of a card, taken statement by statement (docs/adr/0023). A payment covers what statements
	/// have billed and is not paid yet; whatever is left pays principal of the purchases made until then, the oldest first,
	/// which leaves them fewer instalments. A statement charges the interest registered for it, which is what the bank
	/// charged, instead of the computed one (docs/adr/0018). Nothing here is stored.
	/// </summary>
	public sealed class CardLedger
	{
		private readonly List<(DateOnly Date, decimal Amount)> _towardsDebt = [];
		private readonly ILookup<DateOnly, decimal> _registeredInterest;

		/// <summary>Computes the purchases of a card from its notes.</summary>
		public CardLedger(CreditCard card, IEnumerable<Note> notes)
		{
			Note[] all = notes.ToArray();
			CardPurchase[] purchases = all.Where(CardPurchase.IsPurchase)
				.Select(note => CardPurchase.Unbilled(note, card))
				.ToArray();
			Note[] payments = all.Where(note => note.Type == NoteType.Credit).OrderBy(note => note.Date).ToArray();
			// One dated outside the statement days of the card (they were changed) belongs to no statement.
			_registeredInterest = all.Where(note => note.InterestClosingDate is DateOnly date && card.ClosingDateFor(date) == date)
				.ToLookup(note => note.InterestClosingDate!.Value, note => note.Amount);
			Purchases = purchases;
			Apply(card, purchases.OrderBy(purchase => purchase.Note.Date).ThenBy(purchase => purchase.Note.Id).ToArray(), payments);
		}

		/// <summary>Every purchase with its instalments, in the order of the notes given.</summary>
		public IReadOnlyList<CardPurchase> Purchases { get; }

		/// <summary>
		/// The part of each payment that did not pay principal early: what covered billed amounts, and what was left in
		/// favour once no principal remained.
		/// </summary>
		public IReadOnlyList<(DateOnly Date, decimal Amount)> TowardsDebt => _towardsDebt;

		/// <summary>Interest that a statement charges: the one registered for it, otherwise the one of its instalments.</summary>
		/// <param name="closingDate">Date of the statement.</param>
		/// <param name="instalments">The instalments it bills.</param>
		public decimal ChargedInterest(DateOnly closingDate, IEnumerable<PurchaseInstalment> instalments)
			=> _registeredInterest.Contains(closingDate) ? _registeredInterest[closingDate].Sum() : instalments.Sum(instalment => instalment.Interest);

		/// <summary>What the statements before that date charged: instalments plus interest.</summary>
		public decimal BilledBefore(DateOnly closingDate)
		{
			ILookup<DateOnly, PurchaseInstalment> instalments = Purchases.SelectMany(purchase => purchase.Instalments)
				.ToLookup(instalment => instalment.ClosingDate);
			return instalments.Select(group => group.Key)
				.Union(_registeredInterest.Select(group => group.Key))
				.Where(date => date < closingDate)
				.Sum(date => instalments[date].Sum(instalment => instalment.Amount) + ChargedInterest(date, instalments[date]));
		}

		private void Apply(CreditCard card, CardPurchase[] purchases, Note[] payments)
		{
			if (purchases.Length == 0)
			{
				_towardsDebt.AddRange(payments.Select(payment => (payment.Date, payment.Amount)));
				return;
			}

			DateOnly closingDate = _registeredInterest.Select(group => group.Key).Append(card.ClosingDateFor(purchases[0].Note.Date)).Min();
			// Billed and not paid yet; negative when there is money in favour.
			decimal owed = 0m;
			int next = 0;
			while (next < payments.Length || purchases.Any(purchase => purchase.IsOpen))
			{
				for (; next < payments.Length && payments[next].Date <= closingDate; next++)
				{
					Note payment = payments[next];
					decimal left = payment.Amount - Math.Clamp(owed, 0m, payment.Amount);
					foreach (CardPurchase purchase in purchases.Where(purchase => purchase.Note.Date <= payment.Date))
						left -= purchase.Prepay(payment.Date, left);

					decimal towardsDebt = Math.Min(payment.Amount, Math.Max(0m, owed)) + left;
					owed -= towardsDebt;
					_towardsDebt.Add((payment.Date, towardsDebt));
				}

				PurchaseInstalment[] billed = purchases.Where(purchase => purchase.Note.Date <= closingDate && purchase.IsOpen)
					.Select(purchase => purchase.Bill())
					.ToArray();
				owed += billed.Sum(instalment => instalment.Amount) + ChargedInterest(closingDate, billed);
				closingDate = card.NextClosingDate(closingDate);
			}
		}
	}
}
