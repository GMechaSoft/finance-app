using Clean.Sdk.Data.EfCore;
using Gbso.Finanzas.Data.EfCore.Entidades;
using Microsoft.EntityFrameworkCore;

namespace Gbso.Finanzas.Data.EfCore
{
	public interface IContextoPrincipalEf : IEfDbContext
	{
		DbSet<CuentaContableEntity> CuentasContables { get; set; }
	}
}