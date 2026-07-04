using Finance.Data.EfCore.Configurations;
using Finance.Data.EfCore.Entities;
using Finance.Domain.Utilities;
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
			ExtractorEnsamblados.ObtenerEnsambladosPorProyectoYAtributo(nameof(EfCore), typeof(ConfirguracionEntidadEfCoreAttribute));
			ConfiguracionCuentaContable.SetConfiguration(modelBuilder);
			modelBuilder.ApplyConfiguration(new ConfigurationUsuario());
		}
	}
}
