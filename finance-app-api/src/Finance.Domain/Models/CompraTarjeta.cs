namespace Finance.Domain.Models
{
	/// <summary>An instalment of a purchase, billed in a statement.</summary>
	/// <param name="Numero">Position in the plan, from 1.</param>
	/// <param name="Corte">Date of the statement that bills it.</param>
	/// <param name="Saldo">What was pending of the purchase before this instalment.</param>
	/// <param name="Valor">Part of the purchase that it pays.</param>
	/// <param name="Interes">Interest billed with it.</param>
	public sealed record CuotaCompra(int Numero, DateOnly Corte, decimal Saldo, decimal Valor, decimal Interes)
	{
		/// <summary>What the statement charges: value plus interest.</summary>
		public decimal Total => Valor + Interes;
	}

	/// <summary>
	/// A purchase or cash advance: a debit note of a card, seen with the statement dates of the card. Nothing here is
	/// stored; everything is computed from the note and the card. A debit without <see cref="PlanDeCuotas"/> (a fee, or a
	/// movement registered before) counts as a purchase of one instalment without interest.
	/// </summary>
	public sealed class CompraTarjeta
	{
		/// <summary>Days of the commercial month, used to take the part of a monthly rate.</summary>
		public const int DiasDelMes = 30;

		private readonly PlanDeCuotas _plan;

		/// <summary>Computes the instalments of a purchase.</summary>
		/// <exception cref="ArgumentException">The note is not a debit of that card.</exception>
		public CompraTarjeta(NotaContable nota, TarjetaCredito tarjeta)
		{
			if (nota.CuentaId != tarjeta.Id) throw new ArgumentException("The note belongs to another account.", nameof(nota));
			if (!EsCompra(nota)) throw new ArgumentException("The note is not a purchase.", nameof(nota));

			Nota = nota;
			_plan = nota.PlanDeCuotas ?? new PlanDeCuotas(numeroCuotas: 1, tasaMensual: 0m, esAvance: false, radicado: null);
			// Rounded down, so the last instalment takes what is left and is never negative.
			ValorCuota = decimal.Round(nota.Valor / _plan.NumeroCuotas, NotaContable.ValorDecimalesMaximos, MidpointRounding.ToZero);
			Cuotas = CalcularCuotas(tarjeta).ToArray();
		}

		/// <summary>The debit note that holds its value, date and description.</summary>
		public NotaContable Nota { get; }
		/// <summary>Value of each instalment without interest. The last one also takes the cents lost to rounding.</summary>
		public decimal ValorCuota { get; }
		/// <summary>Every instalment, in order.</summary>
		public IReadOnlyList<CuotaCompra> Cuotas { get; }
		/// <summary>Interest that the whole purchase costs.</summary>
		public decimal InteresTotal => Cuotas.Sum(cuota => cuota.Interes);

		/// <summary>Tells whether a note of a card is a purchase: any debit, except the interest of a statement.</summary>
		public static bool EsCompra(NotaContable nota) => nota.Tipo == TipoNota.Debito && nota.InteresesDelCorte is null;

		/// <summary>Instalments in statements already closed. A statement closes at the end of its day.</summary>
		public int CuotasFacturadas(DateOnly hoy) => Cuotas.Count(cuota => cuota.Corte < hoy);

		/// <summary>Value of the purchase minus the instalments already billed.</summary>
		public decimal SaldoPendiente(DateOnly hoy) => Nota.Valor - Cuotas.Where(cuota => cuota.Corte < hoy).Sum(cuota => cuota.Valor);

		private IEnumerable<CuotaCompra> CalcularCuotas(TarjetaCredito tarjeta)
		{
			DateOnly corte = tarjeta.CorteDe(Nota.Fecha);
			decimal saldo = Nota.Valor;
			for (int numero = 1; numero <= _plan.NumeroCuotas; numero++)
			{
				decimal valor = numero == _plan.NumeroCuotas ? saldo : ValorCuota;
				yield return new CuotaCompra(numero, corte, saldo, valor, Interes(numero, corte, saldo));
				saldo -= valor;
				corte = tarjeta.CorteSiguiente(corte);
			}
		}

		private decimal Interes(int numero, DateOnly corte, decimal saldo)
		{
			if (_plan.NumeroCuotas == 1 && !_plan.EsAvance) return 0m;

			decimal interes = saldo * _plan.TasaMensual / 100m;
			if (numero == 1) interes = interes * (corte.DayNumber - Nota.Fecha.DayNumber) / DiasDelMes;
			return decimal.Round(interes, NotaContable.ValorDecimalesMaximos, MidpointRounding.AwayFromZero);
		}
	}
}
