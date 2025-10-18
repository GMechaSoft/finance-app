using Gbso.Finanzas.Data.EfCore.Configuraciones;
using Gbso.Finanzas.Data.EfCore.Entidades;
using Gbso.Finanzas.Domain.Utilidades;
using Microsoft.EntityFrameworkCore;

namespace Gbso.Finanzas.Data.EfCore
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
