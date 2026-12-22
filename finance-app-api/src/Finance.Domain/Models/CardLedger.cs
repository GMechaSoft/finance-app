namespace Finance.Domain.Models
{
	/// <summary>
	/// The purchases and payments of a card, taken statement by statement (docs/adr/0023). A payment covers what statements
	/// have billed and is not paid yet; whatever is left pays principal of the purchases made until then, the oldest first,
	/// which leaves them fewer instalments. Nothing here is stored.
	/// </summary>
	public sealed class CardLedger
	{
		private readonly List<(DateOnly Date, decimal Amount)> _towardsDebt = [];

		/// <summary>Computes the purchases of a card from its notes.</summary>
		public CardLedger(CreditCard card, IEnumerable<Note> notes)
		{
			Note[] all = notes.ToArray();
			CardPurchase[] purchases = all.Where(CardPurchase.IsPurchase)
				.Select(note => CardPurchase.Unbilled(note, card))
				.ToArray();
			Note[] payments = all.Where(note => note.Type == NoteType.Credit).OrderBy(note => note.Date).ToArray();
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

		private void Apply(CreditCard card, CardPurchase[] purchases, Note[] payments)
		{
			if (purchases.Length == 0)
			{
				_towardsDebt.AddRange(payments.Select(payment => (payment.Date, payment.Amount)));
				return;
			}

			DateOnly closingDate = card.ClosingDateFor(purchases[0].Note.Date);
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

				foreach (CardPurchase purchase in purchases.Where(purchase => purchase.Note.Date <= closingDate && purchase.IsOpen))
					owed += purchase.Bill().Total;
				closingDate = card.NextClosingDate(closingDate);
			}
		}
	}
}
