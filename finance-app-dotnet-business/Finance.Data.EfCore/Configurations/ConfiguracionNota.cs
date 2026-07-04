using Finance.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace Finance.Data.EfCore.Configurations
{
	[ConfirguracionEntidadEfCore]
	internal static class ConfiguracionNota
	{
		internal static void SetConfiguration(ModelBuilder modelBuilder)
		{
			var noteEntity = modelBuilder.Entity<NotaContableEntity>();
			noteEntity.HasKey(x => x.Id);
			noteEntity.Property(x => x.Valor).IsRequired();
			noteEntity.Property(x => x.Tipo).IsRequired();
			noteEntity.Property(x => x.Comentario).HasMaxLength(500);
		}
	}
}
