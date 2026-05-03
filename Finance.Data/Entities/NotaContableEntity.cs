using Clean.Sdk.Data.Entities;
using Finance.Domain.Models;

namespace Finance.Data.Entities
{
	public class NotaContableEntity : NotaContable, IDomainEntity
	{
		public NotaContableEntity(float valor, TipoNota tipo, string? comentario, int cuentaId) : base(valor, tipo, comentario, cuentaId)
		{
		}
	}
}
