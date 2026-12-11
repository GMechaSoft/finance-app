using Finance.Data.EfCore;
using Finance.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Finance.Data.EfCore.Sdk;

namespace Finance.Data.EfCore
{
	/// <summary>Port of the main EF Core context that the repositories depend on.</summary>
	public interface IContextoPrincipalEf : IEfDbContext
	{
		/// <summary>Accounts.</summary>
		DbSet<CuentaContableEntity> CuentasContables { get; set; }
	}
}
