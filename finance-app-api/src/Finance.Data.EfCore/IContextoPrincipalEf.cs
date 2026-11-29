using Finance.Data.EfCore;
using Finance.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Finance.Data.EfCore.Sdk;

namespace Finance.Data.EfCore
{
	public interface IContextoPrincipalEf : IEfDbContext
	{
		DbSet<CuentaContableEntity> CuentasContables { get; set; }
	}
}
