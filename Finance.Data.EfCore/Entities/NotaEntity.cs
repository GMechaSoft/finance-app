using Clean.Sdk.Data.EfCore.Entities;
using Finance.Domain.Models;

namespace Finance.Data.EfCore.Entities
{
	public class NotaEntity : NotaContable, IDomainEntity
	{
		public NotaEntity(float valor, TipoNota tipo, string? comentario, int cuentaId) : base(valor, tipo, comentario, cuentaId)
		{
		}

	}
}
