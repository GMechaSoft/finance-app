using Finance.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Finance.Data.EfCore.Configurations
{
	[ConfirguracionEntidadEfCore]
	public class ConfigurationUsuario : IEntityTypeConfiguration<UsuarioEntity>
	{
		public void Configure(EntityTypeBuilder<UsuarioEntity> builder)
		{
			// Finance.Data.Dapper.MSSQL.UsuarioRepository usa este mismo nombre de tabla.
			builder.ToTable("Usuarios");
			builder.HasKey(x => x.Id);
			builder.Property(x => x.Nombre).IsRequired().HasMaxLength(50);
			builder.Property(x => x.NombreUsuario).IsRequired().HasMaxLength(30);
			builder.HasIndex(x => x.NombreUsuario).IsUnique();
			builder.Property(x => x.Email).IsRequired().HasMaxLength(100);
			builder.HasIndex(x => x.Email).IsUnique();
			builder.Property(x => x.Contrasenia).HasColumnType("CHAR(64)").IsRequired().HasMaxLength(64);
			builder.Property(x => x.EsActivo).IsRequired().HasDefaultValue(true);
			//builder.Property(x => x.FechaDeRegistro).IsRequired().HasDefaultValue(DateTime.Now);
		}
	}
}

