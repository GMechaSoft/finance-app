using System.Globalization;
using Finance.Domain.Models;
using Finance.Domain.Resources;
using Finance.Domain.Sdk.Validations;

namespace Finance.Domain.Services
{
	/// <summary>
	/// Checks an extra payment against the principal its loan still owes (docs/adr/0023). The notes given are those of the
	/// account without the one being checked.
	/// </summary>
	internal static class PrepaymentRules
	{
		// Amounts in messages are read in Spanish, whatever the culture of the host.
		private static readonly NumberFormatInfo SpanishNumbers = new() { NumberGroupSeparator = ".", NumberDecimalSeparator = "," };

		/// <exception cref="ValidationSetException">It is before the disbursement, or is more than is owed.</exception>
		public static AmortizationSchedule Validate(Loan loan, Note prepayment, IReadOnlyCollection<Note> others)
		{
			var schedule = new AmortizationSchedule(loan, others);
			decimal available = schedule.PrepayableAt(prepayment.Date);
			new ValidationSet(ValidationMessages.InvalidPrepayment)
				.AddValidation(prepayment.Date >= loan.DisbursementDate, ValidationMessages.PrepaymentBeforeDisbursement, FieldLabels.Date, loan.DisbursementDate)
				.AddValidation(prepayment.Amount <= available, ValidationMessages.PrepaymentExceedsCapital, FieldLabels.Amount, available.ToString("N2", SpanishNumbers))
				.ValidateAndThrow();
			return schedule;
		}
	}
}
