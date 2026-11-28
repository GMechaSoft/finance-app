using Finance.Domain.Models;

namespace Finance.Application.Features.Notas
{
	public record NotaContableDto
	{
		public int Id { get; init; }
		public float Valor { get; init; }
		public TipoNota Tipo { get; init; }
		public string Comentario { get; init; }
		public int CuentaId { get; init; }
	};
}