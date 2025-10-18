using Gbso.Finanzas.Domain.Modelo;
using Microsoft.EntityFrameworkCore;

namespace Gbso.Finanzas.Data.EfCore.Configuraciones
{
	[ConfirguracionEntidadEfCore]
	internal static class ConfiguracionNota
	{
		internal static void SetConfiguration(ModelBuilder modelBuilder)
		{
			var noteEntity = modelBuilder.Entity<NotaContable>();
			noteEntity.HasKey(x => x.Id);
			noteEntity.Property(x => x.Valor).IsRequired();
			noteEntity.Property(x => x.Tipo).IsRequired();
			noteEntity.Property(x => x.Comentario).HasMaxLength(500);
		}
	}
}
