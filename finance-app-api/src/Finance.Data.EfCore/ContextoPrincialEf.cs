using Finance.Data.EfCore.Configurations;
using Finance.Data.EfCore.Sdk;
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
			// Todas las IEntityTypeConfiguration<> de Configurations/: usuarios, personas, cuentas y notas.
			modelBuilder.ApplyConfigurationsFromAssembly(typeof(UsuarioConfiguration).Assembly);
			modelBuilder.AddAuditProperties();
		}
	}
}
