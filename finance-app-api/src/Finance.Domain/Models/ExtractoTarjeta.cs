namespace Finance.Domain.Models
{
	/// <summary>Situation of a statement on a given day.</summary>
	public enum EstadoExtracto : short
	{
		/// <summary>It has not closed: more purchases may enter.</summary>
		Abierto = 1,
		/// <summary>Closed, with something left to pay, and the payment date has not passed.</summary>
		Pendiente = 2,
		/// <summary>The payment date passed with something left to pay.</summary>
		Vencido = 3,
		/// <summary>Nothing left to pay.</summary>
		Pagado = 4,
	}

	/// <summary>An instalment in a statement, with the purchase it belongs to.</summary>
	public sealed record LineaExtracto(CompraTarjeta Compra, CuotaCompra Cuota)
	{
		/// <summary>The purchase appears for the first time.</summary>
		public bool EsNueva => Cuota.Numero == 1;
	}

	/// <summary>
	/// What a card bills on a statement date and how much of it is paid. Nothing is stored: it is computed from the notes,
	/// so the next statement has the next instalment of each purchase without any closing process (see docs/adr/0018).
	/// </summary>
	public sealed class ExtractoTarjeta
	{
		/// <summary>Computes a statement.</summary>
		/// <param name="cuenta">Account of the card, for its opening balance.</param>
		/// <param name="tarjeta">Card data, for its dates.</param>
		/// <param name="notas">Every note of the account.</param>
		/// <param name="corte">A statement date of the card.</param>
		public ExtractoTarjeta(CuentaContable cuenta, TarjetaCredito tarjeta, IReadOnlyCollection<NotaContable> notas, DateOnly corte)
		{
			Corte = corte;
			CorteAnterior = tarjeta.CorteAnterior(corte);
			CorteSiguiente = tarjeta.CorteSiguiente(corte);
			FechaLimitePago = tarjeta.LimiteDePago(corte);

			CompraTarjeta[] compras = notas.Where(CompraTarjeta.EsCompra).Select(nota => new CompraTarjeta(nota, tarjeta)).ToArray();
			Lineas = compras.SelectMany(compra => compra.Cuotas.Where(cuota => cuota.Corte == corte).Select(cuota => new LineaExtracto(compra, cuota))).ToArray();
			ValorCuotas = Lineas.Sum(linea => linea.Cuota.Valor);
			Intereses = Lineas.Sum(linea => linea.Cuota.Interes);
			InteresesRegistrados = notas.Where(nota => nota.InteresesDelCorte == corte).Sum(nota => nota.Valor);

			decimal facturadoAntes = compras.SelectMany(compra => compra.Cuotas).Where(cuota => cuota.Corte < corte).Sum(cuota => cuota.Total);
			NotaContable[] pagos = notas.Where(nota => nota.Tipo == TipoNota.Credito).ToArray();
			SaldoAnterior = facturadoAntes - cuenta.SaldoInicial - pagos.Where(pago => pago.Fecha <= corte).Sum(pago => pago.Valor);
			// A payment covers the oldest debt first, so a late one settles this statement before the next. What exceeds it is
			// a balance in favour in the next one.
			decimal pagosPosteriores = pagos.Where(pago => pago.Fecha > corte).Sum(pago => pago.Valor);
			Pagado = Math.Min(pagosPosteriores, Math.Max(0m, SaldoAnterior + Total));
		}

		/// <summary>Day in which it closes.</summary>
		public DateOnly Corte { get; }
		/// <summary>Date of the statement before this one.</summary>
		public DateOnly CorteAnterior { get; }
		/// <summary>Date of the statement after this one.</summary>
		public DateOnly CorteSiguiente { get; }
		/// <summary>Last day to pay it.</summary>
		public DateOnly FechaLimitePago { get; }
		/// <summary>Instalments billed: new purchases and the ones that come from earlier statements.</summary>
		public IReadOnlyList<LineaExtracto> Lineas { get; }
		/// <summary>Sum of the instalments, without interest.</summary>
		public decimal ValorCuotas { get; }
		/// <summary>Sum of the interest.</summary>
		public decimal Intereses { get; }
		/// <summary>Total of the month: instalments plus interest.</summary>
		public decimal Total => ValorCuotas + Intereses;
		/// <summary>Interest of this statement already charged to the balance of the card.</summary>
		public decimal InteresesRegistrados { get; }
		/// <summary>
		/// What was left unpaid when it closed: opening debt plus earlier statements minus payments. Negative when the
		/// payments were ahead, and then it reduces what is left to pay.
		/// </summary>
		public decimal SaldoAnterior { get; }
		/// <summary>Part of the payments received after it closed that covers it, at any later date.</summary>
		public decimal Pagado { get; }
		/// <summary>What is left to pay, with what came from before.</summary>
		public decimal Pendiente => Math.Max(0m, SaldoAnterior + Total - Pagado);

		/// <summary>Tells whether it has closed: that happens at the end of its day.</summary>
		public bool EstaCerrado(DateOnly hoy) => hoy > Corte;

		/// <summary>Situation on a given day.</summary>
		public EstadoExtracto Estado(DateOnly hoy)
		{
			if (!EstaCerrado(hoy)) return EstadoExtracto.Abierto;
			if (Pendiente == 0m) return EstadoExtracto.Pagado;
			return hoy > FechaLimitePago ? EstadoExtracto.Vencido : EstadoExtracto.Pendiente;
		}
	}
}
