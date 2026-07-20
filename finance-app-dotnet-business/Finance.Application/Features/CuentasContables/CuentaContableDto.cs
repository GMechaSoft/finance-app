using Finance.Domain.Models;

namespace Finance.Application.Features.CuentasContables
{
	public record CuentaContableDto(
		int Id,
		string Nombre,
		TipoCuenta Tipo,
		int PersonaId,
		decimal Saldo,
		Moneda Moneda,
		Guid IdEntidadFinanciera,
		DateTime FechaCorte,
		string Observacion
	);
}
