using Finance.Domain.Resources;
using Finance.Domain.Sdk.Model;
using Finance.Domain.Sdk.Validations;

namespace Finance.Domain.Models
{
	/// <summary>What a loan is for.</summary>
	public enum LoanType : short
	{
		/// <summary>Personal loan of free use ("libre inversión").</summary>
		Personal = 1,
		/// <summary>Mortgage.</summary>
		Mortgage = 2,
		/// <summary>Vehicle loan.</summary>
		Vehicle = 3,
		/// <summary>Loan paid by deduction from the payroll ("libranza").</summary>
		Payroll = 4,
		/// <summary>Student loan.</summary>
		Student = 5,
		/// <summary>Any other loan.</summary>
		Other = 6,
	}

	/// <summary>How the instalments of a loan are computed.</summary>
	public enum AmortizationMethod : short
	{
		/// <summary>Fixed instalment of principal and interest (French system).</summary>
		FixedInstalment = 1,
	}

	/// <summary>How the interest of a period is computed from its days.</summary>
	public enum DayCountBasis : short
	{
		/// <summary>Months of 30 days and years of 360 (30E/360): every full month is one monthly rate.</summary>
		Thirty360 = 1,
		/// <summary>Actual days of the period over 30, times the monthly rate.</summary>
		ActualDaysMonthlyRate = 2,
		/// <summary>Actual days of the period over 365, compounded from the effective annual rate.</summary>
		ActualDaysEffectiveAnnual = 3,
	}

	/// <summary>Market index that a variable rate follows.</summary>
	public enum RateIndex : short
	{
		/// <summary>Banking reference rate (IBR).</summary>
		Ibr = 1,
		/// <summary>Rate of fixed-term deposits (DTF).</summary>
		Dtf = 2,
		/// <summary>Consumer price index (IPC).</summary>
		Cpi = 3,
		/// <summary>Any other index.</summary>
		Other = 4,
	}

	/// <summary>Conditions of a loan as the client sent them: any field may be missing.</summary>
	/// <param name="Type">What the loan is for.</param>
	/// <param name="Principal">Amount disbursed.</param>
	/// <param name="DisbursementDate">Date the money was disbursed; interest runs from it.</param>
	/// <param name="FirstPaymentDate">Due date of the first instalment.</param>
	/// <param name="PaymentDay">Day of the month on which instalments are due.</param>
	/// <param name="InstalmentCount">Number of monthly instalments.</param>
	/// <param name="Method">How the instalments are computed.</param>
	/// <param name="Rate">Interest rate, effective annual, monthly or nominal annual.</param>
	/// <param name="IsVariableRate">Whether the rate follows a market index.</param>
	/// <param name="RateIndex">Index of a variable rate; only for a variable rate.</param>
	/// <param name="Spread">Points added to the index of a variable rate; only for a variable rate.</param>
	/// <param name="DayCountBasis">How the interest of a period is computed from its days.</param>
	/// <param name="RoundingDecimals">Decimal places to which the bank rounds each value.</param>
	public sealed record LoanInput(
		LoanType? Type,
		decimal? Principal,
		DateOnly? DisbursementDate,
		DateOnly? FirstPaymentDate,
		int? PaymentDay,
		int? InstalmentCount,
		AmortizationMethod? Method,
		RateInput? Rate,
		bool? IsVariableRate,
		RateIndex? RateIndex,
		decimal? Spread,
		DayCountBasis? DayCountBasis,
		int? RoundingDecimals);

	/// <summary>
	/// Conditions of a loan: amount, dates, term, method and rate. It extends one <see cref="Account"/> of type
	/// <see cref="AccountType.Debt"/> and shares its id (see docs/adr/0020). The account keeps the balance; the
	/// conditions give the expected instalments (<see cref="AmortizationSchedule"/>).
	/// </summary>
	public class Loan : IDomainModel
	{
		/// <summary>First day of a month.</summary>
		public const int MinDay = 1;
		/// <summary>Last day of a month. In a shorter month it means its last day.</summary>
		public const int MaxDay = 31;
		/// <summary>Highest number of instalments: 40 years of monthly instalments.</summary>
		public const int MaxInstalmentCount = 480;
		/// <summary>
		/// Longest first period, in months from the disbursement. Longer than a month when the bank moves the first
		/// instalment to the payment day, or grants a grace period.
		/// </summary>
		public const int MaxFirstPeriodMonths = 12;
		/// <summary>Decimal places allowed in the principal.</summary>
		public const int PrincipalMaxDecimals = Account.BalanceMaxDecimals;
		/// <summary>Most decimal places a bank rounds to.</summary>
		public const int MaxRoundingDecimals = Note.AmountMaxDecimals;
		/// <summary>Highest spread over the index, in percentage points.</summary>
		public const decimal MaxSpread = InterestRate.EffectiveAnnualMax;

