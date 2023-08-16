using Clean.Sdk.Domain.Entity;

namespace Gbso.Finanzas.Domain.Entity
{
	public class Nota : DomainEntity<int>
	{
		public float Valor { get; private set; }
		public TipoNota Tipo { get; private set; }
		public string? Comentario { get; private set; }
		public int CuentaId { get; private set; }

		public Nota(float valor, TipoNota tipo, string? comentario, int cuentaId)
		{
			Valor = valor;
			Tipo = tipo;
			Comentario = comentario;
			CuentaId = cuentaId;
		}
	}
}
