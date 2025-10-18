using Gbso.Finanzas.Domain.Model;
using Microsoft.EntityFrameworkCore;

namespace Gbso.Finanzas.Data.EfCore.Configuraciones
{
	internal static class ConfiguracionCuenta
	{
		internal static void SetConfiguration(ModelBuilder modelBuilder)
		{
			var acountEntity = modelBuilder.Entity<Cuenta>();
			acountEntity.HasKey(x => x.Id);
			acountEntity.Property(x => x.Tipo).IsRequired();
			//acountEntity.Property(x => x.ValorInicial).IsRequired();
			acountEntity.Property(x => x.PersonaId).IsRequired();
			//acountEntity.HasMany(x => x.Notas).WithOne(x => x.Cuenta).HasForeignKey(x => x.CuentaId);
		}
	}
}