		/// <summary>Id of the account it extends.</summary>
		public Guid Id { get; private set; }
		/// <summary>What the loan is for.</summary>
		public LoanType Type { get; private set; }
		/// <summary>Amount disbursed.</summary>
		public decimal Principal { get; private set; }
		/// <summary>Date the money was disbursed; interest runs from it.</summary>
		public DateOnly DisbursementDate { get; private set; }
		/// <summary>Due date of the first instalment.</summary>
		public DateOnly FirstPaymentDate { get; private set; }
		/// <summary>Day of the month on which instalments are due.</summary>
		public int PaymentDay { get; private set; }
		/// <summary>Number of monthly instalments.</summary>
		public int InstalmentCount { get; private set; }
		/// <summary>How the instalments are computed.</summary>
		public AmortizationMethod Method { get; private set; }
		/// <summary>Interest rate. For a variable rate, the one in force: index plus spread.</summary>
		public InterestRate Rate { get; private set; }
		/// <summary>Whether the rate follows a market index: it has one.</summary>
		public bool IsVariableRate => RateIndex is not null;
		/// <summary>Index of a variable rate; <see langword="null"/> for a fixed rate.</summary>
		public RateIndex? RateIndex { get; private set; }
		/// <summary>Points added to the index, as the bank quotes them; <see langword="null"/> for a fixed rate.</summary>
		public decimal? Spread { get; private set; }
		/// <summary>How the interest of a period is computed from its days.</summary>
		public DayCountBasis DayCountBasis { get; private set; }
		/// <summary>Decimal places to which the bank rounds each value: 0 rounds to the peso.</summary>
		public int RoundingDecimals { get; private set; }

		object IDomainModel.Id => Id;

		/// <summary>
		/// Creates the conditions of a loan. A missing value is a validation error. The id is not empty, unlike in
		/// other models, because it is the one of the account.
		/// </summary>
		public Loan(Guid? accountId, LoanInput? conditions)
		{
			var set = new ValidationSet(ValidationMessages.InvalidEntityToCreate)
				.AddRequiredValidation(accountId, ValidationMessages.Required, FieldLabels.Id,
					(s, value) => s.AddValidation(value != Guid.Empty, ValidationMessages.InvalidValue, FieldLabels.Id));
			Validate(set, conditions).ValidateAndThrow();

			Id = Validated.Required(accountId);
			Assign(Validated.Required(conditions));
		}

		/// <summary>Rehydrates stored conditions without validating. Only for the data-layer mappers.</summary>
		public Loan(
			Guid id, LoanType type, decimal principal, DateOnly disbursementDate, DateOnly firstPaymentDate, int paymentDay, int instalmentCount,
			AmortizationMethod method, InterestRate rate, RateIndex? rateIndex, decimal? spread, DayCountBasis dayCountBasis, int roundingDecimals)
		{
			Id = id;
			Type = type;
			Principal = principal;
			DisbursementDate = disbursementDate;
			FirstPaymentDate = firstPaymentDate;
			PaymentDay = paymentDay;
			InstalmentCount = instalmentCount;
			Method = method;
			Rate = rate;
			RateIndex = rateIndex;
			Spread = spread;
			DayCountBasis = dayCountBasis;
			RoundingDecimals = roundingDecimals;
		}

		/// <summary>Replaces every condition. If anything is invalid nothing changes.</summary>
		public void Update(LoanInput? conditions)
		{
			Validate(new ValidationSet(ValidationMessages.InvalidEntityToUpdate), conditions).ValidateAndThrow();
			Assign(Validated.Required(conditions));
		}

		/// <summary>Due date of an instalment, from 1: the payment day of the month, or the last day of a shorter month.</summary>
		public DateOnly DueDate(int number)
		{
			DateOnly month = FirstPaymentDate.AddMonths(number - 1);
			return DayOfMonth(month, PaymentDay);
		}

		private static DateOnly DayOfMonth(DateOnly month, int day)
			=> new(month.Year, month.Month, Math.Min(day, DateTime.DaysInMonth(month.Year, month.Month)));

		private void Assign(LoanInput conditions)
		{
			Type = Validated.Required(conditions.Type);
			Principal = Validated.Required(conditions.Principal);
			DisbursementDate = Validated.Required(conditions.DisbursementDate);
			FirstPaymentDate = Validated.Required(conditions.FirstPaymentDate);
			PaymentDay = Validated.Required(conditions.PaymentDay);
			InstalmentCount = Validated.Required(conditions.InstalmentCount);
			Method = Validated.Required(conditions.Method);
			Rate = InterestRate.From(conditions.Rate);
			RateIndex = conditions.RateIndex;
			Spread = conditions.Spread;
			DayCountBasis = Validated.Required(conditions.DayCountBasis);
			RoundingDecimals = Validated.Required(conditions.RoundingDecimals);
		}

