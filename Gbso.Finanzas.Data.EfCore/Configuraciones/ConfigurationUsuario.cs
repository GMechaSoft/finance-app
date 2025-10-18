using Gbso.Finanzas.Domain.Modelo;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gbso.Finanzas.Data.EfCore.Configuraciones
{
	[ConfirguracionEntidadEfCore]
	public class ConfigurationUsuario : IEntityTypeConfiguration<Usuario>
	{
		public void Configure(EntityTypeBuilder<Usuario> builder)
		{
			{
				builder.HasKey(x => x.Id);
				builder.Property(x => x.Nombre).IsRequired().HasMaxLength(50);
				builder.Property(x => x.NombreUsuario).IsRequired().HasMaxLength(15);
				builder.HasIndex(x => x.NombreUsuario).IsUnique();
				builder.Property(x => x.Contrasenia).HasColumnType("CHAR(64)").IsRequired().HasMaxLength(64);
				builder.Property(x => x.EsActivo).IsRequired().HasDefaultValue(true);
				//builder.Property(x => x.FechaDeRegistro).IsRequired().HasDefaultValue(DateTime.Now);
			}
		}
	}
}

