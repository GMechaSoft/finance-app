namespace Finance.Domain.Models
{
	/// <summary>An expected instalment of a loan.</summary>
	/// <param name="Number">Position in the schedule, from 1.</param>
	/// <param name="DueDate">Date by which it must be paid.</param>
	/// <param name="Days">Days of interest it covers, counted as the day count basis says.</param>
	/// <param name="OpeningBalance">Principal owed before it.</param>
	/// <param name="Payment">What is paid: principal plus interest.</param>
	/// <param name="Interest">Interest of its period.</param>
	/// <param name="Principal">Part of the payment that lowers the balance. Negative when the interest is more than the payment, which adds it to the balance.</param>
	/// <param name="ClosingBalance">Principal owed after it.</param>
	public sealed record LoanInstalment(int Number, DateOnly DueDate, int Days, decimal OpeningBalance, decimal Payment, decimal Interest, decimal Principal, decimal ClosingBalance);

	/// <summary>
	/// Expected instalments of a loan, from its conditions alone. Nothing here is stored (see docs/adr/0020). Every value
	/// is rounded as the loan says, and the last instalment pays whatever balance is left, so rounding is never lost: it
	/// shows in <see cref="FinalAdjustment"/>.
	/// </summary>
	public sealed class AmortizationSchedule
	{
		/// <summary>Days of the commercial month.</summary>
		public const int DaysInMonth = 30;

		private readonly Loan _loan;

		/// <summary>Computes the schedule of a loan.</summary>
		/// <exception cref="NotSupportedException">The amortization method has no calculation yet.</exception>
		public AmortizationSchedule(Loan loan)
		{
			_loan = loan;
			RegularPayment = loan.Method switch
			{
				AmortizationMethod.FixedInstalment => FixedInstalmentPayment(),
				_ => throw new NotSupportedException($"Amortization method {loan.Method} is not supported."),
			};
			Instalments = ComputeInstalments().ToArray();
		}

		/// <summary>Payment of every instalment but the last, rounded as the loan says.</summary>
		public decimal RegularPayment { get; }
		/// <summary>Every instalment, in order.</summary>
		public IReadOnlyList<LoanInstalment> Instalments { get; }
		/// <summary>Interest of the whole loan.</summary>
		public decimal TotalInterest => Instalments.Sum(instalment => instalment.Interest);
		/// <summary>Everything paid over the loan: principal plus interest.</summary>
		public decimal TotalPaid => Instalments.Sum(instalment => instalment.Payment);
		/// <summary>
		/// What the last payment differs from the regular one: rounding, and the interest of months that are not 30 days
		/// long when the basis counts actual days.
		/// </summary>
		public decimal FinalAdjustment => Instalments[^1].Payment - RegularPayment;

		/// <summary>
		/// Days between two dates as the basis counts them: actual days, or 30E/360 (a day 31 counts as 30).
		/// </summary>
		public static int DaysBetween(DateOnly from, DateOnly to, DayCountBasis basis)
		{
			if (basis != DayCountBasis.Thirty360) return to.DayNumber - from.DayNumber;
			return (to.Year - from.Year) * 360 + (to.Month - from.Month) * DaysInMonth + Math.Min(to.Day, DaysInMonth) - Math.Min(from.Day, DaysInMonth);
		}

		/// <summary>Monthly rate as a fraction.</summary>
		private decimal MonthlyRate => _loan.Rate.Monthly / 100m;

		/// <summary>Rate of a period of that many days, as a fraction, as the day count basis says.</summary>
		private decimal PeriodRate(int days) => _loan.DayCountBasis == DayCountBasis.ActualDaysEffectiveAnnual
			? _loan.Rate.ForActualDays(days)
			: MonthlyRate * days / DaysInMonth;

		/// <summary>
		/// French instalment. With a first period of rate <c>r₁</c> instead of <c>i</c>:
		/// <c>C = P · (1 + r₁) · (1 + i)^(n−1) · i / ((1 + i)^n − 1)</c>, which is the usual formula when <c>r₁ = i</c>.
		/// </summary>
		private decimal FixedInstalmentPayment()
		{
			int count = _loan.InstalmentCount;
			decimal i = MonthlyRate;
			decimal firstRate = PeriodRate(DaysBetween(_loan.DisbursementDate, _loan.FirstPaymentDate, _loan.DayCountBasis));
			if (i == 0m) return Round(_loan.Principal * (1m + firstRate) / count);

			decimal growth = 1m;
			for (int month = 1; month < count; month++) growth *= 1m + i;
			return Round(_loan.Principal * (1m + firstRate) * growth * i / (growth * (1m + i) - 1m));
		}

		private IEnumerable<LoanInstalment> ComputeInstalments()
		{
			decimal balance = _loan.Principal;
			DateOnly periodStart = _loan.DisbursementDate;
			for (int number = 1; number <= _loan.InstalmentCount; number++)
			{
				DateOnly dueDate = _loan.DueDate(number);
				int days = PeriodDays(number, periodStart, dueDate);
				decimal interest = Round(balance * PeriodRate(days));
				decimal principal = number == _loan.InstalmentCount ? balance : RegularPayment - interest;
				yield return new LoanInstalment(number, dueDate, days, balance, principal + interest, interest, principal, balance - principal);
				balance -= principal;
				periodStart = dueDate;
			}
		}

		/// <summary>
		/// Days of interest of an instalment. With 30/360 a period between two due dates is a whole month, also when the
		/// payment day falls on the last day of a short month.
		/// </summary>
		private int PeriodDays(int number, DateOnly start, DateOnly dueDate)
			=> number > 1 && _loan.DayCountBasis == DayCountBasis.Thirty360 ? DaysInMonth : DaysBetween(start, dueDate, _loan.DayCountBasis);

		private decimal Round(decimal value) => decimal.Round(value, _loan.RoundingDecimals, MidpointRounding.AwayFromZero);
	}
}
