using Finance.Data.Sdk.Entities;
using Finance.Domain.Models;

namespace Finance.Data.Entities
{
	/// <summary>
	/// Tabla de cuentas. Las restricciones se configuran en la capa del proveedor con las constantes de
	/// <see cref="CuentaContable"/>.
	/// </summary>
	public sealed class CuentaContableEntity : IAuditableEntity
	{
		/// <summary>Columna Id.</summary>
		public Guid Id { get; set; }
		/// <summary>Columna Nombre.</summary>
		public string Nombre { get; set; } = string.Empty;
		/// <summary>Columna Tipo.</summary>
		public TipoCuenta Tipo { get; set; }
		/// <summary>Columna PersonaId.</summary>
		public Guid PersonaId { get; set; }
		/// <summary>Columna Saldo.</summary>
		public decimal Saldo { get; set; }
		/// <summary>Columna SaldoInicial: saldo de apertura, no cambia.</summary>
		public decimal SaldoInicial { get; set; }
		/// <summary>Columna Moneda.</summary>
		public Moneda Moneda { get; set; }
		/// <summary>Columna IdEntidadFinanciera.</summary>
		public Guid IdEntidadFinanciera { get; set; }
		/// <summary>Columna FechaCorte.</summary>
		public DateOnly FechaCorte { get; set; }
		/// <summary>Columna Observacion; NULL si no hay.</summary>
		public string Observacion { get; set; } = string.Empty;
	}
}
