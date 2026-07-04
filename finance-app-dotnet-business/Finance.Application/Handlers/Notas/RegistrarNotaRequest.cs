using Finance.Application.Dtos;
using Finance.Domain.Models;

namespace Finance.Application.Handlers.Notas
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
