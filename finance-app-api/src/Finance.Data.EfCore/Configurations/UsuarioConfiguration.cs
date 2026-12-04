using Finance.Data.Entities;
using Finance.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Finance.Data.EfCore.Configurations
{
	/// <summary>
	/// Restricciones de la tabla de usuarios, con las mismas constantes que valida <see cref="Usuario"/>.
	/// </summary>
	internal sealed class UsuarioConfiguration : IEntityTypeConfiguration<UsuarioEntity>
	{
		public void Configure(EntityTypeBuilder<UsuarioEntity> builder)
		{
			// Finance.Data.Dapper.MSSQL.UsuarioRepository usa este mismo nombre de tabla.
			builder.ToTable("Usuarios");
			builder.HasKey(x => x.Id);
			builder.Property(x => x.Nombre).IsRequired().HasMaxLength(Usuario.NombreLongitudMaxima);
			builder.Property(x => x.NombreUsuario).IsRequired().HasMaxLength(Usuario.NombreUsuarioLongitudMaxima);
			builder.HasIndex(x => x.NombreUsuario).IsUnique();
			builder.Property(x => x.Email).IsRequired().HasMaxLength(Usuario.EmailLongitudMaxima);
			builder.HasIndex(x => x.Email).IsUnique();
			// Hash codificado por IHasherProvider (algoritmo, iteraciones, sal y hash en Base64): solo ASCII.
			builder.Property(x => x.Contrasenia).IsRequired()
				.HasMaxLength(Usuario.ContraseniaHashLongitudMaxima).IsUnicode(false);
			builder.Property(x => x.EsActivo).IsRequired();
		}
	}
}