		private static ValidationSet Validate(ValidationSet set, LoanInput? conditions)
		{
			conditions ??= new LoanInput(null, null, null, null, null, null, null, null, null, null, null, null, null);

			ValidateEnum(set, conditions.Type, FieldLabels.Type);
			ValidateEnum(set, conditions.Method, FieldLabels.AmortizationMethod);
			ValidateEnum(set, conditions.DayCountBasis, FieldLabels.DayCountBasis);
			set.AddRequiredValidation(conditions.Principal, ValidationMessages.Required, FieldLabels.Principal, (s, value) => s
				.AddValidation(value > 0, ValidationMessages.GreaterThan, FieldLabels.Principal, 0)
				.AddValidation(decimal.Round(value, PrincipalMaxDecimals) == value, ValidationMessages.MaxDecimals, FieldLabels.Principal, PrincipalMaxDecimals));
			set.AddRequiredValidation(conditions.InstalmentCount, ValidationMessages.Required, FieldLabels.InstalmentCount,
				(s, value) => s.AddBetweenValidation(value, 1, MaxInstalmentCount, ValidationMessages.ValueRange, FieldLabels.InstalmentCount, 1, MaxInstalmentCount));
			set.AddRequiredValidation(conditions.RoundingDecimals, ValidationMessages.Required, FieldLabels.RoundingDecimals,
				(s, value) => s.AddBetweenValidation(value, 0, MaxRoundingDecimals, ValidationMessages.ValueRange, FieldLabels.RoundingDecimals, 0, MaxRoundingDecimals));
			InterestRate.Validate(set, conditions.Rate, FieldLabels.Rate);
			ValidateDates(set, conditions);
			return ValidateVariableRate(set, conditions);
		}

		private static void ValidateDates(ValidationSet set, LoanInput conditions)
		{
			set.AddRequiredValidation(conditions.DisbursementDate, ValidationMessages.Required, FieldLabels.DisbursementDate);
			set.AddRequiredValidation(conditions.FirstPaymentDate, ValidationMessages.Required, FieldLabels.FirstPaymentDate);
			set.AddRequiredValidation(conditions.PaymentDay, ValidationMessages.Required, FieldLabels.PaymentDay,
				(s, value) => s.AddBetweenValidation(value, MinDay, MaxDay, ValidationMessages.ValueRange, FieldLabels.PaymentDay, MinDay, MaxDay));
			if (conditions.DisbursementDate is not DateOnly disbursement || conditions.FirstPaymentDate is not DateOnly firstPayment) return;

			DateOnly latest = disbursement.AddMonths(MaxFirstPeriodMonths);
			set.AddBetweenValidation(firstPayment, disbursement.AddDays(1), latest,
				ValidationMessages.ValueRange, FieldLabels.FirstPaymentDate, disbursement.AddDays(1), latest);
			if (conditions.PaymentDay is int day and >= MinDay and <= MaxDay)
				set.AddValidation(DayOfMonth(firstPayment, day) == firstPayment, ValidationMessages.NotOnPaymentDay, FieldLabels.FirstPaymentDate, day);
		}

		private static ValidationSet ValidateVariableRate(ValidationSet set, LoanInput conditions)
		{
			set.AddRequiredValidation(conditions.IsVariableRate, ValidationMessages.Required, FieldLabels.IsVariableRate);
			if (conditions.IsVariableRate == true)
			{
				ValidateEnum(set, conditions.RateIndex, FieldLabels.RateIndex);
				return set.AddRequiredValidation(conditions.Spread, ValidationMessages.Required, FieldLabels.Spread, (s, value) => s
					.AddBetweenValidation(value, -MaxSpread, MaxSpread, ValidationMessages.ValueRange, FieldLabels.Spread, -MaxSpread, MaxSpread)
					.AddValidation(decimal.Round(value, InterestRate.MaxDecimals) == value, ValidationMessages.MaxDecimals, FieldLabels.Spread, InterestRate.MaxDecimals));
			}

			return set
				.AddValidation(conditions.RateIndex is null, ValidationMessages.OnlyForVariableRate, FieldLabels.RateIndex)
				.AddValidation(conditions.Spread is null, ValidationMessages.OnlyForVariableRate, FieldLabels.Spread);
		}

		private static ValidationSet ValidateEnum<T>(ValidationSet set, T? value, string name) where T : struct, Enum
			=> set.AddRequiredValidation(value, ValidationMessages.Required, name,
				(s, present) => s.AddValidation(Enum.IsDefined(present), ValidationMessages.InvalidValue, name));
	}
}
