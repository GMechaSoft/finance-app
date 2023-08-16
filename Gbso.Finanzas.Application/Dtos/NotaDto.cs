using Gbso.Finanzas.Domain.Entity;

namespace Gbso.Finanzas.Application.Dtos
{
	public record NotaDto
	{
		public int Id { get; set; }
		public float Valor { get; set; }
		public TipoNota Tipo { get; set; }
		public string Comentario { get; set; }
		public int CuentaId { get; set; }

		public NotaDto(int id, float valor, TipoNota tipo, string comentario, int cuentaId)
		{
			Id = id;
			Valor = valor;
			Tipo = tipo;
			Comentario = comentario;
			CuentaId = cuentaId;
		}
	}
}