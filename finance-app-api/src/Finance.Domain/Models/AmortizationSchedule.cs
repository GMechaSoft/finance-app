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
	/// <param name="Prepaid">Principal paid early in its period, between <paramref name="OpeningBalance"/> and the payment.</param>
	public sealed record LoanInstalment(int Number, DateOnly DueDate, int Days, decimal OpeningBalance, decimal Payment, decimal Interest, decimal Principal, decimal ClosingBalance, decimal Prepaid = 0m);

	/// <summary>
	/// Expected instalments of a loan, from its conditions and its early payments. Nothing here is stored (see docs/adr/0020
	/// and 0023). Every value
	/// is rounded as the loan says, and the last instalment pays whatever balance is left, so rounding is never lost: it
	/// shows in <see cref="FinalAdjustment"/>.
	/// </summary>
	public sealed class AmortizationSchedule
	{
		/// <summary>Days of the commercial month.</summary>
		public const int DaysInMonth = 30;

		private readonly Loan _loan;
		private readonly Note[] _prepayments;
		// Payment of the instalments in force at the end: the regular one, or a smaller one after an early payment.
		private decimal _lastRegularPayment;

		/// <summary>Computes the schedule of a loan.</summary>
		/// <param name="loan">The conditions of the loan.</param>
		/// <param name="notes">Notes of the account; only the early payments are read.</param>
		/// <exception cref="NotSupportedException">The amortization method has no calculation yet.</exception>
		public AmortizationSchedule(Loan loan, IEnumerable<Note>? notes = null)
		{
			_loan = loan;
			_prepayments = (notes ?? []).Where(note => note.PrepaymentEffect is not null).OrderBy(note => note.Date).ToArray();
			RegularPayment = loan.Method switch
			{
				AmortizationMethod.FixedInstalment => FixedInstalmentPayment(),
				_ => throw new NotSupportedException($"Amortization method {loan.Method} is not supported."),
			};
			Instalments = ComputeInstalments();
		}

		/// <summary>Payment of every instalment but the last, rounded as the loan says.</summary>
		public decimal RegularPayment { get; }
		/// <summary>Every instalment, in order.</summary>
		public IReadOnlyList<LoanInstalment> Instalments { get; }
		/// <summary>Interest of the whole loan.</summary>
		public decimal TotalInterest => Instalments.Sum(instalment => instalment.Interest);
		/// <summary>Everything paid over the loan: instalments plus early payments.</summary>
		public decimal TotalPaid => Instalments.Sum(instalment => instalment.Payment + instalment.Prepaid);
		/// <summary>Principal paid early.</summary>
		public decimal TotalPrepaid => Instalments.Sum(instalment => instalment.Prepaid);
		/// <summary>
		/// What the last payment differs from the regular one: rounding, and the interest of months that are not 30 days
		/// long when the basis counts actual days.
		/// </summary>
		public decimal FinalAdjustment => Instalments[^1].Principal > 0m ? Instalments[^1].Payment - _lastRegularPayment : 0m;

		/// <summary>Most principal that can be paid early on a date: what is neither billed before it nor already prepaid.</summary>
		public decimal PrepayableAt(DateOnly date)
			=> Math.Max(0m, _loan.Principal - Instalments.Where(instalment => instalment.DueDate < date).Sum(instalment => instalment.Principal) - TotalPrepaid);

		/// <summary>What is left to pay from a date on.</summary>
		public PlanOutlook OutlookFrom(DateOnly date)
		{
			LoanInstalment[] future = Instalments.Where(instalment => instalment.DueDate >= date).ToArray();
			LoanInstalment[] paying = future.Where(instalment => instalment.Principal != 0m).ToArray();
			return new PlanOutlook(paying.Length, paying.FirstOrDefault()?.Payment ?? 0m, future.Sum(instalment => instalment.Interest), paying.LastOrDefault()?.DueDate);
		}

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
			// The first period may not be a month long, so its own rate brings the principal to the due dates of the rest.
			decimal firstRate = PeriodRate(DaysBetween(_loan.DisbursementDate, _loan.FirstPaymentDate, _loan.DayCountBasis));
			if (i == 0m) return Round(_loan.Principal * (1m + firstRate) / count);

			decimal growth = 1m;
			for (int month = 1; month < count; month++) growth *= 1m + i;
			return Round(_loan.Principal * (1m + firstRate) * growth * i / (growth * (1m + i) - 1m));
		}

		// Payment that settles a balance in the months that are left.
		private decimal Annuity(decimal balance, int count)
		{
			decimal i = MonthlyRate;
			if (i == 0m) return Round(balance / count);

			decimal growth = 1m;
			for (int month = 0; month < count; month++) growth *= 1m + i;
			return Round(balance * growth * i / (growth - 1m));
		}

		private LoanInstalment[] ComputeInstalments()
		{
			var instalments = new List<LoanInstalment>();
			decimal balance = _loan.Principal;
			decimal payment = RegularPayment;
			DateOnly periodStart = _loan.DisbursementDate;
			int next = 0;
			for (int number = 1; number <= _loan.InstalmentCount && balance > 0m; number++)
			{
				DateOnly dueDate = _loan.DueDate(number);
				int days = PeriodDays(number, periodStart, dueDate);
				decimal opening = balance;
				decimal prepaid = 0m;
				decimal interest = 0m;
				int elapsed = 0;
				for (; next < _prepayments.Length && _prepayments[next].Date <= dueDate; next++)
				{
					Note prepayment = _prepayments[next];
					// The balance earns interest up to the day it is paid, and what is left from then on.
					int until = Math.Clamp(DaysBetween(periodStart, prepayment.Date, _loan.DayCountBasis), elapsed, days);
					interest += balance * PeriodRate(until - elapsed);
					elapsed = until;
					decimal paid = Math.Min(prepayment.Amount, balance);
					balance -= paid;
					prepaid += paid;
					if (prepayment.PrepaymentEffect == PrepaymentEffect.ReduceInstalment && balance > 0m)
						payment = Annuity(balance, _loan.InstalmentCount - number + 1);
				}

				interest = Round(interest + balance * PeriodRate(days - elapsed));
				bool isLast = number == _loan.InstalmentCount || balance + interest <= payment;
				decimal principal = isLast ? balance : payment - interest;
				instalments.Add(new LoanInstalment(number, dueDate, days, opening, principal + interest, interest, principal, balance - principal, prepaid));
				balance -= principal;
				periodStart = dueDate;
			}

			_lastRegularPayment = payment;
			return instalments.ToArray();
		}

		private int PeriodDays(int number, DateOnly start, DateOnly dueDate)
			=> number > 1 && _loan.DayCountBasis == DayCountBasis.Thirty360 ? DaysInMonth : DaysBetween(start, dueDate, _loan.DayCountBasis);

		private decimal Round(decimal value) => decimal.Round(value, _loan.RoundingDecimals, MidpointRounding.AwayFromZero);
	}
}
