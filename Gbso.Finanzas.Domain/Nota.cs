namespace Gbso.Finanzas.Domain.Entity
{
	public class Nota : Clean.Sdk.Domain.Model.IDomainModel
	{
		public int Id { get; private set; }
		public float Valor { get; private set; }
		public TipoNota Tipo { get; private set; }
		public string? Comentario { get; private set; }
		public int CuentaId { get; private set; }

		object Clean.Sdk.Domain.Model.IDomainModel.Id => Id;

		public Nota(float valor, TipoNota tipo, string? comentario, int cuentaId)
		{
			Valor = valor;
			Tipo = tipo;
			Comentario = comentario;
			CuentaId = cuentaId;
		}
	}
}
