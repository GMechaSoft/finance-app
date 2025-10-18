using Gbso.Finanzas.Data.EfCore.Entidades;
using Microsoft.EntityFrameworkCore;

namespace Gbso.Finanzas.Data.EfCore.Configuraciones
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