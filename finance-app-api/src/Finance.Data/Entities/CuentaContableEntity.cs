using Finance.Data.Sdk.Entities;
using Finance.Domain.Models;

namespace Finance.Data.Entities
{
	/// <summary>
	/// Table of accounts. The provider layer configures its constraints with the constants of
	/// <see cref="CuentaContable"/>.
	/// </summary>
	public sealed class CuentaContableEntity : IAuditableEntity
	{
		/// <summary>Id column.</summary>
		public Guid Id { get; set; }
		/// <summary>Nombre column.</summary>
		public required string Nombre { get; set; }
		/// <summary>Tipo column.</summary>
		public TipoCuenta Tipo { get; set; }
		/// <summary>PersonaId column.</summary>
		public Guid PersonaId { get; set; }
		/// <summary>Saldo column.</summary>
		public decimal Saldo { get; set; }
		/// <summary>SaldoInicial column: opening balance, it never changes.</summary>
		public decimal SaldoInicial { get; set; }
		/// <summary>Moneda column.</summary>
		public Moneda Moneda { get; set; }
		/// <summary>IdEntidadFinanciera column.</summary>
		public Guid IdEntidadFinanciera { get; set; }
		/// <summary>FechaCorte column.</summary>
		public DateOnly FechaCorte { get; set; }
		/// <summary>Observacion column; NULL if there are none.</summary>
		public string? Observacion { get; set; }
	}
}
