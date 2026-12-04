using Finance.Domain.Models;

namespace Finance.Application.Features.CuentasContables
{
	public record CuentaContableDto
	{
		public Guid Id { get; init; }
		public string Nombre { get; init; } = string.Empty;
		public TipoCuenta Tipo { get; init; }
		public Guid PersonaId { get; init; }
		/// <summary>On create, the opening balance. Afterwards, the current balance (it only moves through notes).</summary>
		public decimal Saldo { get; init; }
		/// <summary>Opening balance; read only (ignored in requests).</summary>
		public decimal SaldoInicial { get; init; }
		public Moneda Moneda { get; init; }
		public Guid IdEntidadFinanciera { get; init; }
		public DateOnly FechaCorte { get; init; }
		public string? Observacion { get; init; }
	};
}
