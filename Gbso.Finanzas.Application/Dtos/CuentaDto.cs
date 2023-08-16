using Gbso.Finanzas.Domain.Entity;

namespace Gbso.Finanzas.Application.Dtos
{
	public record CuentaDto
	{
		public int Id { get; set; }
		public TipoCuenta Tipo { get; set; }
		public int PersonaId { get; set; }

		public CuentaDto(int id, TipoCuenta tipo, int personaId)
		{
			Id = id;
			Tipo = tipo;
			PersonaId = personaId;
		}
	}
}
