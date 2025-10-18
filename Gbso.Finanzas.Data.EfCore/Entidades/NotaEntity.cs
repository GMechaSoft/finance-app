using Clean.Sdk.Data.EfCore.Entities;
using Gbso.Finanzas.Domain.Modelo;

namespace Gbso.Finanzas.Data.EfCore.Entidades
{
	public class NotaEntity : NotaContable, IDomainEntity
	{
		public NotaEntity(float valor, TipoNota tipo, string? comentario, int cuentaId) : base(valor, tipo, comentario, cuentaId)
		{
		}

	}
}
