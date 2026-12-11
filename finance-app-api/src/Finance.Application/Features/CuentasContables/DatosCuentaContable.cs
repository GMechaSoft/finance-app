using Finance.Domain.Models;

namespace Finance.Application.Features.CuentasContables
{
	/// <summary>
	/// Account data received from the client. Any field may be missing (<see langword="null"/>): the validators and
	/// the domain report which ones are required, instead of the request carrying made-up defaults (a missing
	/// currency must not silently become the first one of the enum).
	/// </summary>
	public abstract record DatosCuentaContable
	{
		/// <summary>Account id; only used to update (the route sets it), ignored on create.</summary>
		public Guid Id { get; init; }
		/// <summary>Account name (required).</summary>
		public string? Nombre { get; init; }
		/// <summary>Account type (required); it decides whether the balance may go negative.</summary>
		public TipoCuenta? Tipo { get; init; }
		/// <summary>Person that owns the account (required on create); ignored on update, the owner never changes.</summary>
		public Guid? PersonaId { get; init; }
		/// <summary>Opening balance (required on create); ignored on update, the balance only moves through notes.</summary>
		public decimal? Saldo { get; init; }
		/// <summary>Currency of the balance (required).</summary>
		public Moneda? Moneda { get; init; }
		/// <summary>Financial institution that holds the account (required).</summary>
		public Guid? IdEntidadFinanciera { get; init; }
		/// <summary>Statement closing date (required).</summary>
		public DateOnly? FechaCorte { get; init; }
		/// <summary>Free-text remark (optional).</summary>
		public string? Observacion { get; init; }
	}
}
