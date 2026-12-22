using System.Globalization;
using Finance.Domain.Models;
using Finance.Domain.Resources;
using Finance.Domain.Sdk.Exceptions;
using Finance.Domain.Sdk.Resources;
using Finance.Domain.Sdk.Validations;

namespace Finance.Domain.Services
{
	/// <summary>
	/// Checks an early payment against what its card purchase or loan still has to bill (docs/adr/0023). The notes given are
	/// those of the account without the one being checked.
	/// </summary>
	internal static class PrepaymentRules
	{
		// Amounts in messages are read in Spanish, whatever the culture of the host.
		private static readonly NumberFormatInfo SpanishNumbers = new() { NumberGroupSeparator = ".", NumberDecimalSeparator = "," };

		/// <exception cref="NotFoundException">The purchase it pays is not one of the card.</exception>
		/// <exception cref="ValidationSetException">It names no purchase, is before it, or is more than it has left.</exception>
		public static CardPurchase ValidateOnCard(CreditCard card, Note prepayment, IReadOnlyCollection<Note> others)
		{
			Guid? purchaseId = prepayment.Prepayment?.PurchaseId;
			new ValidationSet(ValidationMessages.InvalidPrepayment)
				.AddRequiredValidation(purchaseId, ValidationMessages.Required, FieldLabels.Purchase)
				.ValidateAndThrow();

			Note purchase = others.SingleOrDefault(note => note.Id == purchaseId && CardPurchase.IsPurchase(note))
				?? throw new NotFoundException(Messages.NotFoundByIdException, nameof(Note), purchaseId!.Value);
			var computed = new CardPurchase(purchase, card, others);
			decimal available = computed.PrepayableAt(prepayment.Date);
			new ValidationSet(ValidationMessages.InvalidPrepayment)
				.AddValidation(prepayment.Date >= purchase.Date, ValidationMessages.PrepaymentBeforePurchase, FieldLabels.Date, purchase.Date)
				.AddValidation(prepayment.Amount <= available, ValidationMessages.PrepaymentExceedsCapital, FieldLabels.Amount, available.ToString("N2", SpanishNumbers))
				.ValidateAndThrow();
			return computed;
		}

		/// <exception cref="ValidationSetException">It names a purchase, is before the disbursement, or is more than is owed.</exception>
		public static AmortizationSchedule ValidateOnLoan(Loan loan, Note prepayment, IReadOnlyCollection<Note> others)
		{
			var schedule = new AmortizationSchedule(loan, others);
			decimal available = schedule.PrepayableAt(prepayment.Date);
			new ValidationSet(ValidationMessages.InvalidPrepayment)
				.AddValidation(prepayment.Prepayment?.PurchaseId is null, ValidationMessages.InvalidValue, FieldLabels.Purchase)
				.AddValidation(prepayment.Date >= loan.DisbursementDate, ValidationMessages.PrepaymentBeforeDisbursement, FieldLabels.Date, loan.DisbursementDate)
				.AddValidation(prepayment.Amount <= available, ValidationMessages.PrepaymentExceedsCapital, FieldLabels.Amount, available.ToString("N2", SpanishNumbers))
				.ValidateAndThrow();
			return schedule;
		}
	}
}
