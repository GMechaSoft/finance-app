using Finance.Data.EfCore.Configurations;
using Finance.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace Finance.Data.EfCore
{
	public class ContextoPrincialEf<TContext> : DbContext, IContextoPrincipalEf where TContext : DbContext
	{
		public DbSet<CuentaContableEntity> CuentasContables { get; set; }

		public ContextoPrincialEf(DbContextOptions<TContext> options) : base(options)
		{
		}

		protected override void OnModelCreating(ModelBuilder modelBuilder)
		{
			base.OnModelCreating(modelBuilder);
			// AssemblyHelper.GeyAssemblyTypesByAttribute(EfCore.GetAssembly(), typeof(ConfirguracionEntidadEfCoreAttribute));
			ConfiguracionCuentaContable.SetConfiguration(modelBuilder);
			modelBuilder.ApplyConfiguration(new ConfigurationUsuario());
		}
	}
}
