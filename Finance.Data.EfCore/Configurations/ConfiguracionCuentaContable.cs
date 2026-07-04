using Finance.Data.EfCore.Entities;
using Microsoft.EntityFrameworkCore;

namespace Finance.Data.EfCore.Configurations
{
	internal static class ConfiguracionCuentaContable
	{
		internal static void SetConfiguration(ModelBuilder modelBuilder)
		{
			var cuentaEntity = modelBuilder.Entity<CuentaContableEntity>();
			cuentaEntity.HasKey(x => x.Id);
			cuentaEntity.Property(x => x.Tipo).IsRequired();
			cuentaEntity.Property(x => x.PersonaId).IsRequired();
		}
	}
}