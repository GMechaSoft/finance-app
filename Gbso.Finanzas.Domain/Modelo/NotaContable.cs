using Clean.Sdk.Domain.Model;

namespace Gbso.Finanzas.Domain.Modelo
{
	public class NotaContable : IDomainModel
	{
		public int Id { get; private set; }
		public float Valor { get; private set; }
		public TipoNota Tipo { get; private set; }
		public string? Comentario { get; private set; }
		public int CuentaId { get; private set; }

		object IDomainModel.Id => Id;

		public NotaContable(float valor, TipoNota tipo, string? comentario, int cuentaId)
		{
			Valor = valor;
			Tipo = tipo;
			Comentario = comentario;
			CuentaId = cuentaId;
		}
	}
}
