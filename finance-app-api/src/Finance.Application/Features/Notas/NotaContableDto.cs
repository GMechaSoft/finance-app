using Finance.Domain.Models;

namespace Finance.Application.Features.Notas
{
	public record NotaContableDto
	{
		public Guid Id { get; init; }
		public float Valor { get; init; }
		public TipoNota Tipo { get; init; }
		public string? Comentario { get; init; }
		public Guid CuentaId { get; init; }
	};
}