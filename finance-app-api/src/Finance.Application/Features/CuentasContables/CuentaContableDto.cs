using Finance.Domain.Models;

namespace Finance.Application.Features.CuentasContables
{
	/// <summary>A stored account, as the API returns it.</summary>
	public record CuentaContableDto
	{
		/// <summary>Account id, assigned by persistence.</summary>
		public Guid Id { get; init; }
		/// <summary>Account name.</summary>
		public string Nombre { get; init; } = string.Empty;
		/// <summary>Account type; it decides whether the balance may go negative.</summary>
		public TipoCuenta Tipo { get; init; }
		/// <summary>Person that owns the account.</summary>
		public Guid PersonaId { get; init; }
		/// <summary>Current balance; it only moves through notes.</summary>
		public decimal Saldo { get; init; }
		/// <summary>Opening balance.</summary>
		public decimal SaldoInicial { get; init; }
		/// <summary>Currency of the balance.</summary>
		public Moneda Moneda { get; init; }
		/// <summary>Financial institution that holds the account.</summary>
		public Guid IdEntidadFinanciera { get; init; }
		/// <summary>Statement closing date.</summary>
		public DateOnly FechaCorte { get; init; }
		/// <summary>Free-text remark; <see langword="null"/> if there is none.</summary>
		public string? Observacion { get; init; }
	};
}
