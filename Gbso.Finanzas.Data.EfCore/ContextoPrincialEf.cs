using Gbso.Finanzas.Data.EfCore.Configuration;
using Gbso.Finanzas.Domain;
using Gbso.Finanzas.Domain.Entity;
using Gbso.Finanzas.Domain.Utilidades;
using Microsoft.EntityFrameworkCore;

namespace Gbso.Finanzas.Data.EfCore
{
	public class ContextoPrincialEf<TContext> : DbContext, IContextoPrincipalEf where TContext : DbContext
	{
		public DbSet<Usuario> Users { get; set; }
		public DbSet<Persona> People { get; set; }
		public DbSet<Cuenta> Acounts { get; set; }
		public DbSet<Nota> Notes { get; set; }

		public ContextoPrincialEf(DbContextOptions<TContext> options) : base(options)
		{
		}

		protected override void OnModelCreating(ModelBuilder modelBuilder)
		{
			base.OnModelCreating(modelBuilder);
			ExtractorEnsamblados.ObtenerEnsambladosPorProyectoYAtributo(nameof(EfCore), typeof(ConfirguracionEntidadEfCoreAttribute));
			modelBuilder.ApplyConfiguration(new ConfigurationUsuario());
		}
	}
}
