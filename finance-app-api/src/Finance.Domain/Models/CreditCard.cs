using Finance.Domain.Resources;
using Finance.Domain.Sdk.Model;
using Finance.Domain.Sdk.Validations;

namespace Finance.Domain.Models
{
	/// <summary>
	/// Data that only a credit card has: statement and payment days, credit limit and rates. It extends one
	/// <see cref="Account"/> of type <see cref="AccountType.Credit"/> and shares its id (see docs/adr/0016).
	/// The account keeps the balance.
	/// </summary>
	public class CreditCard : IDomainModel
	{
		/// <summary>First day of a month.</summary>
		public const int MinDay = 1;
		/// <summary>Last day of a month. In a shorter month it means its last day.</summary>
		public const int MaxDay = 31;
		/// <summary>Decimal places allowed in the credit limit.</summary>
		public const int CreditLimitMaxDecimals = Account.BalanceMaxDecimals;

		/// <summary>Id of the account it extends.</summary>
		public Guid Id { get; private set; }
		/// <summary>Day of the month in which the statement closes.</summary>
		public int ClosingDay { get; private set; }
		/// <summary>Day of the month in which the payment is due.</summary>
		public int PaymentDueDay { get; private set; }
		/// <summary>Credit limit.</summary>
		public decimal CreditLimit { get; private set; }
		/// <summary>Rate of purchases.</summary>
		public InterestRate PurchaseRate { get; private set; }
		/// <summary>Rate of cash advances.</summary>
		public InterestRate AdvanceRate { get; private set; }

		object IDomainModel.Id => Id;

		/// <summary>
		/// Creates the data of a card. A missing value is a validation error. The id is not empty, unlike in other
		/// models, because it is the one of the account.
		/// </summary>
		public CreditCard(Guid? accountId, int? closingDay, int? paymentDueDay, decimal? creditLimit, RateInput? purchaseRate, RateInput? advanceRate)
		{
			var set = new ValidationSet(ValidationMessages.InvalidEntityToCreate)
				.AddRequiredValidation(accountId, ValidationMessages.Required, FieldLabels.Id,
					(s, value) => s.AddValidation(value != Guid.Empty, ValidationMessages.InvalidValue, FieldLabels.Id));
			Validate(set, closingDay, paymentDueDay, creditLimit, purchaseRate, advanceRate).ValidateAndThrow();

			Id = Validated.Required(accountId);
			Assign(closingDay, paymentDueDay, creditLimit, purchaseRate, advanceRate);
		}

		/// <summary>Rehydrates the stored data without validating. Only for the data-layer mappers.</summary>
		public CreditCard(Guid id, int closingDay, int paymentDueDay, decimal creditLimit, InterestRate purchaseRate, InterestRate advanceRate)
		{
			Id = id;
			ClosingDay = closingDay;
			PaymentDueDay = paymentDueDay;
			CreditLimit = creditLimit;
			PurchaseRate = purchaseRate;
			AdvanceRate = advanceRate;
		}

		/// <summary>Replaces every value. If anything is invalid nothing changes.</summary>
		public void Update(int? closingDay, int? paymentDueDay, decimal? creditLimit, RateInput? purchaseRate, RateInput? advanceRate)
		{
			Validate(new ValidationSet(ValidationMessages.InvalidEntityToUpdate), closingDay, paymentDueDay, creditLimit, purchaseRate, advanceRate)
				.ValidateAndThrow();
			Assign(closingDay, paymentDueDay, creditLimit, purchaseRate, advanceRate);
		}

		/// <summary>
		/// Limit that can still be spent: the limit minus what is owed. It is negative when the card is overdrawn. A
		/// balance in favour of the user does not raise the limit.
		/// </summary>
		public decimal AvailableCredit(Account account) => CreditLimit - account.OwedBalance;

		/// <summary>Monthly rate that a new purchase or advance takes.</summary>
		public decimal MonthlyRate(bool isAdvance) => (isAdvance ? AdvanceRate : PurchaseRate).Monthly;

		/// <summary>First statement date on or after a date: the one that bills what happens that day.</summary>
		public DateOnly ClosingDateFor(DateOnly date)
		{
			DateOnly closingDate = DayOfMonth(date, ClosingDay);
			return closingDate >= date ? closingDate : NextClosingDate(closingDate);
		}

		/// <summary>Statement date of the month after the given one.</summary>
		public DateOnly NextClosingDate(DateOnly closingDate) => DayOfMonth(closingDate.AddMonths(1), ClosingDay);

		/// <summary>Statement date of the month before the given one.</summary>
		public DateOnly PreviousClosingDate(DateOnly closingDate) => DayOfMonth(closingDate.AddMonths(-1), ClosingDay);

		/// <summary>Last statement that has closed by that day, which is not over yet.</summary>
		public DateOnly LastClosedDate(DateOnly today) => PreviousClosingDate(ClosingDateFor(today));

		/// <summary>Date by which the statement must be paid: the first payment day after it closes.</summary>
		public DateOnly PaymentDueDate(DateOnly closingDate)
		{
			DateOnly dueDate = DayOfMonth(closingDate, PaymentDueDay);
			return dueDate > closingDate ? dueDate : DayOfMonth(closingDate.AddMonths(1), PaymentDueDay);
		}

		private static DateOnly DayOfMonth(DateOnly month, int day)
			=> new(month.Year, month.Month, Math.Min(day, DateTime.DaysInMonth(month.Year, month.Month)));

		private void Assign(int? closingDay, int? paymentDueDay, decimal? creditLimit, RateInput? purchaseRate, RateInput? advanceRate)
		{
			ClosingDay = Validated.Required(closingDay);
			PaymentDueDay = Validated.Required(paymentDueDay);
			CreditLimit = Validated.Required(creditLimit);
			PurchaseRate = InterestRate.From(purchaseRate);
			AdvanceRate = InterestRate.From(advanceRate);
		}

		private static ValidationSet Validate(ValidationSet set, int? closingDay, int? paymentDueDay, decimal? creditLimit, RateInput? purchaseRate, RateInput? advanceRate)
		{
			ValidateDay(set, closingDay, FieldLabels.ClosingDay);
			ValidateDay(set, paymentDueDay, FieldLabels.PaymentDueDay);
			set.AddRequiredValidation(creditLimit, ValidationMessages.Required, FieldLabels.CreditLimit, (s, value) => s
				.AddValidation(value > 0, ValidationMessages.GreaterThan, FieldLabels.CreditLimit, 0)
				.AddValidation(decimal.Round(value, CreditLimitMaxDecimals) == value, ValidationMessages.MaxDecimals, FieldLabels.CreditLimit, CreditLimitMaxDecimals));
			InterestRate.Validate(set, purchaseRate, FieldLabels.PurchaseRate);
			return InterestRate.Validate(set, advanceRate, FieldLabels.AdvanceRate);
		}

		private static ValidationSet ValidateDay(ValidationSet set, int? day, string name)
			=> set.AddRequiredValidation(day, ValidationMessages.Required, name,
				(s, value) => s.AddBetweenValidation(value, MinDay, MaxDay, ValidationMessages.ValueRange, name, MinDay, MaxDay));
	}
}
