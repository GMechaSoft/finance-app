using Finance.Application.Dtos;
using Finance.Domain.Models;

namespace Finance.Application.Handlers.Notas
{
	public record RegistrarNotaContableRequest : NotaDto
	{
		public RegistrarNotaContableRequest(int id, float valor, TipoNota tipo, string comentario, int cuentaId) : base(id, valor, tipo, comentario, cuentaId)
		{
		}

		protected RegistrarNotaContableRequest(NotaDto original) : base(original)
		{
		}

	}
}
