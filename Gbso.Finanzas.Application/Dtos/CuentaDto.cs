using Gbso.Finanzas.Domain.Model;

namespace Gbso.Finanzas.Application.Dtos
{
	public record CuentaDto
	{
		public int Id { get; init; }
		public string Nombre { get; init; } = string.Empty;
		public TipoCuenta Tipo { get; init; }
		public int PersonaId { get; init; }
		public decimal Saldo { get; init; }
		public Moneda Moneda { get; init; }
		public Guid IdEntidadFinanciera { get; init; }
		public DateTime FechaCorte { get; init; }
		public string Observacion { get; init; } = string.Empty;

		public CuentaDto()
		{
		}

		public CuentaDto(
			int id,
			string nombre,
			TipoCuenta tipo,
			int personaId,
			decimal saldo,
			Moneda moneda,
			Guid idEntidadFinanciera,
			DateTime fechaCorte,
			string observacion)
		{
			Id = id;
			Nombre = nombre;
			Tipo = tipo;
			PersonaId = personaId;
			Saldo = saldo;
			Moneda = moneda;
			IdEntidadFinanciera = idEntidadFinanciera;
			FechaCorte = fechaCorte;
			Observacion = observacion;
		}
	}
}
