using Gbso.Finanzas.Application.Dtos;
using Gbso.Finanzas.Domain.Modelo;

namespace Gbso.Finanzas.Application.Handlers.Notas
{
	public record RegistrarNotaRequest : NotaDto
	{
		public RegistrarNotaRequest(int id, float valor, TipoNota tipo, string comentario, int cuentaId) : base(id, valor, tipo, comentario, cuentaId)
		{
		}

		protected RegistrarNotaRequest(NotaDto original) : base(original)
		{
		}

	}
}
