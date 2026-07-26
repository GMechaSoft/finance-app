using Finance.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace Finance.Data.EfCore.Configurations
{
	[ConfirguracionEntidadEfCore]
	internal static class ConfiguracionPersona
	{
		internal static void SetConfiguration(ModelBuilder modelBuilder)
		{
			var personEntity = modelBuilder.Entity<PersonaEntity>();
			personEntity.HasKey(x => x.Id);
			personEntity.Property(x => x.Nombre).IsRequired();
			//personEntity.Property(x => x.FechaRegistro).IsRequired().HasDefaultValue(DateTime.Now);
			//personEntity.HasMany(x => x.Cuentas).WithOne(x => x.Persona).HasForeignKey(x => x.PersonaId);
		}
	}
}
