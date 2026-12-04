namespace Finance.Domain.Models
{
	/// <summary>
	/// Tipo de cuenta. Es una etiqueta sobre una sola clase <see cref="CuentaContable"/>: las reglas que
	/// cambian según el tipo están en <see cref="TipoCuentaReglas"/> (ver docs/adr/0009).
	/// </summary>
	public enum TipoCuenta : short
	{
		/// <summary>Cuenta de ahorros o corriente (activo).</summary>
		Debito = 1,
		/// <summary>Tarjeta o línea de crédito (pasivo).</summary>
		Credito = 2,
		/// <summary>Préstamo u otra deuda (pasivo).</summary>
		Deuda = 3,
		/// <summary>Inversión (activo).</summary>
		Inversion = 4,
		/// <summary>Efectivo o billetera digital (activo).</summary>
		Billetera = 5,
	}

	/// <summary>
	/// Reglas de negocio que dependen del <see cref="TipoCuenta"/>.
	/// </summary>
	public static class TipoCuentaReglas
	{
		/// <summary>
		/// Indica si la cuenta es un pasivo: su saldo puede ser negativo y entonces representa lo que se debe.
		/// Un débito (compra, cargo) lo baja y un crédito (pago, abono) lo sube, igual que en un activo.
		/// </summary>
		public static bool AdmiteSaldoNegativo(this TipoCuenta tipo) => tipo is TipoCuenta.Credito or TipoCuenta.Deuda;
	}
}
